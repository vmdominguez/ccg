using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Core.Test.Serialization;

public class MatchSerializerTest {
  [Fact]
  public Task GivenNewMatch_WhenSerialized_MatchesSnapshot() {
    var card1 = new TestCard(Guid.NewGuid(), "Card 1", 1);
    var card2 = new TestCard(Guid.NewGuid(), "Card 2", 2);
    var card3 = new TestCard(Guid.NewGuid(), "Card 3", 3);

    var json = MatchSerializer.ToJson(new MatchEngine(
      new Core.Match.Match(
        new Player(new PlayerId(1), "Player 1", [card1, card2, card1]),
        new Player(new PlayerId(2), "Player 2", [card3, card2, card1])
      )
    ));

    return VerifyJson(json);
  }

  [Fact]
  public async Task GivenMatchStarted_WhenSerialized_MatchesSnapshot() {
    var matchEngine = TestMatch.CreateMatchEngine(5);
    await matchEngine.ExecuteCommand(new StartMatchCommand());

    var json = MatchSerializer.ToJson(matchEngine);

    await VerifyJson(json);
  }
}
