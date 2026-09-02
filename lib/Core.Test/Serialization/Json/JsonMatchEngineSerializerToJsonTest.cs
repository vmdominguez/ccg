using vmd.ccg.Core.Serialization.Json;

namespace vmd.ccg.Core.Test.Serialization.Json;

public class JsonMatchEngineSerializerToJsonTest {
  private static JsonMatchSerializer Serializer => new();

  [Fact]
  public Task GivenNewMatch_ToJson_MatchesSnapshot() {
    var json = Serializer.ToJson(
      TestUtils.CreateNewMatchFixture()
    );

    return VerifyJson(json);
  }

  [Fact]
  public async Task GivenMatchStarted_ToJson_MatchesSnapshot() {
    var json = Serializer.ToJson(
      await TestUtils.CreateMatchStartedFixture()
    );

    await VerifyJson(json);
  }
}
