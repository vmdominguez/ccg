using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using GdUnit4;
using Godot;
using static GdUnit4.Assertions;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Core.Cards;
using System;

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
    var repo = new TestWallSceneWorkArtTextureRepository {
      ImageSize = new Vector2I(300, 200)
    };
    var root = new TestContextContainer.Container<IWorkDataRepository>(repo);
    AddNode(root);

    var workCard = new WorkCardDefinition(Guid.NewGuid(), "test work", 0, new Core.WallVector(3, 2), new int[,] {
      {1,2,3},
      {9,8,7},
    });
    var workTextureRect = new WorkTextureRect(workCard) {
      Size = repo.ImageSize,
    };
    workTextureRect.ShowValues();

    var subviewport = new SubViewport() {
      Size = repo.ImageSize,
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    root.AddChild(subviewport);
    subviewport.AddChild(workTextureRect);

    workTextureRect.Progress = 1;
    await TestSnapshots.VerifyViewport(
      subviewport,
      "match/walls",
      $"{nameof(TestWorkTextureRect)}.{nameof(Values_MatchesSnapshot)}");
  }
}
