using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace vmd.ccg.Godot.Match.Walls;

[Tool]
public partial class WallSectionTargetRect : Control {
  private static readonly List<Texture2D> CornerTextures = [..
    Enumerable.Range(1, 4)
    .Select(i => GD.Load<Texture2D>($"res://art/img/target-corner-{i}.png"))
  ];

  private IEnumerable<TextureRect> TextureRects => GetChildren().OfType<TextureRect>();

  public void ShuffleCornerTextures() {
    foreach (var textureRect in TextureRects) {
      textureRect.Texture = CornerTextures[Random.Shared.Next(0, CornerTextures.Count)];
    }
  }

  public override void _Ready() {
    ShuffleCornerTextures();
  }

  public override void _Notification(int what) {
    switch ((long)what) {
      // shuffle textures each time the rect becomes invisible
      case NotificationVisibilityChanged:
        if (!Visible) {
          ShuffleCornerTextures();
        }
        break;
      // adjust the texture sizes to fit within the rect
      case NotificationResized:
        var effectiveDimension = Math.Min(Size.X, Size.Y) / 2;
        foreach (var textureRect in TextureRects) {
          textureRect.Size = Vector2.One * effectiveDimension;
        }
        break;
    }
  }
}
