using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization.MessagePack;

namespace vmd.ccg.Core.Test.Serialization.MessagePack;

public class MessagePackMatchEngineSerializerTest() {

  [Fact]
  public async Task GivenNewMatch_WhenSerializedAndDeserialized_MatchesSnapshot() {
    var card1 = new TestCard(Guid.Parse("a92aaf88-c588-4301-8951-e873cfb2bc54"), "Card 1", 1);
    var card2 = new TestCard(Guid.Parse("5c9bf2b7-7558-4f98-ba1b-d62d9c130eb8"), "Card 2", 2);
    var card3 = new TestCard(Guid.Parse("23ac2c32-0b12-4156-a4c7-5665464c4001"), "Card 3", 3);

    var bytes = MessagePackMatchEngineSerializer.Serialize(
      new MatchEngine(
        new Core.Match.Match(
          new Player(new PlayerId(1), "Player 1", [card1, card2, card1]),
          new Player(new PlayerId(2), "Player 2", [card3, card2, card1])
        )
      )
    );

    await Verify(Convert.ToBase64String(bytes));
  }


  [Fact]
  public async Task GivenMatchStarted_WhenSerializedAndDeserialized_MatchesSnapshot() {
    var player1Cards = new TestCard[] {
      new(Guid.Parse("a92aaf88-c588-4301-8951-e873cfb2bc54"), "Card 1", 1),
      new(Guid.Parse("93ee4c7e-f890-4e91-bf86-4d3bddd13fc2"), "Card 2", 2),
      new(Guid.Parse("4ef1404d-2c50-4c58-9a80-3f7d50947ec3"), "Card 3", 3),
      new(Guid.Parse("2854da93-b52b-4486-964d-56f6dbaaceba"), "Card 4", 4),
      new(Guid.Parse("02a5c1b8-f903-4c35-8602-4e6d7a64d34f"), "Card 5", 5),
    };
    var player2Cards = new TestCard[] {
      new(Guid.Parse("9997aa68-8b71-42fc-ba2c-b0a36deda6b6"), "Card 6", 6),
      new(Guid.Parse("a92aaf88-c588-4301-8951-e873cfb2bc54"), "Card 1", 1),
      new(Guid.Parse("2854da93-b52b-4486-964d-56f6dbaaceba"), "Card 4", 4),
      new(Guid.Parse("67d66fb3-ba47-4310-bcc1-6afff5054321"), "Card 7", 7),
      new(Guid.Parse("d6893f64-c4d2-4851-b946-53ca61ea367e"), "Card 8", 8),
    };

    var matchEngine = new MatchEngine(
      new Core.Match.Match(
        new Player(new PlayerId(1), "Player 1", player1Cards),
        new Player(new PlayerId(2), "Player 2", player2Cards)
      )
    );
    await matchEngine.ExecuteCommand(new StartMatchCommand());

    var bytes = MessagePackMatchEngineSerializer.Serialize(matchEngine);

    await Verify(Convert.ToBase64String(bytes));
  }

  [Fact]
  public async Task GivenMatchStarted_WhenDeserialized_MatchesSnapshot() {
    var path = Path.Combine(
      AppContext.BaseDirectory,
      "Fixtures",
      "match-started.msgpack"
    );
    var bytes = File.ReadAllBytes(path);

    var repo = new TestCardRepository([
      "a92aaf88-c588-4301-8951-e873cfb2bc54",
      "5c9bf2b7-7558-4f98-ba1b-d62d9c130eb8",
      "23ac2c32-0b12-4156-a4c7-5665464c4001",
      "f08f1e84-79db-465b-a3f0-83809c3be604",
      "3b9cfa0f-5960-4051-a7c2-99c7f508f846",
      "b32a4625-8ed6-4726-bd7a-c6d05c8c2490",
      "dc24f0fd-ff56-4040-b0a9-2501e1a1aa90",
      "37245e64-65db-44ab-9ebd-f457fd576d78",
      "3dba7453-c6a2-40b2-8010-64bdd0779eb2",
      "c0c03378-0253-407e-acc7-df17a048db20",
    ]);

    var matchSnapshot = await MessagePackMatchEngineSerializer.Deserialize(
      bytes,
      repo,
      TestContext.Current.CancellationToken
    );

    await Verify(matchSnapshot);
  }
}
