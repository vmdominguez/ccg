using Godot;

namespace vmd.ccg.Godot.Test;

public static class TestColors {
  public static Color Next(int index) => Color.FromHsv(index * 0.618034f % 1f, 0.6f, 0.9f, 0.8f);

  public static ImageTexture ImageFrom(Color color, Vector2I imageSize) {
    var useMipmaps = false;
    var format = Image.Format.Rgba8;

    using var img = Image.CreateEmpty(imageSize.X, imageSize.Y, useMipmaps, format);
    img.Fill(color);

    return ImageTexture.CreateFromImage(img);
  }

  public static ImageTexture NextImage(int index, Vector2I imageSize) => ImageFrom(Next(index), imageSize);
}
