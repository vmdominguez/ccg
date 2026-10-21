namespace vmd.ccg.Core.Test.Match;

using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Events;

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

  [Fact]
  public void GivenMatchStarted_WhenWinConditionMet_ThenMatchIsCompleted() {
    var match = TestUtils.CreateMatch(4, new StartMatchCommand());
    Assert.False(match.Completed);

    match.ExecuteCommand(new PlayCardCommand(99, 2, new PlayWorkCardArgs(0, new WallVector(1, 1))));

    Assert.True(match.Completed);
    Assert.Equal(match.Log[^1].Events.Last(), new MatchCompletedEvent(match.Teams[0]));
  }
}
