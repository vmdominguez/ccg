using vmd.ccg.Core.Serialization.Json;

namespace vmd.ccg.Core.Test.Serialization.Json;

public class JsonMatchSnapshotCodecTest {
  private static JsonMatchSnapshotCodec Codec => new();

  [Theory]
  [InlineData("match-new.json")]
  [InlineData("match-started.json")]
  public Task FromJson_MatchesSnapshot(string fixtureFileName) {
    var path = Path.Combine(FixtureGenerator.RuntimeFixturePath, fixtureFileName);
    var bytes = File.ReadAllBytes(path);

    var matchSnapshot = Codec.Deserialize(bytes);

    return Verify(matchSnapshot);
  }
}
