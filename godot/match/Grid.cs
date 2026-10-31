using Godot;

namespace vmd.ccg.Godot.Match;

/// <summary>
/// Generic control for drawing a grid.
/// </summary>
[Tool]
[GlobalClass]
public partial class Grid : GridContainer {
  [Export] public Color LineColor { get; set; } = Colors.White;
  [Export] public float LineWidth { get; set; } = 2.0f;
  [Export]
  public Vector2I GridSize {
    get;
    set {
      if (value.X < 1 || value.Y < 1) {
        GD.PushError($"Cannot set a dimension of {nameof(GridSize)} to less than 1");
        return;
      }
      field = value;
      Columns = value.X;
    }
  } = new(1, 1);
  public Vector2 CellSize => Size / GridSize;

  public override void _Draw() {
    for (var col = 0; col <= GridSize.X; col++) {
      var x = col * CellSize.X;
      DrawLine(new Vector2(x, 0), new Vector2(x, Size.Y), LineColor, LineWidth);
    }
    for (var row = 0; row <= GridSize.Y; row++) {
      var y = row * CellSize.Y;
      DrawLine(new Vector2(0, y), new Vector2(Size.X, y), LineColor, LineWidth);
    }
  }
}
