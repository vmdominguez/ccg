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

  public void ShowTooltip(Vector2 atPosition, IEnumerable<Control> content) {
    Tooltip.Content = [.. content];
    Tooltip.Position = atPosition;
    Tooltip.Visible = true;
  }

  public void HideTooltip() {
    Tooltip.Visible = false;
  }
}
