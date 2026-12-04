using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Simulation;

namespace vmd.ccg.Core.Test.Cards;

public class CoverWorkCardDefinitionTest {
  [Fact]
  public void UpdatesMatchState() {
    var match = new MatchBuilder()
      .WithWallSizes((2, 2))
      .Started()
      .WithPlayer(p => p
        .WithId(0)
        .WithBaseAP(11)
        .WithHand(new CoverWorkCardDefinition(0, 0, (2, 2)), new CoverWorkCardDefinition(2, 0, new WallVector(2, 2)))
      )
      .WithPlayer(p => p.WithId(1).WithHand(new CoverWorkCardDefinition(1, 0, (1, 1), new int[,] { { 11 } })))
      .Build();
    var team = match.Teams[0];
    var player = team.Players.Values.First();
    var otherPlayer = match.Teams[1].Players.Values.First();

    var playWorkCard1Args = new PlayWorkCardArgs(0, new WallVector(0, 0));
    var workCard1 = player.Hand[0];
    workCard1.Definition.PlayCost(match, player, playWorkCard1Args).Should().Be(0);
    workCard1.Definition.PlayCost(match, otherPlayer, playWorkCard1Args).Should().Be(0);
    match.ExecuteCommand(new PlayCardCommand(player.Id, 0, playWorkCard1Args));

    var expectedPlacement1 = new WorkPlacement(team.Id, player.Id, (CoverWorkCardDefinition)workCard1.Definition, new WallVector(0, 0), workCard1);
    match.Wall[0].Works.Should().Equal([expectedPlacement1]);
    match.Wall[0].GetVisiblePositions(expectedPlacement1).Should().Equal([
      new WallVector(0, 0),
      new WallVector(0, 1),
      new WallVector(1, 0),
      new WallVector(1, 1),
    ]);

    match.EndCurrentTeamTurn();
    match.Teams[0].Score.Should().Be(0);
    match.Teams[1].Score.Should().Be(0);

    // now place a 1x1 work over one of the cells of the first work as otherPlayer
    var workCard2 = otherPlayer.Hand[0];
    var playWorkCard2Args = new PlayWorkCardArgs(0, new WallVector(1, 0));
    workCard2.Definition.PlayCost(match, player, playWorkCard2Args).Should().Be(0);
    workCard2.Definition.PlayCost(match, otherPlayer, playWorkCard2Args).Should().Be(1);
    match.ExecuteCommand(new PlayCardCommand(otherPlayer.Id, 0, playWorkCard2Args));

    var expectedPlacement2 = new WorkPlacement(match.Teams[1].Id, otherPlayer.Id, (CoverWorkCardDefinition)workCard2.Definition, new WallVector(1, 0), workCard2);
    match.Wall[0].Works.Should().Equal([expectedPlacement1, expectedPlacement2]);
    match.Wall[0].GetVisiblePositions(expectedPlacement1).Should().Equal([
      new WallVector(0, 0),
      new WallVector(0, 1),
      new WallVector(1, 1),
    ]);
    match.Wall[0].GetVisiblePositions(expectedPlacement2).Should().Equal([
      new WallVector(0, 0),
    ]);

    match.EndCurrentTeamTurn();
    match.Teams[0].Score.Should().Be(3);
    match.Teams[1].Score.Should().Be(0);

    match.EndCurrentTeamTurn();
    match.Teams[0].Score.Should().Be(3);
    match.Teams[1].Score.Should().Be(11);

    match.EndCurrentTeamTurn();
    match.Teams[0].Score.Should().Be(6);
    match.Teams[1].Score.Should().Be(11);

    // now place a 2x2 work over everything
    var workCard3 = player.Hand[0];
    var playWorkCard3Args = new PlayWorkCardArgs(0, new WallVector(0, 0));
    workCard3.Definition.PlayCost(match, player, playWorkCard3Args).Should().Be(11);
    workCard3.Definition.PlayCost(match, otherPlayer, playWorkCard3Args).Should().Be(3);
    match.ExecuteCommand(new PlayCardCommand(player.Id, 0, playWorkCard3Args));

    var expectedPlacement3 = new WorkPlacement(team.Id, player.Id, (CoverWorkCardDefinition)workCard3.Definition, new WallVector(0, 0), workCard3);
    match.Wall[0].Works.Should().Equal([expectedPlacement1, expectedPlacement2, expectedPlacement3]);
    match.Wall[0].GetVisiblePositions(expectedPlacement1).Should().Equal([]);
    match.Wall[0].GetVisiblePositions(expectedPlacement2).Should().Equal([]);
    match.Wall[0].GetVisiblePositions(expectedPlacement3).Should().Equal([
      new WallVector(0, 0),
      new WallVector(0, 1),
      new WallVector(1, 0),
      new WallVector(1, 1),
    ]);

    match.EndCurrentTeamTurn();
    match.Teams[0].Score.Should().Be(6);
    match.Teams[1].Score.Should().Be(11);

    match.EndCurrentTeamTurn();
    match.Teams[0].Score.Should().Be(10);
    match.Teams[1].Score.Should().Be(11);
  }
}
