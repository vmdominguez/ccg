namespace vmd.ccg.Core;

/// <summary>
/// Represents the definition of a single card.
/// </summary>
public interface ICardDefinition {
  /// <summary>
  /// Unique identifier for this card.
  /// </summary>
  public Guid Id { get; }
  /// <summary>
  /// The name of the card.
  /// </summary>
  public string Name { get; }
  /// <summary>
  /// The base paint cost to play this card.
  /// </summary>
  public int BaseCost { get; }
}
