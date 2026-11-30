using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Simulation;

namespace vmd.ccg.Core.Test.Cards;

public class PropsCardDefinitionTest {
  [Fact]
  public void UpdatesMatchState() {
    var playerId = 0;
    var match = new MatchBuilder()
      .Started()
      .WithPlayer(p => p
        .WithId(playerId)
        .WithHand(new PropsCardDefinition(0, 0, 1), new PropsCardDefinition(1, 0, 55))
      )
      .Build();

    match.ExecuteCommand(new PlayCardCommand(playerId, 0));
    match.PlayerTeams[match.Players[playerId]].Score.Should().Be(1);

    match.ExecuteCommand(new PlayCardCommand(playerId, 0));
    match.PlayerTeams[match.Players[playerId]].Score.Should().Be(1 + 55);
  }
}
