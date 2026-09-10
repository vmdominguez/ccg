using System.Collections;
using System.Numerics;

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

public record LayoutConstraints(
  float AvailableWidth = default,
  float MaxGap = default,
  float MinOverlapRatio = 0.1f,
  float MaxOverlapRatio = 0.9f,
  float Arc = default,
  float Radius = default
) { }

public record Transform(
  Vector2 Position = default,
  float Rotation = default,
  int ZIndex = default
);

public static class Layout {
  public static Transform[] LayoutHorizontal(LayoutConstraints constraints, IEnumerable<float> widths) {
    var widthsArray = widths.ToArray();
    if (widthsArray.Length == 0) {
      return [];
    }

    if (constraints.Arc == 0) {
      return LayoutLinear(constraints, widthsArray);
    }

    var arcWidth = 2 * constraints.Radius * MathF.Sin(constraints.Arc / 2);
    var linearLayout = LayoutLinear(
      constraints with { AvailableWidth = arcWidth },
      widthsArray
    );
    var arcOffsetX = (constraints.AvailableWidth - arcWidth) / 2;
    var arcCenterX = constraints.AvailableWidth / 2;
    var circleCenterY = MathF.Sqrt(MathF.Max(0, constraints.Radius * constraints.Radius - (arcWidth / 2) * (arcWidth / 2)));
    var transforms = new Transform[widthsArray.Length];

    for (var i = 0; i < widthsArray.Length; i++) {
      var width = widthsArray[i];
      var centerX = linearLayout[i].Position.X + width / 2 + arcOffsetX;
      var normalizedX = Math.Clamp((centerX - arcCenterX) / constraints.Radius, -1, 1);
      var angle = MathF.Asin(normalizedX);
      var pointY = circleCenterY - MathF.Sqrt(MathF.Max(0, constraints.Radius * constraints.Radius - (centerX - arcCenterX) * (centerX - arcCenterX)));

      transforms[i] = linearLayout[i] with {
        Position = new Vector2(centerX - width / 2, pointY),
        Rotation = angle
      };
    }

    return transforms;
  }

  private static Transform[] LayoutLinear(LayoutConstraints constraints, float[] widths) {
    var widthsSum = widths.Sum();

    // this would be the gap if we spaced every object out evenly throught the available width...
    var maxSpreadGap = widths.Length > 1
      ? (constraints.AvailableWidth - widthsSum) / (widths.Length - 1)
      : 0;
    // ...constrained by MaxGap
    maxSpreadGap = Math.Min(constraints.MaxGap, maxSpreadGap);
    var offsets = widths.Select(w => {
      var maxSpreadOffset = w + maxSpreadGap;
      // the offset constrained by MinOverlapRatio
      var minOffset = w * (1 - constraints.MinOverlapRatio);
      // the offset constrained by MaxOverlapRatio
      var maxOffset = w * (1 - constraints.MaxOverlapRatio);
      return Math.Min(Math.Max(maxSpreadOffset, maxOffset), minOffset);
    });

    var totalWidth = offsets.SkipLast(1).Sum() + widths[^1];

    var i = 0;
    var currentPosition = (constraints.AvailableWidth - totalWidth) / 2;
    var zIndex = 0;
    Transform[] transforms = new Transform[widths.Length];

    foreach (var w in widths) {
      transforms[i] = new Transform(
        Position: new Vector2(currentPosition, 0),
        ZIndex: zIndex
      );

      var currentOffset = offsets.ElementAt(i);
      currentPosition += currentOffset;
      if (currentOffset < w) {
        zIndex++;
      }

      i++;
    }

    return transforms;
  }
}
