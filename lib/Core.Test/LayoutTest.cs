using System.Numerics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace vmd.ccg.Core.Test;

public class LayoutTest {
  public static IEnumerable<Vector2> GenerateSizes(int count = 5) => Enumerable.Range(0, count).Select(_ => new Vector2(30, 40));

  [Theory]
  [InlineData(200)]
  [InlineData(120)]
  [InlineData(0)]
  public Task LayoutHorizontal_MatchesSnapshot(float availableWidth) {
    var constraints = new LayoutConstraints(availableWidth, 10);
    var sizes = GenerateSizes().ToArray();

    var layout = Layout.LayoutHorizontal(constraints, sizes.Select(s => s.X));

    var imageWidth = Math.Max(constraints.AvailableWidth, layout.Last().Position.X + sizes.Last().X);

    using var image = new Image<Rgba32>(
      (int)Math.Ceiling(imageWidth),
      (int)Math.Ceiling(sizes.Max(size => size.Y)),
      new Rgba32(255, 255, 255)
    );
    var pixelZIndexes = new int[image.Width, image.Height];
    for (var y = 0; y < image.Height; y++) {
      for (var x = 0; x < image.Width; x++) {
        pixelZIndexes[x, y] = int.MinValue;
      }
    }

    for (var index = 0; index < sizes.Length; index++) {
      var size = sizes[index];
      var position = layout[index].Position;
      var zIndex = layout[index].ZIndex;
      var color = new Rgba32(
        (byte)(64 + index * 97 % 192),
        (byte)(64 + index * 53 % 192),
        (byte)(64 + index * 193 % 192)
      );

      for (var y = (int)position.Y; y < position.Y + size.Y; y++) {
        for (var x = (int)position.X; x < position.X + size.X; x++) {
          if (zIndex >= pixelZIndexes[x, y]) {
            image[x, y] = color;
            pixelZIndexes[x, y] = zIndex;
          }
        }
      }
    }

    return Verify(image);
  }
}
