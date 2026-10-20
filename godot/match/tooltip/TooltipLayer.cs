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
    Tooltip.Visible = true;
    Tooltip.ResetSize();

    var tooltipOffset = offset ?? Vector2.Zero;
    var position = targetRect.Position + new Vector2(targetRect.Size.X, 0) + tooltipOffset;
    if (position.X + Tooltip.Size.X > GetViewport().GetVisibleRect().End.X) {
      // not enough room on the right; place on the left
      position.X = targetRect.Position.X - Tooltip.Size.X - tooltipOffset.X;
    }
    Tooltip.Position = position;
  }

  public void HideTooltip() {
    Tooltip.Visible = false;
  }
}
