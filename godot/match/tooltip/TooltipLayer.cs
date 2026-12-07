using System.Collections.Generic;
using Godot;

namespace vmd.ccg.Godot.Match.Tooltip;

[Tool]
public partial class TooltipLayer : CanvasLayer {
  public const float MarginX = 8;
  private Rect2? _targetRect;
  private Vector2? _offset;

  public Tooltip Tooltip => this.EnsureNode("Tooltip", () => {
    var tooltipScene = GD.Load<PackedScene>("res://match/tooltip/tooltip.tscn");
    var tooltip = tooltipScene.Instantiate<Tooltip>();
    tooltip.Resized += PositionTooltip;
    return tooltip;
  });

  public void ShowTooltip(Rect2 targetRect, IEnumerable<Control> content, Vector2? offset) {
    _targetRect = targetRect;
    _offset = offset;

    if (GetNodeOrNull("Tooltip") is { } existingTooltip) {
      existingTooltip.Free();
    }

    Tooltip.Content = [.. content];

    PositionTooltip();
  }

  public void PositionTooltip() {
    if (_targetRect is not { } targetRect) {
      return;
    }

    var tooltipOffset = _offset ?? Vector2.Zero;
    var visibleRect = GetViewport().GetVisibleRect();
    var rightStartX = targetRect.End.X + tooltipOffset.X;
    var leftEndX = targetRect.Position.X - tooltipOffset.X;
    var rightRoom = visibleRect.End.X - rightStartX;
    var leftRoom = leftEndX - visibleRect.Position.X;

    // prefer the right; use the left if the tooltip only fits there, or if it fits on neither side but the left is wider
    var placeLeft = Tooltip.Size.X > rightRoom && (Tooltip.Size.X <= leftRoom || leftRoom > rightRoom);
    var room = placeLeft ? leftRoom : rightRoom;
    if (Tooltip.Size.X > room) {
      // not enough room on either side; shrink to fit, keeping a gap from the viewport's edge
      Tooltip.CustomMaximumSize = new Vector2(Mathf.Max(room - MarginX, 0), Tooltip.CustomMaximumSize.Y);
    }

    Tooltip.Position = new Vector2(
      placeLeft ? leftEndX - Tooltip.Size.X : rightStartX,
      targetRect.Position.Y + tooltipOffset.Y
    );
  }

  public void HideTooltip() => Tooltip.QueueFree();
}
