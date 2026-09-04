using System.Numerics;
using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace vmd.ccg.Core.Test;

public class LayoutTest {
  public static IEnumerable<Vector2> GenerateSizes(int count = 5, float x = 30, float y = 40)
    => Enumerable.Range(0, count).Select(_ => new Vector2(x, y));

  [Fact]
  public void LayoutHorizontal_WhenEmptyIEnumerable_ReturnsEmpty() {
    var layout = Layout.LayoutHorizontal(new LayoutConstraints(0), []);

    layout.Should().BeEmpty();
  }

  private Task VerifyLayout(LayoutConstraints constraints, Vector2[] sizes, Transform[] layout) {
    // Build a canvas that contains both the available space and any rotated
    // objects extending beyond it, then translate world coordinates into pixels.
    var corners = layout.Zip(sizes).SelectMany(item => GetRotatedCorners(item.First, item.Second)).ToArray();
    var minX = Math.Min(0, corners.Min(corner => corner.X));
    var maxX = Math.Max(
      constraints.AvailableWidth,
      corners.Max(corner => corner.X)
    );
    var minY = Math.Min(0, corners.Min(corner => corner.Y));
    var maxY = corners.Max(corner => corner.Y);
    var imageLeft = (int)Math.Floor(minX);
    var imageRight = (int)Math.Ceiling(maxX);
    var imageTop = (int)Math.Floor(minY);
    var imageBottom = (int)Math.Ceiling(maxY);

    using var image = new Image<Rgba32>(
      Math.Max(1, imageRight - imageLeft),
      Math.Max(1, imageBottom - imageTop),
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

      var rotatedCorners = GetRotatedCorners(layout[index], size);
      var minObjectX = (int)Math.Floor(rotatedCorners.Min(corner => corner.X));
      var maxObjectX = (int)Math.Ceiling(rotatedCorners.Max(corner => corner.X));
      var minObjectY = (int)Math.Floor(rotatedCorners.Min(corner => corner.Y));
      var maxObjectY = (int)Math.Ceiling(rotatedCorners.Max(corner => corner.Y));
      var cosine = MathF.Cos(layout[index].Rotation);
      var sine = MathF.Sin(layout[index].Rotation);
      var center = position + size / 2;

      for (var y = minObjectY; y < maxObjectY; y++) {
        for (var x = minObjectX; x < maxObjectX; x++) {
          var delta = new Vector2(x + 0.5f, y + 0.5f) - center;
          var localX = cosine * delta.X + sine * delta.Y;
          var localY = -sine * delta.X + cosine * delta.Y;
          if (Math.Abs(localX) > size.X / 2 || Math.Abs(localY) > size.Y / 2) {
            continue;
          }

          var imageX = x - imageLeft;
          var imageY = y - imageTop;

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

    var axisY = -imageTop;
    if (axisY >= 0 && axisY < image.Height) {
      for (var x = 0; x < image.Width; x++) {
        image[x, axisY] = new Rgba32(220, 0, 0);
      }
    }

    return Verify(image);

  }

  private static IEnumerable<Vector2> GetRotatedCorners(Transform transform, Vector2 size) {
    var center = transform.Position + size / 2;
    var cosine = MathF.Cos(transform.Rotation);
    var sine = MathF.Sin(transform.Rotation);

    foreach (var corner in new[] {
      new Vector2(-size.X / 2, -size.Y / 2),
      new Vector2(size.X / 2, -size.Y / 2),
      new Vector2(size.X / 2, size.Y / 2),
      new Vector2(-size.X / 2, size.Y / 2)
    }) {
      yield return center + new Vector2(
        cosine * corner.X - sine * corner.Y,
        sine * corner.X + cosine * corner.Y
      );
    }
  }

  [Theory]
  [InlineData(200)]
  [InlineData(120)]
  [InlineData(0)]
  public Task LayoutHorizontal_MatchesSnapshot(float availableWidth) {
    var constraints = new LayoutConstraints(availableWidth, 10);
    var sizes = GenerateSizes().ToArray();

    var layout = Layout.LayoutHorizontal(constraints, sizes.Select(s => s.X));

    return VerifyLayout(constraints, sizes, layout);
  }

  [Theory]
  [InlineData(Math.PI / 3, 1)]
  [InlineData(Math.PI / 3, 2)]
  [InlineData(Math.PI / 3, 3)]
  [InlineData(Math.PI / 3, 4)]
  [InlineData(Math.PI / 3, 5)]
  [InlineData(Math.PI / 4, 1)]
  [InlineData(Math.PI / 4, 2)]
  public Task LayoutHorizontal_WithArc_MatchesSnapshot(float arc, int count) {
    var constraints = new LayoutConstraints(1024, Arc: arc, Radius: 1024);
    var sizes = GenerateSizes(count, 300, 400).ToArray();

    var layout = Layout.LayoutHorizontal(constraints, sizes.Select(s => s.X));

    return VerifyLayout(constraints, sizes, layout);
  }
}
