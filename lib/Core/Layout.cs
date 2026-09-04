using System.Numerics;

namespace vmd.ccg.Core;

public record LayoutConstraints(
  float AvailableWidth,
  float MaxGap = default,
  float MinOverlapRatio = 0.1f,
  float MaxOverlapRatio = 0.9f
) { }

public record Transform(
  Vector2 Position = default,
  int ZIndex = default
);

public static class Layout {
  public static Transform[] LayoutHorizontal(LayoutConstraints constraints, IEnumerable<float> widths) {
    if (!widths.Any()) {
      return [];
    }

    var widthsSum = widths.Sum();

    // this would be the gap if we spaced every object out evenly throught the available width...
    var maxSpreadGap = (constraints.AvailableWidth - widthsSum) / (widths.Count() - 1);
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

    var totalWidth = offsets.SkipLast(1).Sum() + widths.Last();

    var i = 0;
    var currentPosition = (constraints.AvailableWidth - totalWidth) / 2;
    var zIndex = 0;
    Transform[] transforms = new Transform[widths.Count()];

    foreach (var w in widths) {
      transforms[i] = new Transform(
        new Vector2(currentPosition, 0),
        zIndex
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
