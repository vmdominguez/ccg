using System.Collections;

namespace vmd.ccg.Core;

/// <summary>
/// Our own vector data structure for working with walls, which have integer dimensions
/// and coordinates.
/// </summary>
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
  public readonly Dictionary<string, object> ToDictionary() => new() { ["x"] = X, ["y"] = Y };
  public static WallVector FromDictionary(IDictionary d) => new(d.Get<int>("x"), d.Get<int>("y"));
}

public interface IWorkValues {
  public WallVector Size { get; }
  public int this[int x, int y] { get; }
  public int this[WallVector position] { get; }
}
