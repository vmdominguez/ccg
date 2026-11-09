using vmd.ccg.Core;

namespace vmd.ccg.Godot.Test.Match.Walls;

public class TestWorkValues(int[,] values) : IWorkValues {
  private readonly int[,] _values = values;
  public WallVector Size => new(_values.GetLength(0), _values.GetLength(1));
  public int this[int x, int y] => _values[x, y];
  public int this[WallVector position] => this[position.X, position.Y];
}
