namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents the state of a player within a single match.
/// </summary>
public class Player(int id, string name, IEnumerable<ICardDefinition> initialCards, int baseAP = 3) {
  public int Id => id;
  public string Name => name;
  internal int BaseAP { get; } = baseAP;
  /// <summary>
  /// The amount of AP this player starts with each turn.
  /// </summary>
  public int StartAP { get; internal set; } = baseAP;
  /// <summary>
  /// The current amount of AP player has.
  /// </summary>
  public int AP { get; internal set; }
  private readonly List<ICardDefinition> _hand = [];
  /// <summary>
  /// The player's current hand.
  /// </summary>
  public IReadOnlyList<ICardDefinition> Hand => _hand;
  internal IReadOnlyList<Guid> InitialCardIds => [.. initialCards.Select(c => c.Id)];
  /// <summary>
  /// The player's remaining unplayed cards.
  /// </summary>
  internal Stack<ICardDefinition> deck = new(initialCards);
  public int DeckCount => deck.Count;

  /// <summary>
  /// Draw a single card from the top of the deck.
  /// </summary>
  /// <returns>The drawn card.</returns>
  /// <exception cref="InvalidOperationException" />

  internal ICardDefinition Draw() {
    if (deck.Count == 0) {
      throw new InvalidOperationException("Deck is empty");
    }
    var card = deck.Pop();
    _hand.Add(card);
    return card;
  }
}
