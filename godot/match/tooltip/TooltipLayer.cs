using System.Collections.Generic;
using Godot;

namespace vmd.ccg.Godot.Match.Tooltip;

[Tool]
public partial class TooltipLayer : CanvasLayer {
  public Tooltip Tooltip => this.EnsureNode("Tooltip", () => {
    var tooltipScene = GD.Load<PackedScene>("res://match/tooltip/tooltip.tscn");
    var tooltip = tooltipScene.Instantiate<Tooltip>();
    tooltip.Visible = false;
    return tooltip;
  });

  public void ShowTooltip(Rect2 targetRect, IEnumerable<Control> content, Vector2? offset) {
    Tooltip.Content = [.. content];
    Tooltip.Position = targetRect.Position + new Vector2(targetRect.Size.X, 0) + (offset ?? Vector2.Zero);
    Tooltip.Visible = true;
  }

  public void HideTooltip() {
    Tooltip.Visible = false;
  }
}
