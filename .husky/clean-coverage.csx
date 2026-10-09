using System;
using System.Collections.Generic;
using System.IO;

// Files that must survive cleanup (e.g. godot/TestResults/.gdignore keeps Godot from importing results).
private var preservedFileNames = new HashSet<string>(StringComparer.Ordinal) { ".gdignore" };
private var skippedDirectoryNames = new HashSet<string>(StringComparer.Ordinal) { ".git", ".godot", ".gdunit4", "bin", "obj" };

private var removed = 0;

void Delete(FileSystemInfo entry)
{
  if (entry is DirectoryInfo directory)
    directory.Delete(recursive: true);
  else
    entry.Delete();
  Console.WriteLine($"Removed {Path.GetRelativePath(Directory.GetCurrentDirectory(), entry.FullName)}");
  removed++;
}

void CleanTestResults(DirectoryInfo testResults)
{
  var preserved = false;
  foreach (var entry in testResults.EnumerateFileSystemInfos())
  {
    if (entry is FileInfo && preservedFileNames.Contains(entry.Name))
      preserved = true;
    else
      Delete(entry);
  }

  if (!preserved)
    Delete(testResults);
}

void Walk(DirectoryInfo directory)
{
  foreach (var child in directory.EnumerateDirectories())
  {
    if (skippedDirectoryNames.Contains(child.Name) || child.Attributes.HasFlag(FileAttributes.ReparsePoint))
      continue;

    if (child.Name == "TestResults")
      CleanTestResults(child);
    else
      Walk(child);
  }
}

private var root = new DirectoryInfo(Directory.GetCurrentDirectory());
if (!File.Exists(Path.Combine(root.FullName, "ccg.slnx")))
{
  Console.Error.WriteLine($"Run from the repository root (ccg.slnx not found in {root.FullName}).");
  return 1;
}

Walk(root);

private var coverageReport = new DirectoryInfo(Path.Combine(root.FullName, "coverage-report"));
if (coverageReport.Exists)
  Delete(coverageReport);

Console.WriteLine(removed == 0 ? "Nothing to clean." : $"Removed {removed} item(s).");
return 0;
