using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using GdUnit4;
using static GdUnit4.Assertions;
using Godot;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Core;
using GdUnit4.Asserts;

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

  [TestCase(false, false, false)]
  [TestCase(true, false, true)]
  [TestCase(false, true, true)]
  [TestCase(true, true, false)]
  public static async Task ValuesRedeemed_UpdatesExpectedState(bool initialVisibility, bool flipVisibility, bool finalVisibility) {
    var size = new Vector2I(300, 200);

    var workTextureRect = new WorkTextureRect() {
      Size = size,
      Texture = TestColors.ImageFrom(Colors.Maroon, size),
      Progress = 1,
      Values = new TestWorkValues(new int[,] {
        {1,9},
        {2,8},
        {3,7},
      }),
    };

    var subviewport = new SubViewport() {
      Size = size,
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    subviewport.AddChild(workTextureRect);
    var sceneRunner = ISceneRunner.Load(subviewport);
    sceneRunner.SetTimeFactor(2);

    List<(Vector2I Position, int Value)> animationCompletedEmitted = [];
    workTextureRect.ValueBadgeAnimationCompleted += (position, value) => animationCompletedEmitted.Add((position, value));

    if (initialVisibility) {
      workTextureRect.ShowValues();
    }

    var signalMonitor = AssertSignal(workTextureRect).StartMonitoring();
    workTextureRect.PlayValuesRedeemedAnimation([new WallVector(0, 1), new WallVector(1, 1)]);
    if (initialVisibility) {
      if (flipVisibility) {
        // calling HideValues now should result in the values hiding themselves after the animation
        await sceneRunner.SimulateFrames(10);
        workTextureRect.HideValues();
        await signalMonitor.IsEmitted(WorkTextureRect.SignalName.ValuesVisibilityChanged, false).WithTimeout(500);
      }
      else {
        // otherwise the values should remain visible
        while (animationCompletedEmitted.Count < 2) {
          await workTextureRect.ToSignal(workTextureRect, WorkTextureRect.SignalName.ValueBadgeAnimationCompleted);
        }
        await signalMonitor.IsNotEmitted(WorkTextureRect.SignalName.ValuesVisibilityChanged, false)
          .WithTimeout(500);
        signalMonitor.IsCountEmitted(0, WorkTextureRect.SignalName.ValuesVisibilityChanged, true);
      }
    }
    else {
      await signalMonitor.IsEmitted(WorkTextureRect.SignalName.ValuesVisibilityChanged, true).WithTimeout(500);

      if (flipVisibility) {
        // calling ShowValues now should result in the values staying visible
        workTextureRect.ShowValues();
        await signalMonitor.IsNotEmitted(WorkTextureRect.SignalName.ValuesVisibilityChanged, false).WithTimeout(500);
      }
      else {
        // otherwise the values should return to being not visible
        await signalMonitor.IsEmitted(WorkTextureRect.SignalName.ValuesVisibilityChanged, false).WithTimeout(500);
      }
    }
    AssertArray(animationCompletedEmitted).ContainsExactlyInAnyOrder((new Vector2I(0, 1), 9), (new Vector2I(1, 1), 8));

    AssertThat(workTextureRect.ValuesVisible).IsEqual(finalVisibility);

    // values should be reset
    workTextureRect.ShowValues();
    await TestSnapshots.VerifyViewport(
      subviewport,
      "match/walls",
      $"{nameof(TestWorkTextureRect)}.{nameof(ValuesRedeemed_UpdatesExpectedState)}",
      allowSharedSnapshot: true);
  }
}
