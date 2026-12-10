namespace vmd.ccg.Godot.Cards;

using System.Collections.Generic;
using global::Godot;
using vmd.ccg.Core.Cards;

/// <summary>
/// Data structure for rendering cards.
/// </summary>
public record CardViewModel(string Name, Texture2D Art, int BaseCost, string? Description = null, IEnumerable<string>? Keywords = null);

public record WorkCardViewModel(string Name, Texture2D Art, int BaseCost, Vector2I Size, IEnumerable<string>? Keywords = null)
  : CardViewModel(Name, Art, BaseCost, Keywords: Keywords);

public static class CardDefinitionExtensions {
  // this might move to core...
  public static readonly string[] AugmentedCardDefinitionKeywords = ["Added Art"];

  public static CardViewModel ToViewModel(this CardDefinition cardDefinition, string name, Texture2D art, string? description = null) => cardDefinition switch {
    WorkCardDefinition workCardDefinition => new WorkCardViewModel(name, art, workCardDefinition.BaseCost, workCardDefinition.Size.ToGodotI(), workCardDefinition is AugmentWorkCardDefinition ? AugmentedCardDefinitionKeywords : null),
    _ => new CardViewModel(name, art, cardDefinition.BaseCost, description),
  };
}
