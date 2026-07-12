namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents a single instance of a card in play during a match.
/// </summary>
public interface ICardInstance {
  public Guid Id { get; }
  /// <summary>
  /// The <see cref="ICardDefinition"/> of this instance.
  /// </summary>
  public ICardDefinition Definition { get; }
  /// <summary>
  /// The effective cost to play the card.
  /// </summary>
  public int CurrentCost { get; }
}
