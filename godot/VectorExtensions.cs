using System;
using Godot;
using vmd.ccg.Core;

namespace vmd.ccg.Godot;

public static class VectorExtensions {
  public static Vector2 ToGodot(this WallVector wallVector) => new(wallVector.X, wallVector.Y);
  public static Vector2I ToGodotI(this WallVector wallVector) => new(wallVector.X, wallVector.Y);

  public static WallVector ToWallVectorFloor(this Vector2 v) => new((int)Math.Floor(v.X), (int)Math.Floor(v.Y));
  public static WallVector ToWallVector(this Vector2I v) => new(v.X, v.Y);
}
