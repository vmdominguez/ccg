using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Cards;

/// <summary>
/// Resolves <see cref="CardData"/> from a <see cref="CardInstance"/>.
/// </summary>
public interface ICardDataRepository {
  public CardData Create(CardInstance instance);
}
