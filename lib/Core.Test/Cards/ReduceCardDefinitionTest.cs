using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Simulation;

namespace vmd.ccg.Core.Test.Cards;

public class ReduceCardDefinitionTest {
  [Fact]
  public void UpdatesMatchState() {
    var player1Id = 0;
    var player2Id = 1;
    var match = new MatchBuilder()
      .Started()
      .WithPlayer(p => p
        .WithId(player1Id)
        .WithBaseAP(3)
        .WithHand(
          new ReduceCardDefinition(0, 0, 1),
          new CoverWorkCardDefinition(1, 0, (1, 1)),
          new CoverWorkCardDefinition(2, 1, (1, 1))
        )
        .WithDeck(
          new CoverWorkCardDefinition(3, 2, (1, 1)),
          new ReduceCardDefinition(4, 1, 2),
          new CoverWorkCardDefinition(5, 3, (2, 2))
        )
      )
      .WithPlayer(p => p.WithId(player2Id))
      .Build();

    // play the Reduce card
    match.ExecuteCommand(new PlayCardCommand(player1Id, 0));
    match.Players[player1Id].Hand[0].CurrentCost.Should().Be(0); // work card 1 (base cost 0)
    match.Players[player1Id].Hand[1].CurrentCost.Should().Be(0); // work card 2 (base cost 1)
    // end turns; the drawn card should have reduced cost as well
    match.EndCurrentTeamTurn();
    match.EndCurrentTeamTurn();
    match.Players[player1Id].Hand[2].CurrentCost.Should().Be(1); // work card 3 (base cost 2)
    // end turns; the drawn Reduce card should not have reduced cost
    match.EndCurrentTeamTurn();
    match.EndCurrentTeamTurn();
    match.Players[player1Id].Hand[3].CurrentCost.Should().Be(1); // reduce card 4 (base cost 1)
    // play the second Reduce card; cards should not be reduced past 0
    match.ExecuteCommand(new PlayCardCommand(player1Id, 3));
    match.Players[player1Id].Hand[0].CurrentCost.Should().Be(0); // work card 1 (base cost 0)
    match.Players[player1Id].Hand[1].CurrentCost.Should().Be(0); // work card 2 (base cost 1)
    match.Players[player1Id].Hand[2].CurrentCost.Should().Be(0); // work card 3 (base cost 2)
    // play work card 2;
    match.ExecuteCommand(new PlayCardCommand(player1Id, 1, new PlayWorkCardArgs(0, (0, 0))));
    // since the card was only reduced by 1 of the reduce cards' effects, the other's effect should still be in play
    match.Players[player1Id].Hand[0].CurrentCost.Should().Be(0); // work card 1 (base cost 0)
    match.Players[player1Id].Hand[0].Effects.Should().HaveCount(1);
    match.Players[player1Id].Hand[1].CurrentCost.Should().Be(0); // work card 3 (base cost 2)
    // play work card 3; the other's effect should be gone
    match.ExecuteCommand(new PlayCardCommand(player1Id, 1, new PlayWorkCardArgs(0, (0, 0))));
    match.Players[player1Id].Hand[0].CurrentCost.Should().Be(0); // work card 1 (base cost 0)
    match.Players[player1Id].Hand[0].Effects.Should().HaveCount(0);
    // end turns; the drawn card should have normal cost
    match.EndCurrentTeamTurn();
    match.EndCurrentTeamTurn();
    match.Players[player1Id].Hand[0].CurrentCost.Should().Be(0); // work card 1 (base cost 0)
    match.Players[player1Id].Hand[1].CurrentCost.Should().Be(3); // work card 5 (base cost 3)
  }
}
