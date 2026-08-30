using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Core.Test.Serialization;

public class MatchSnapshotConverterTest {
  [Fact]
  public Task GivenNewMatch_ToDto_MatchesSnapshot() {
    var card1 = new TestCard(Guid.NewGuid(), "Card 1", 1);
    var card2 = new TestCard(Guid.NewGuid(), "Card 2", 2);
    var card3 = new TestCard(Guid.NewGuid(), "Card 3", 3);

    var dto = MatchSnapshotConverter.ToDto(new MatchEngine(
      new Core.Match.Match(
        new Player(new PlayerId(1), "Player 1", [card1, card2, card1]),
        new Player(new PlayerId(2), "Player 2", [card3, card2, card1])
      )
    ));

    return Verify(dto);
  }

  [Fact]
  public async Task GivenMatchStarted_ToDto_MatchesSnapshot() {
    var matchEngine = TestMatch.CreateMatchEngine(5);
    await matchEngine.ExecuteCommand(new StartMatchCommand());

    var dto = MatchSnapshotConverter.ToDto(matchEngine);

    await Verify(dto);
  }
}
