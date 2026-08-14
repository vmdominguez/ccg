namespace vmd.ccg.Core.Test.Match;

using vmd.ccg.Core.Match.Commands;

using FluentAssertions;
using vmd.ccg.Core.Match.Events;

public class MatchEngineTest {
  [Fact]
  public async Task GivenNewMatch_WhenStartMatchCommandIssued_ThenEngineWorks() {
    var engine = TestMatch.CreateMatchEngine();
    var entry = await engine.ExecuteCommand(new StartMatchCommand());

    entry.Events.Should().HaveCount(engine.Match.Players.Count);
    foreach (var playerId in engine.Match.Players.Select(p => p.Key)) {
      entry.Events.ElementAt(playerId.Value).Should()
        .BeOfType<CardsDrawnEvent>()
        .Which.Should().Satisfy<CardsDrawnEvent>(evt => {
          evt.PlayerId.Should().Be(playerId);
          evt.CardInstanceIds.Should().HaveCount(playerId.Value == 0 ? 3 : 4);
        });
    }
  }

  [Fact]
  public async Task GivenMatchStarted_WhenStartMatchCommandIssued_ThenThrowsInvalidOperationException() {
    var engine = TestMatch.CreateMatchEngine();
    await engine.ExecuteCommand(new StartMatchCommand());

    await Assert.ThrowsAsync<InvalidOperationException>(() => engine.ExecuteCommand(new StartMatchCommand()));
  }
}
