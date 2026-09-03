using System.Numerics;

namespace vmd.ccg.Core;

public record LayoutConstraints(
  float AvailableWidth,
  float MaxGap = default,
  float MaxOverlapRatio = 0.9f
) { }

public record Transform(
  Vector2 Position = default,
  int ZIndex = default
);

public static class Layout {
  public static Transform[] LayoutHorizontal(LayoutConstraints constraints, IEnumerable<float> widths) {
    var widthsSum = widths.Sum();

    var effectiveGap = 0f;
    if (widths.Count() > 1) {
      effectiveGap = Math.Min(constraints.MaxGap, (constraints.AvailableWidth - widthsSum) / (widths.Count() - 1));
    }

    var totalWidth = widthsSum + (effectiveGap * (widths.Count() - 1));

    var i = 0;
    var currentPosition = (constraints.AvailableWidth - totalWidth) / 2;
    var zIndex = 0;
    Transform[] transforms = new Transform[widths.Count()];

    foreach (var o in widths) {
      transforms[i++] = new Transform(
        new Vector2(currentPosition, 0),
        zIndex
      );

      currentPosition += Math.Max(o + effectiveGap, o * (1 - constraints.MaxOverlapRatio));
      if (effectiveGap < 0) {
        zIndex++;
      }
    }

    return transforms;
  }
}
