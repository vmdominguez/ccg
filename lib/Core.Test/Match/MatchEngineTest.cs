namespace vmd.ccg.Core.Test.Match;

using FluentAssertions;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Triggers;

public class MatchEngineTest {
  [Fact]
  public void GivenMatchStarted_WhenStartMatchCommandIssued_ThenThrowsInvalidOperationException() {
    var matchEngine = TestUtils.CreateNewMatchFixture();
    matchEngine.ExecuteCommand(new StartMatchCommand());

    Assert.Throws<InvalidOperationException>(() => matchEngine.ExecuteCommand(new StartMatchCommand()));
  }

  [Fact]
  public void GivenMatchStarted_WhenCardPlayedWithNotEnoughAP_ThenThrowsInvalidOperationException() {
    var matchEngine = TestUtils.CreateMatchStartedFixture();

    Assert.Throws<InvalidOperationException>(() => matchEngine.ExecuteCommand(new PlayCardCommand(
      matchEngine.CurrentTeam.Players.Keys.First(),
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
  public void GivenNewMatch_WhenPlayerTurnEnds_ThenMatchStateUpdates() {
    var player1 = new Player(1, "Player 1", TestUtils.GenerateTestCards(10));
    var player2 = new Player(2, "Player 2", TestUtils.GenerateTestCards(10));
    var player3 = new Player(3, "Player 3", TestUtils.GenerateTestCards());
    var matchEngine = new MatchEngine(
      new WallVector(5, 5),
      [new Team("Team 1", player1, player2), new Team("Team 2", player3)]
    );
    matchEngine.ExecuteCommand(new StartMatchCommand());

    matchEngine.ExecuteCommand(new EndTurnCommand(player2.Id));
    Assert.Equal(0, matchEngine.CurrentTeamIndex);
    Assert.True(player1.Active);
    Assert.False(player2.Active);
    Assert.False(player3.Active);

    Assert.Throws<InvalidOperationException>(() => matchEngine.ExecuteCommand(new EndTurnCommand(player2.Id)));

    matchEngine.ExecuteCommand(new EndTurnCommand(player1.Id));
    Assert.Equal(1, matchEngine.CurrentTeamIndex);
    Assert.False(player1.Active);
    Assert.False(player2.Active);
    Assert.True(player3.Active);
  }

  [Fact]
  public void GivenMatchStarted_WhenWinConditionMet_ThenMatchIsCompleted() {
    var matchEngine = TestUtils.CreateMatch(4, new StartMatchCommand());
    Assert.False(matchEngine.Completed);

    matchEngine.ExecuteCommand(new PlayCardCommand(99, 2, new PlayWorkCardArgs(0, new WallVector(1, 1))));
    matchEngine.ExecuteCommand(new EndTurnCommand(99));
    matchEngine.ExecuteCommand(new EndTurnCommand(34));

    Assert.True(matchEngine.Completed);
    matchEngine.Players[99].Hand.Count.Should().Be(2);
    matchEngine.Log[^1].Events
      .OfType<TriggerEvent>()
      .Should().ContainSingle(triggerEvent => triggerEvent.Trigger is WorkPlacementTrigger);
    Assert.Equal(matchEngine.Log[^1].Events.Last(), new MatchCompletedEvent(matchEngine.Teams[0]));
  }
}
