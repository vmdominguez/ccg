using vmd.ccg.Core.Serialization.MessagePack;

namespace vmd.ccg.Core.Test.Serialization.MessagePack;

public class MessagePackMatchEngineSerializerTest() {

  [Fact]
  public Task GivenNewMatch_WhenSerialized_MatchesSnapshot() {
    var bytes = MessagePackMatchEngineSerializer.Serialize(
      TestUtils.CreateNewMatchFixture()
    );

    return Verify(Convert.ToBase64String(bytes));
  }


  [Fact]
  public async Task GivenMatchStarted_WhenSerialized_MatchesSnapshot() {
    var bytes = MessagePackMatchEngineSerializer.Serialize(
      await TestUtils.CreateMatchStartedFixture()
    );

    await Verify(Convert.ToBase64String(bytes));
  }

  [Fact]
  public async Task GivenMatchStarted_WhenDeserialized_MatchesSnapshot() {
    var path = Path.Combine(FixtureGenerator.RuntimeFixturePath, "match-started.msgpack");
    var bytes = File.ReadAllBytes(path);

    var repo = new TestCardRepository(TestUtils.FixtureTestCardIds);

    var matchSnapshot = await MessagePackMatchEngineSerializer.Deserialize(
      bytes,
      repo,
      TestContext.Current.CancellationToken
    );

    await Verify(matchSnapshot);
  }
}
