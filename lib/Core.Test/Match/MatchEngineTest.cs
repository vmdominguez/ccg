namespace vmd.ccg.Core.Test.Match;

using vmd.ccg.Core.Match.Commands;

using FluentAssertions;
using vmd.ccg.Core.Match.Events;

public class MatchEngineTest {
  [Fact]
  public async Task GivenNewMatch_WhenStartMatchCommandIssued_ThenEngineWorks() {
    var engine = TestUtils.CreateMatch();
    var entry = await engine.ExecuteCommand(new StartMatchCommand());

    entry.Events.Should().HaveCount(1 + engine.Teams.Count + 1);

    entry.Events.ElementAt(0).Should().BeOfType<MatchStartedEvent>();

    foreach (var (player, index) in engine.Teams.SelectMany(team => team.Players.Values).Select((player, index) => (player, index))) {
      entry.Events.ElementAt(1 + index).Should()
        .BeOfType<CardsDrawnEvent>()
        .Which.Should().Satisfy<CardsDrawnEvent>(evt => {
          evt.Player.Should().Be(player);
          evt.CardInstanceIds.Should().HaveCount(3);
        });
    }

    entry.Events.Last().Should().BeOfType<TurnStartedEvent>()
      .Which.Should().Satisfy<TurnStartedEvent>(evt => {
        evt.Team.Should().Be(engine.Teams[0]);
      });
  }

  [Fact]
  public async Task GivenMatchStarted_WhenStartMatchCommandIssued_ThenThrowsInvalidOperationException() {
    var engine = TestUtils.CreateMatch();
    await engine.ExecuteCommand(new StartMatchCommand());

    await Assert.ThrowsAsync<InvalidOperationException>(() => engine.ExecuteCommand(new StartMatchCommand()));
  }
}
