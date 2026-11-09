using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using Godot;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Works;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match.Walls;

[TestSuite]
[RequireGodotRuntime]
public class TestWallScene {

  public static IEnumerable<object[]> WallScenePaths => [
    ["braga", "braga/braga.tscn", 1],
  ];

  [TestCase]
  [DataPoint(nameof(WallScenePaths))]
  public async Task WallScene_MatchesSnapshot(string wallName, string scenePath, int numSections) {
    var scene = GD.Load<PackedScene>($"res://match/walls/{scenePath}");
    var wall = scene.Instantiate<Wall>();
    AddNode(wall);

    var sections = Enumerable.Range(0, numSections)
      .Select(_ => new Wall.SectionState(new Core.WallVector(1, 1), []));
    wall.SetSections(sections);
    wall.EnableAnimation = false;

    // place a work in each section
    var match = MatchDebug.CreateMatch();
    for (var i = 0; i < numSections; i++) {
      wall[i].SetPlacements([new WallSection.Placement(
        new WorkData(new Work(), TestColors.NextImage(i, (Vector2I)wall[i].Size)),
        new TestWorkValues(new int[,] { { 1 } }),
        new Core.WallVector(0, 0)
      )]);
    }

    await TestSnapshots.VerifyViewport(
      wall.GetViewport(),
      "match/walls",
      $"{nameof(TestWallScene)}.{nameof(WallScene_MatchesSnapshot)}.{wallName}");
  }
}
