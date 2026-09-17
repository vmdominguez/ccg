using Godot;
using vmd.ccg.Core;

namespace vmd.ccg.Godot;

public static class VectorExtensions {
  public static Vector2 ToGodot(this WallVector wallVector) => new(wallVector.X, wallVector.Y);
}
