namespace vmd.ccg.Core.Test.Match;

using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Cards;

public class MatchTest {
  [Fact]
  public void GivenMatchStarted_WhenStartMatchCommandIssued_ThenThrowsInvalidOperationException() {
    var match = TestUtils.CreateNewMatchFixture();
    match.ExecuteCommand(new StartMatchCommand());

    Assert.Throws<InvalidOperationException>(() => match.ExecuteCommand(new StartMatchCommand()));
  }

  [Fact]
  public void GivenMatchStarted_WhenCardPlayedWithNotEnoughAP_ThenThrowsInvalidOperationException() {
    var match = TestUtils.CreateMatchStartedFixture();

    Assert.Throws<InvalidOperationException>(() => match.ExecuteCommand(new PlayCardCommand(
      match.CurrentTeam.Players.Keys.First(),
      4,
      new PlayWorkCardArgs(0, new WallVector(0, 0))
    )));
  }

  [Fact]
  public Task GivenMatchStarted_MatchesSnapshot() {
    var match = TestUtils.CreateMatchStartedFixture();
    return Verify(match);
  }
}
