using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Simulation;

namespace vmd.ccg.Core.Test.Cards;

public class ReduceWorkCardCostCardDefinitionTest {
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
          new ReduceWorkCardCostCardDefinition(0, 0, 1),
          new WorkCardDefinition(1, 0, (1, 1)),
          new WorkCardDefinition(2, 1, (1, 1))
        )
        .WithDeck(
          new WorkCardDefinition(2, 1, (1, 1)),
          new WorkCardDefinition(3, 3, (2, 2))
        )
      )
      .WithPlayer(p => p.WithId(player2Id))
      .Build();

    // play the card
    match.ExecuteCommand(new PlayCardCommand(player1Id, 0));
    match.Players[player1Id].Hand[0].CurrentCost.Should().Be(0);
    match.Players[player1Id].Hand[1].CurrentCost.Should().Be(0);
    // end turns; the drawn card should have reduced cost as well
    match.ExecuteCommand(new EndTurnCommand(player1Id));
    match.ExecuteCommand(new EndTurnCommand(player2Id));
    match.Players[player1Id].Hand[2].CurrentCost.Should().Be(0);
    // play a work card; cards should return to their normal costs
    match.ExecuteCommand(new PlayCardCommand(player1Id, 1, new PlayWorkCardArgs(0, (0, 0))));
    // match.Players[player1Id].Hand[0].CurrentCost.Should().Be(0); TODO: handle this case
    match.Players[player1Id].Hand[1].CurrentCost.Should().Be(1);
    // end turns; the drawn card should have normal cost as well
    match.ExecuteCommand(new EndTurnCommand(player1Id));
    match.ExecuteCommand(new EndTurnCommand(player2Id));
    match.Players[player1Id].Hand[2].CurrentCost.Should().Be(3);
  }
}
