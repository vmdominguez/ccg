using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using GdUnit4;
using static GdUnit4.Assertions;
using Godot;
using vmd.ccg.Godot.Match.Walls;

namespace vmd.ccg.Godot.Test.Match.Walls;

[TestSuite]
[RequireGodotRuntime]
public class TestWorkTextureRect {
  public const int NumProgressPoints = 5;
  public static IEnumerable<object[]> ProgressPoints =>
    Enumerable.Range(0, NumProgressPoints)
    .Select(i => new object[] { 1f * i / (NumProgressPoints - 1) });

  [TestCase]
  [DataPoint(nameof(ProgressPoints))]
  public async Task AtProgress_MatchesSnapshot(float progress) {
    var root = new Node();
    AddNode(root);

    var testScene = GD.Load<PackedScene>("res://test/match/walls/test_work_texture_rect.tscn");
    var testNode = testScene.Instantiate<Control>();

    var subviewport = new SubViewport() {
      Size = (Vector2I)testNode.Size,
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    root.AddChild(subviewport);
    subviewport.AddChild(testNode);

    var work = testNode.GetNode<WorkTextureRect>("Work");
    work.Progress = progress;

    await TestSnapshots.VerifyViewport(
      subviewport,
      "match/walls",
      $"{nameof(TestWorkTextureRect)}.{nameof(AtProgress_MatchesSnapshot)}.{progress}");
  }

  [TestCase]
  public async Task Values_MatchesSnapshot() {
    var size = new Vector2I(300, 200);

    var workTextureRect = new WorkTextureRect() {
      Size = size,
      Texture = TestColors.ImageFrom(new Color(Colors.Maroon, 0.8f), size),
      Values = new TestWorkValues(new int[,] {
        {1,9},
        {2,8},
        {3,7},
      }),
    };
    workTextureRect.ShowValues();

    var subviewport = new SubViewport() {
      Size = size,
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    AddNode(subviewport);
    subviewport.AddChild(workTextureRect);

    workTextureRect.Progress = 1;
    await TestSnapshots.VerifyViewport(
      subviewport,
      "match/walls",
      $"{nameof(TestWorkTextureRect)}.{nameof(Values_MatchesSnapshot)}");
  }
}
