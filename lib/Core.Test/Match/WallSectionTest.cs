using FluentAssertions;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Test.Match;

public class WallSectionTest {
  [Fact]
  public void GivenNewWallSection_CanPlace_ReturnsExpectedValues() {
    var wall = new WallSection((4, 4));

    wall.CanPlace((2, 2), (0, 0)).Should().BeTrue();
    wall.CanPlace((2, 2), (1, 1)).Should().BeTrue();
    wall.CanPlace((2, 2), (2, 2)).Should().BeTrue();
    wall.CanPlace((2, 2), (2, 3)).Should().BeFalse();
    wall.CanPlace((2, 2), (3, 2)).Should().BeFalse();
    wall.CanPlace((2, 2), (3, 3)).Should().BeFalse();

  }
}
