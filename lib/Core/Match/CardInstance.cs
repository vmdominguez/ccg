using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents a single instance of a card in play during a match.
/// </summary>
public class CardInstance(CardDefinition definition) {
  public Guid Id { get; } = Guid.NewGuid();
  /// <summary>
  /// The <see cref="CardDefinition"/> of this instance.
  /// </summary>
  public CardDefinition Definition { get; } = definition;
  /// <summary>
  /// The effective cost to play the card.
  /// </summary>
  public int CurrentCost { get; internal set; } = definition.BaseCost;
}
