namespace vmd.ccg.Godot.Cards;

using System.Collections.Generic;
using global::Godot;

/// <summary>
/// Data structure for rendering cards.
/// </summary>
public record CardViewModel(string Name, Texture2D Art, int BaseCost, string? Description = null, IEnumerable<string>? Keywords = null);

public record WorkCardViewModel(string Name, Texture2D Art, int BaseCost, Vector2I Size, IEnumerable<string>? Keywords = null)
  : CardViewModel(Name, Art, BaseCost, Keywords: Keywords);
