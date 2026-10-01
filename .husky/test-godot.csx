#r "System.Text.Json"

using System;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

private var git = new ProcessStartInfo("git")
{
  RedirectStandardOutput = true,
  UseShellExecute = false
};
git.ArgumentList.Add("diff");
git.ArgumentList.Add("--cached");
git.ArgumentList.Add("--name-only");
git.ArgumentList.Add("-z");

private var gitProcess = Process.Start(git);
if (gitProcess is null)
{
  Console.Error.WriteLine("Could not start git to read staged files.");
  return 1;
}

private var stagedOutput = gitProcess.StandardOutput.ReadToEnd();
gitProcess.WaitForExit();
private var gitExitCode = gitProcess.ExitCode;
gitProcess.Dispose();
if (gitExitCode != 0)
  return gitExitCode;

private var stagedFiles = stagedOutput
    .Split('\0', StringSplitOptions.RemoveEmptyEntries);
for (var index = 0; index < stagedFiles.Length; index++)
  stagedFiles[index] = stagedFiles[index].Replace('\\', '/');

private var config = JsonDocument.Parse(File.ReadAllText(".husky/test-godot.json"));
private var suites = new List<string>();
foreach (var mapping in config.RootElement.GetProperty("mappings").EnumerateArray())
{
  var mappingMatches = false;
  foreach (var patternElement in mapping.GetProperty("patterns").EnumerateArray())
  {
    var expression = "^" + Regex.Escape(patternElement.GetString().Replace('\\', '/'))
        .Replace(@"\*\*/", "(?:.*/)?")
        .Replace(@"\*\*", ".*")
        .Replace(@"\*", "[^/]*")
        .Replace(@"\?", "[^/]") + "$";
    foreach (var stagedFile in stagedFiles)
    {
      if (Regex.IsMatch(stagedFile, expression, RegexOptions.CultureInvariant))
        mappingMatches = true;
    }
  }

  if (mappingMatches)
  {
    foreach (var suiteElement in mapping.GetProperty("suites").EnumerateArray())
    {
      var suite = suiteElement.GetString();
      if (!suites.Contains(suite))
        suites.Add(suite);
    }
  }
}

config.Dispose();

if (suites.Count == 0)
{
  Console.WriteLine("No configured Godot test suites match staged files.");
  return 0;
}

private var test = new ProcessStartInfo("dotnet") { UseShellExecute = false };
test.ArgumentList.Add("test");
test.ArgumentList.Add("godot");
if (!suites.Contains("*"))
{
  test.ArgumentList.Add("--filter");
  test.ArgumentList.Add(string.Join("|", suites.ConvertAll(suite => $"FullyQualifiedName~{suite}")));
}

private var testProcess = Process.Start(test);
if (testProcess is null)
{
  Console.Error.WriteLine("Could not start dotnet test.");
  return 1;
}

testProcess.WaitForExit();
private var testExitCode = testProcess.ExitCode;
testProcess.Dispose();
return testExitCode;
