namespace vmd.ccg.Core.Test;

public class FixtureGeneratorTest {
  [Fact]
  public async Task MaybeRegenerate_UsesFixtureAttributesToGenerateConfiguredFiles() {
    var tempDir = Path.Combine(Path.GetTempPath(), $"ccg-fixtures-{Guid.NewGuid():N}");
    Directory.CreateDirectory(tempDir);

    var jsonPath = Path.Combine(tempDir, "Fixtures", "match-started.json");

    Directory.CreateDirectory(Path.GetDirectoryName(jsonPath)!);
    await File.WriteAllTextAsync(jsonPath, "stale-json", TestContext.Current.CancellationToken);

    Environment.SetEnvironmentVariable("REGENERATE_FIXTURES", "1");
    Environment.SetEnvironmentVariable("FIXTURE_OUTPUT_DIR", tempDir);

    try {
      FixtureGenerator.MaybeRegenerate();

      var generatedJson = await File.ReadAllTextAsync(jsonPath, TestContext.Current.CancellationToken);

      Assert.True(File.Exists(jsonPath));
      Assert.NotEqual("stale-json", generatedJson);
      Assert.Contains("\n  \"Teams\": [", generatedJson);
      Assert.Contains("\n      \"Players\": [", generatedJson);
      Assert.Contains(TestUtils.FixtureTestCardIds.ElementAt(0), generatedJson);
      Assert.Contains(TestUtils.FixtureTestCardIds.ElementAt(TestUtils.FixtureTestCardIds.Count / 2), generatedJson);
    }
    finally {
      Environment.SetEnvironmentVariable("REGENERATE_FIXTURES", null);
      Environment.SetEnvironmentVariable("FIXTURE_OUTPUT_DIR", null);
      Directory.Delete(tempDir, recursive: true);
    }
  }
}
