using System;
using System.Linq;
using Godot;

namespace vmd.ccg.Godot.Cards;

public static class CardArtPlaceholder {
  public const string Directory = "res://art/img";

  public static Texture2D Next() {
    var files = DirAccess.GetFilesAt(Directory);
    var cardArtPlaceholderFiles = files.Where(file => file.StartsWith("card-art-placeholder", StringComparison.OrdinalIgnoreCase) && file.EndsWith(".png", StringComparison.OrdinalIgnoreCase));
    var chosenFile = cardArtPlaceholderFiles.ElementAt(Random.Shared.Next(cardArtPlaceholderFiles.Count()));
    return GD.Load<Texture2D>($"{Directory}/{chosenFile}");
  }
}
