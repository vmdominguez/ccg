using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Simulation;

namespace vmd.ccg.Core.Test.Cards;

public class AugmentWorkCardDefinitionTest {
  [Fact]
  public void UpdatesMatchState() {
    var playerId = 0;
    var otherPlayerId = 1;
    var match = new MatchBuilder()
      .Started()
      .WithWallSizes((2, 2))
      .WithPlacements(
        new(playerId, (2, 2), (0, 0)),
        // partially cover our player's placement ((1, 0) and (1, 1) are covered)
        new(otherPlayerId, (1, 2), (1, 0))
      )
      .WithPlayer(p => p
        .WithId(playerId)
        .WithHand(new AugmentWorkCardDefinition(0, 0, (1, 1)), new AugmentWorkCardDefinition(1, 0, (1, 2)), new AugmentWorkCardDefinition(2, 0, (2, 1)))
      )
      .Build();

    var player = match.Players[playerId];
    foreach (var (position, card0Result, card1Result) in new (WallVector, bool, bool)[] {
      ((0, 0), true, true),
      ((0, 1), true, false /* no space */),
      ((1, 0), false, false), // covered by otherPlayer's work
      ((1, 1), false, false) // covered by otherPlayer's work AND no space
    }) {
      player.Hand[0].Definition.As<WorkCardDefinition>().CanPlay(match, player, new(0, position)).Should().Be(card0Result, $"card 0 should {(card0Result ? "" : "not ")}be playable at {position}");
      player.Hand[1].Definition.As<WorkCardDefinition>().CanPlay(match, player, new(0, position)).Should().Be(card1Result, $"card 1 should {(card1Result ? "" : "not ")}be playable at {position}");
      // this card is 2x1 and so can't lay over the player's first work as (1,*) is covered by the other player's work
      player.Hand[2].Definition.As<WorkCardDefinition>().CanPlay(match, player, new(0, position)).Should().BeFalse();
    }

    // play the 1x2 card (id 1) where it fits
    match.ExecuteCommand(new PlayCardCommand(playerId, 1, new PlayWorkCardArgs(0, (0, 0))));
    match.Wall[0].Works[^1].Position.Should().Be(new WallVector(0, 0));
    match.Wall[0].Works[^1].Work.Id.Should().Be(1);
    match.Wall[0].Works[^1].Work.Size.Should().Be(new WallVector(1, 2));

    // end turns, the player should get 1x2 = 2 extra points for the work
    match.EndCurrentTeamTurn();
    match.Teams[1].Score.Should().Be(2);
    match.EndCurrentTeamTurn();
    match.Teams[0].Score.Should().Be(4);
    match.Teams[1].Score.Should().Be(2);
  }
}
