using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Test;

public class FixtureGeneratorTest {
  [Fact]
  public async Task MaybeRegenerate_UsesFixtureAttributesToGenerateConfiguredFiles() {
    var tempDir = Path.Combine(Path.GetTempPath(), $"ccg-fixtures-{Guid.NewGuid():N}");
    Directory.CreateDirectory(tempDir);

    var jsonPath = Path.Combine(tempDir, "Fixtures", "match-started.json");
    var msgpackPath = Path.Combine(tempDir, "Fixtures", "match-started.msgpack");

    Directory.CreateDirectory(Path.GetDirectoryName(jsonPath)!);
    await File.WriteAllTextAsync(jsonPath, "stale-json", TestContext.Current.CancellationToken);
    await File.WriteAllBytesAsync(msgpackPath, [0x00, 0x01, 0x02], TestContext.Current.CancellationToken);

    Environment.SetEnvironmentVariable("REGENERATE_FIXTURES", "1");
    Environment.SetEnvironmentVariable("FIXTURE_OUTPUT_DIR", tempDir);

    try {
      FixtureGenerator.MaybeRegenerate();

      var generatedJson = await File.ReadAllTextAsync(jsonPath, TestContext.Current.CancellationToken);
      var generatedMessagePack = await File.ReadAllBytesAsync(msgpackPath, TestContext.Current.CancellationToken);

      Assert.True(File.Exists(jsonPath));
      Assert.True(File.Exists(msgpackPath));
      Assert.NotEqual("stale-json", generatedJson);
      Assert.NotEqual([0x00, 0x01, 0x02], generatedMessagePack);
      Assert.Contains("\n  \"Match\": {", generatedJson);
      Assert.Contains("\n    \"Players\": [", generatedJson);
      Assert.Contains(TestUtils.FixtureTestCardIds.ElementAt(0), generatedJson);
      Assert.Contains(TestUtils.FixtureTestCardIds.ElementAt(TestUtils.FixtureTestCardIds.Count / 2), generatedJson);
      Assert.NotEmpty(generatedMessagePack);
    }
    finally {
      Environment.SetEnvironmentVariable("REGENERATE_FIXTURES", null);
      Environment.SetEnvironmentVariable("FIXTURE_OUTPUT_DIR", null);
      Directory.Delete(tempDir, recursive: true);
    }
  }

  public static async Task<MatchEngine> GenerateMatchStartedFixtureForTest() {
    var matchEngine = TestUtils.CreateMatchEngine(5);
    await matchEngine.ExecuteCommand(new StartMatchCommand());
    return matchEngine;
  }
}
