namespace vmd.ccg.Godot.Cards;

using global::Godot;

/// <summary>
/// Data structure for rendering cards.
/// </summary>
public record CardData(string Name, Texture2D Art, int BaseCost, string? Description = null);

public record WorkCardData(string Name, Texture2D Art, int BaseCost, Vector2I Size) : CardData(Name, Art, BaseCost);
