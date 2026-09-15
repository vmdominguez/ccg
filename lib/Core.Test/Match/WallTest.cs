using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Test.Match;

public class WallTest {
  [Fact]
  public void GivenNewWall_CanPlace_ReturnsExpectedValues() {
    var wall = new WallSection(new WallVector(4, 4));
    var work = new WorkCardDefinition(Guid.NewGuid(), "TestWork", 1, new WallVector(2, 2));

    wall.CanPlace(work, new WallVector(0, 0)).Should().BeTrue();
    wall.CanPlace(work, new WallVector(1, 1)).Should().BeTrue();
    wall.CanPlace(work, new WallVector(2, 2)).Should().BeTrue();
    wall.CanPlace(work, new WallVector(2, 3)).Should().BeFalse();
    wall.CanPlace(work, new WallVector(3, 2)).Should().BeFalse();
    wall.CanPlace(work, new WallVector(3, 3)).Should().BeFalse();

  }

  [Fact]
  public void GivenNewWall_WhenWorksPlaced_ReturnsExpectedScoreDeltas() {
    var wall = new WallSection(new WallVector(4, 4));
    wall.Works.Should().BeEmpty();

    var team1 = new Team("Test Team 1");
    var player1 = new Player(1, "Player 1", []);
    var work1 = new WorkCardDefinition(Guid.NewGuid(), "Test Work 1", 1, new WallVector(2, 2), new int[,] { { 1, 2 }, { 2, 1 } });
    var placement1 = new WorkPlacement(team1, player1, work1, new WallVector(0, 0));
    wall.Place(placement1).Should().Equal(new Dictionary<Team, int>() { [team1] = 6 });
    wall.Works.Should().Equal([placement1]);

    var team2 = new Team("Test Team 2");
    var player2 = new Player(2, "Player 2", []);
    var work2 = new WorkCardDefinition(Guid.NewGuid(), "Test Work 2", 2, new WallVector(2, 2), new int[,] { { 1, 1 }, { 1, 1 } });
    var placement2 = new WorkPlacement(team2, player2, work2, new WallVector(1, 1));
    wall.Place(placement2).Should().Equal(new Dictionary<Team, int>() {
      [team1] = -1,
      [team2] = 4,
    });
    wall.Works.Should().Equal([placement1, placement2]);

    var work3 = new WorkCardDefinition(Guid.NewGuid(), "Test Work 2", 3, new WallVector(1, 2), new int[,] { { 1, 1 } });
    var placement3 = new WorkPlacement(team1, player1, work3, new WallVector(1, 2));
    wall.Place(placement3).Should().Equal(new Dictionary<Team, int>() {
      [team1] = 2,
      [team2] = -1,
    });
    wall.Works.Should().Equal([placement1, placement2, placement3]);
  }
}
