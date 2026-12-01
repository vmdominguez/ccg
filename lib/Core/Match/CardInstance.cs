using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents a single instance of a card in play during a match.
/// </summary>
public class CardInstance(CardDefinition definition) {
  /// <summary>
  /// The <see cref="CardDefinition"/> of this instance.
  /// </summary>
  public CardDefinition Definition { get; } = definition;
  /// <summary>
  /// The effective cost to play the card.
  /// </summary>
  public int CurrentCost { get; internal set; } = definition.BaseCost;

  protected List<CardEffect> _effects = [];
  public IReadOnlyList<CardEffect> Effects => _effects;
  internal void AddEffect(CardEffect effect) => _effects.Add(effect);
  internal bool RemoveEffect(CardEffect effect) => _effects.Remove(effect);
}
