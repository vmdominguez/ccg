using vmd.ccg.Core.Serialization.MessagePack;

namespace vmd.ccg.Core.Test.Serialization.MessagePack;

public class MessagePackMatchEngineSerializerTest() {

  [Fact]
  public Task GivenNewMatch_WhenSerialized_MatchesSnapshot() {
    var bytes = MessagePackMatchSerializer.Serialize(
      TestUtils.CreateNewMatchFixture()
    );

    return Verify(Convert.ToBase64String(bytes));
  }


  [Fact]
  public Task GivenMatchStarted_WhenSerialized_MatchesSnapshot() {
    var bytes = MessagePackMatchSerializer.Serialize(
      TestUtils.CreateMatchStartedFixture()
    );

    return Verify(Convert.ToBase64String(bytes));
  }

  [Fact]
  public Task GivenMatchStarted_WhenDeserialized_MatchesSnapshot() {
    var path = Path.Combine(FixtureGenerator.RuntimeFixturePath, "match-started.msgpack");
    var bytes = File.ReadAllBytes(path);

    var matchSnapshot = MessagePackMatchSerializer.FromMessagePack(bytes, TestContext.Current.CancellationToken);

    return Verify(matchSnapshot);
  }

  [Fact]
  public async Task GivenMatchStarted_WhenDeserializedToMatch_ReplaysCommandLog() {
    var path = Path.Combine(FixtureGenerator.RuntimeFixturePath, "match-started.msgpack");
    var bytes = File.ReadAllBytes(path);

    var match = await MessagePackMatchSerializer.Deserialize(
      bytes,
      new TestCardRepository(TestUtils.FixtureTestCardIds),
      TestContext.Current.CancellationToken
    );

    Assert.True(match.Started);
    Assert.Equal(2, match.Log.Count);
  }
}
