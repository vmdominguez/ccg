using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Test.Match;

public class WallSectionTest {
  [Fact]
  public void GivenNewWallSection_CanPlace_ReturnsExpectedValues() {
    var wall = new WallSection(new WallVector(4, 4));
    var work = new WorkCardDefinition(Guid.NewGuid(), "TestWork", 1, new WallVector(2, 2));

    wall.CanPlace(work, new WallVector(0, 0)).Should().BeTrue();
    wall.CanPlace(work, new WallVector(1, 1)).Should().BeTrue();
    wall.CanPlace(work, new WallVector(2, 2)).Should().BeTrue();
    wall.CanPlace(work, new WallVector(2, 3)).Should().BeFalse();
    wall.CanPlace(work, new WallVector(3, 2)).Should().BeFalse();
    wall.CanPlace(work, new WallVector(3, 3)).Should().BeFalse();

  }
}
