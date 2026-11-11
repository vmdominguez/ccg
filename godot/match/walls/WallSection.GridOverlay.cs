using System.Collections.Generic;
using Godot;
using vmd.ccg.Core;

namespace vmd.ccg.Godot.Match.Walls;

public partial class WallSection {
  private GridOverlay Overlay => this.EnsureControlNode<GridOverlay>("Overlay", n => n.Visible = false);

  private partial class GridOverlay : Control {
    public static readonly Color Color = Colors.White;
    public static readonly Color DimColor = new(0.3f, 0.3f, 0.3f, 0.6f);
    public const float LineWidth = 4.0f;

    private readonly HashSet<WallVector> _highlightedCells = [];

    public override void _Ready() {
      SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
      MouseFilter = MouseFilterEnum.Ignore;
      QueueRedraw();
    }

    public void SetHighlightedCells(IEnumerable<WallVector> cells) {
      _highlightedCells.Clear();
      foreach (var cell in cells) {
        _highlightedCells.Add(cell);
      }
      QueueRedraw();
    }

    public void ClearHighlightedCells() {
      _highlightedCells.Clear();
      QueueRedraw();
    }

    public override void _Draw() {
      var ancestor = GetParent();
      WallSection? wallSection = null;
      while (ancestor is not null) {
        if (ancestor is WallSection ws) {
          wallSection = ws;
          break;
        }
        ancestor = ancestor.GetParent();
      }
      if (wallSection is null) {
        GD.PushWarning($"{nameof(WallSection)} not found");
        return;
      }
      if (wallSection.WallSectionSize == Vector2I.Zero || wallSection.WallSectionSize.X < 0 || wallSection.WallSectionSize.Y < 0) {
        return;
      }

      // first dim non-highlighted cells, if there are any highlighted cells
      if (_highlightedCells.Count != 0) {
        for (var col = 0; col < wallSection.WallSectionSize.X; col++) {
          for (var row = 0; row < wallSection.WallSectionSize.Y; row++) {
            var cell = new WallVector(col, row);
            if (_highlightedCells.Contains(cell)) {
              continue;
            }

            DrawRect(new Rect2(cell.ToGodot() * wallSection.CellSize, wallSection.CellSize), DimColor);
          }
        }
      }

      for (var col = 0; col <= wallSection.WallSectionSize.X; col++) {
        var x = col * wallSection.CellSize.X;
        DrawLine(new Vector2(x, 0), new Vector2(x, Size.Y), Color, LineWidth);
      }
      for (var row = 0; row <= wallSection.WallSectionSize.Y; row++) {
        var y = row * wallSection.CellSize.Y;
        DrawLine(new Vector2(0, y), new Vector2(Size.X, y), Color, LineWidth);
      }
    }
  }
}
