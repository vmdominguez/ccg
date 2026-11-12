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
  [TestCase]
  public static async Task MatchesSnapshot() {
    var root = new Node();
    AddNode(root);

    var scene = GD.Load<PackedScene>("res://match/tooltip/tooltip.tscn");
    var tooltip = scene.Instantiate<Godot.Match.Tooltip.Tooltip>();
    tooltip.Content = [new WorkArtistsTooltipContent(
      TestCardCollection.Shared.First(c => c.Kind == TestCard.CardDefinitionKind.Work).GetResource<WorkData>("work")!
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
