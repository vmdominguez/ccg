namespace vmd.ccg.Godot.Cards;

using global::Godot;
using vmd.ccg.Core.Cards;

/// <summary>
/// Data structure for rendering cards.
/// </summary>
public record CardData(string Name, Texture2D Art, int BaseCost, string? Description = null) {
  public static CardData From(CardDefinition definition, Texture2D art) => definition switch {
    WorkCardDefinition workCardDefinition => WorkCardData.From(workCardDefinition, art),
    _ => new CardData(definition.Name, art, definition.BaseCost, definition.Description)
  };
}

public record WorkCardData(string Name, Texture2D Art, int BaseCost, Vector2I Size)
  : CardData(Name, Art, BaseCost) {
  public static WorkCardData From(WorkCardDefinition definition, Texture2D art)
    => new(definition.Name, art, definition.BaseCost, definition.Size.ToGodotI());
}
