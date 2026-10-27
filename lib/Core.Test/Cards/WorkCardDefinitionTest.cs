using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Test.Cards;

public class WorkCardDefinitionTest {
  [Fact]
  public void GivenNewMatch_WhenPlayed_UpdatesState() {
    var match = TestUtils.CreateNewMatchFixture();
    var team = match.Teams[0];
    var player = team.Players.Values.First();
    var context = new TestResolutionContext(match);

    var workCard1 = new WorkCardDefinition(Guid.NewGuid(), "test work", 0, new WallVector(2, 2));
    workCard1.Play(context, player, new PlayWorkCardArgs(0, new WallVector(0, 0)));

    context.EnqueuedActions.Should().BeEmpty();
    var expectedPlacement1 = new WorkPlacement(team, player, workCard1, new WallVector(0, 0));
    match.Wall[0].Works.Should().Equal([expectedPlacement1]);
    match.Wall[0].GetVisiblePositions(expectedPlacement1).Should().Equal([
      new WallVector(0, 0),
      new WallVector(0, 1),
      new WallVector(1, 0),
      new WallVector(1, 1),
    ]);
    var workPlacementTrigger = match.Triggers[^1].Should()
      .BeOfType<WorkPlacementTrigger>()
      .Which;
    workPlacementTrigger.WallSectionIndex.Should().Be(0);
    workPlacementTrigger.WorkPlacement.Should().BeEquivalentTo(expectedPlacement1);

    // now place a 1x1 work over one of the cells of the first work
    var workCard2 = new WorkCardDefinition(Guid.NewGuid(), "test work 2", 0, new WallVector(1, 1));
    workCard2.Play(context, player, new PlayWorkCardArgs(0, new WallVector(1, 0)));

    context.EnqueuedActions.Should().BeEmpty();
    var expectedPlacement2 = new WorkPlacement(team, player, workCard2, new WallVector(1, 0));
    match.Wall[0].Works.Should().Equal([expectedPlacement1, expectedPlacement2]);
    match.Wall[0].GetVisiblePositions(expectedPlacement1).Should().Equal([
      new WallVector(0, 0),
      new WallVector(0, 1),
      new WallVector(1, 1),
    ]);
    match.Wall[0].GetVisiblePositions(expectedPlacement2).Should().Equal([
      new WallVector(0, 0),
    ]);
    workPlacementTrigger = match.Triggers[^1].Should()
      .BeOfType<WorkPlacementTrigger>()
      .Which;
    workPlacementTrigger.WallSectionIndex.Should().Be(0);
    workPlacementTrigger.WorkPlacement.Should().BeEquivalentTo(expectedPlacement2);

    // now place a 2x2 work over everything
    var workCard3 = new WorkCardDefinition(Guid.NewGuid(), "test work 3", 0, new WallVector(2, 2));
    workCard3.Play(context, player, new PlayWorkCardArgs(0, new WallVector(0, 0)));

    context.EnqueuedActions.Should().BeEmpty();
    var expectedPlacement3 = new WorkPlacement(team, player, workCard3, new WallVector(0, 0));
    match.Wall[0].Works.Should().Equal([expectedPlacement1, expectedPlacement2, expectedPlacement3]);
    match.Wall[0].GetVisiblePositions(expectedPlacement1).Should().Equal([]);
    match.Wall[0].GetVisiblePositions(expectedPlacement2).Should().Equal([]);
    match.Wall[0].GetVisiblePositions(expectedPlacement3).Should().Equal([
      new WallVector(0, 0),
      new WallVector(0, 1),
      new WallVector(1, 0),
      new WallVector(1, 1),
    ]);
    workPlacementTrigger = match.Triggers[^1].Should()
      .BeOfType<WorkPlacementTrigger>()
      .Which;
    workPlacementTrigger.WallSectionIndex.Should().Be(0);
    workPlacementTrigger.WorkPlacement.Should().BeEquivalentTo(expectedPlacement3);
  }
}
