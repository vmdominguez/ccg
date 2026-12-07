using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using Godot;
using vmd.ccg.Godot.Match.Tooltip;
using vmd.ccg.Godot.Works;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match.Tooltip;

[TestSuite]
[RequireGodotRuntime]
public class TestTooltip {
  [TestCase(1000, 300, 416, 1000 - TooltipLayer.MarginX, TestName = "ShrinksOnRightWhenItHasMoreRoom")]
  [TestCase(1000, 600, TooltipLayer.MarginX, 584, TestName = "ShrinksOnLeftWhenItHasMoreRoom")]
  [TestCase(2000, 100, 216, 1016, TestName = "KeepsMaxWidthOnRight")]
  [TestCase(2000, 1500, 684, 1484, TestName = "KeepsMaxWidthOnLeft")]
  public static async Task ShowTooltip_FitsBesideTarget(int viewportWidth, float targetX, float expectedStartX, float expectedEndX) {
    var viewport = AddNode(new SubViewport() { Size = new Vector2I(viewportWidth, 600) });
    var layer = new TooltipLayer();
    viewport.AddChild(layer);

    layer.ShowTooltip(new Rect2(targetX, 0, 100, 100), [new CardsKeywordTooltipContent("Added Art")], new Vector2(16, 0));
    for (var i = 0; i < 3; i++) {
      await layer.ToSignal(layer.GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    AssertThat(layer.Tooltip.Position.X).IsEqualApprox(expectedStartX, 1);
    AssertThat(layer.Tooltip.Position.X + layer.Tooltip.Size.X).IsEqualApprox(expectedEndX, 1);
  }

  [TestCase]
  public static async Task MatchesSnapshot() {
    var root = new Node();
    AddNode(root);

    var scene = GD.Load<PackedScene>("res://match/tooltip/tooltip.tscn");
    var tooltip = scene.Instantiate<Godot.Match.Tooltip.Tooltip>();
    tooltip.Content = [new WorkArtistsTooltipContent(
      TestCardCollection.Shared.First(c => c.Kind == TestCardData.CardDefinitionKind.Work).GetResource<WorkData>("work")!
    )];

    var subviewport = new SubViewport() {
      TransparentBg = true,
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
    };

    root.AddChild(subviewport);
    subviewport.AddChild(tooltip);

    // Claude:
    // Control.Size follows the minimum size via a deferred update, so after a single frame it can
    // still be stale (just the panel's 20x20 content margins). Resize synchronously instead.
    tooltip.ResetSize();
    AssertThat(tooltip.Size.X).IsGreater(0);
    AssertThat(tooltip.Size.Y).IsGreater(0);
    subviewport.Size = (Vector2I)tooltip.Size.Ceil();

    await TestSnapshots.VerifyViewport(
      subviewport,
      "match/tooltip",
      $"{nameof(TestTooltip)}.{nameof(MatchesSnapshot)}"
    );
  }
}
