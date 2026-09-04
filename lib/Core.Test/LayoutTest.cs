using System.Numerics;
using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace vmd.ccg.Core.Test;

public class LayoutTest {
  public static IEnumerable<Vector2> GenerateSizes(int count = 5) => Enumerable.Range(0, count).Select(_ => new Vector2(30, 40));

  [Fact]
  public void LayoutHorizontal_WhenEmptyIEnumerable_ReturnsEmpty() {
    var layout = Layout.LayoutHorizontal(new LayoutConstraints(0), []);

    layout.Should().BeEmpty();
  }

  [Theory]
  [InlineData(200)]
  [InlineData(120)]
  [InlineData(0)]
  public Task LayoutHorizontal_MatchesSnapshot(float availableWidth) {
    var constraints = new LayoutConstraints(availableWidth, 10);
    var sizes = GenerateSizes().ToArray();

    var layout = Layout.LayoutHorizontal(constraints, sizes.Select(s => s.X));

    // Build a canvas that contains both the available space and any objects
    // extending beyond it, then use imageLeft to translate world X coordinates.
    var minX = Math.Min(0, layout.Min(transform => transform.Position.X));
    var maxX = Math.Max(
      constraints.AvailableWidth,
      layout.Zip(sizes).Max(item => item.First.Position.X + item.Second.X)
    );
    var imageLeft = (int)Math.Floor(minX);
    var imageRight = (int)Math.Ceiling(maxX);

    using var image = new Image<Rgba32>(
      Math.Max(1, imageRight - imageLeft),
      (int)Math.Ceiling(sizes.Max(size => size.Y)),
      new Rgba32(255, 255, 255)
    );
    // Store the highest Z-index written at each pixel so draw order does not
    // affect which object is visible when rectangles overlap.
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
      // Derive colors from the input index so snapshots remain deterministic.
      var color = new Rgba32(
        (byte)(64 + index * 97 % 192),
        (byte)(64 + index * 53 % 192),
        (byte)(64 + index * 193 % 192)
      );

      for (var y = (int)Math.Floor(position.Y); y < Math.Ceiling(position.Y + size.Y); y++) {
        for (var x = (int)Math.Floor(position.X); x < Math.Ceiling(position.X + size.X); x++) {
          var imageX = x - imageLeft;
          var imageY = y;

          if (zIndex >= pixelZIndexes[imageX, imageY]) {
            image[imageX, imageY] = color;
            pixelZIndexes[imageX, imageY] = zIndex;
          }
        }
      }
    }

    // Draw the world y-axis after the objects so it remains visible in the snapshot.
    var axisX = -imageLeft;
    if (axisX >= 0 && axisX < image.Width) {
      for (var y = 0; y < image.Height; y++) {
        image[axisX, y] = new Rgba32(220, 0, 0);
      }
    }

    return Verify(image);
  }
}
