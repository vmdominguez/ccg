namespace vmd.ccg.Core;

public record struct WallVector(int X, int Y) {
  public static bool operator <(WallVector a, WallVector b)
    => a.X < b.X && a.Y < b.Y;

  public static bool operator >(WallVector a, WallVector b)
    => a.X > b.X && a.Y > b.Y;

  public static bool operator <=(WallVector a, WallVector b)
    => a.X <= b.X && a.Y <= b.Y;

  public static bool operator >=(WallVector a, WallVector b)
    => a.X >= b.X && a.Y >= b.Y;

  public static WallVector operator +(WallVector a, WallVector b)
    => new(a.X + b.X, a.Y + b.Y);

  public static WallVector operator -(WallVector a, WallVector b)
    => new(a.X - b.X, a.Y - b.Y);

  public override readonly string ToString() => $"({X},{Y})";
}

public record Work {
  public Guid Id { get; }
  public string Name { get; }
  public WallVector Size { get; }
  private readonly int[,] _values;
  public int this[WallVector position] {
    get => _values[position.X, position.Y];
  }

  public Work(Guid id, string name, WallVector size, int[,] values) {
    Id = id;
    Name = name;
    Size = size;

    _values = new int[size.X, size.Y];
    for (var x = 0; x < size.X; x++) {
      for (var y = 0; y < size.Y; y++) {
        if (x < values.GetLength(0) && y < values.GetLength(1)) {
          _values[x, y] = values[x, y];
        }
        else {
          _values[x, y] = 0;
        }
      }
    }
  }
}
