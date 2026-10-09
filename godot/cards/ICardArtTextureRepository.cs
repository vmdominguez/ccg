using System;
using Godot;

namespace vmd.ccg.Godot.Cards;

/// <summary>
/// Interface for a repository to retrieve card art based on <see cref="Core.Cards.CardDefinition.Id"/>.
/// </summary>
public interface ICardArtTextureRepository {
  public Texture2D Get(Guid id);
}
