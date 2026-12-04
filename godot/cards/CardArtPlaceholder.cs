using System;
using System.Linq;
using Godot;
using vmd.ccg.Godot.Test;

namespace vmd.ccg.Godot.Cards;

public static class CardArtPlaceholder {
  public const string Directory = "res://art/img";

  public static Texture2D Next(int? index = null) {
    var files = DirAccess.GetFilesAt(Directory);
    var cardArtPlaceholderFiles = files.Where(file => file.StartsWith("card-art-placeholder", StringComparison.OrdinalIgnoreCase) && file.EndsWith(".png", StringComparison.OrdinalIgnoreCase));

    if (index is null || (index >= 0 && index < cardArtPlaceholderFiles.Count())) {
      var chosenFile = cardArtPlaceholderFiles.ElementAt(index ?? Random.Shared.Next(cardArtPlaceholderFiles.Count()));
      return GD.Load<Texture2D>($"{Directory}/{chosenFile}");
    }
    else {
      return TestColors.NextImage(index ?? 0, new(400, 300));
    }
  }
}
