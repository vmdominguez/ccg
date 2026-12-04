namespace vmd.ccg.Godot.Cards;

using System.Collections.Generic;
using global::Godot;

/// <summary>
/// Data structure for rendering cards.
/// </summary>
public record CardData(string Name, Texture2D Art, int BaseCost, string? Description = null, IEnumerable<string>? Keywords = null);

public record WorkCardData(string Name, Texture2D Art, int BaseCost, Vector2I Size, IEnumerable<string>? Keywords = null)
  : CardData(Name, Art, BaseCost, Keywords: Keywords);
