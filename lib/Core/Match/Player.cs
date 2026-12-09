using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents the state of a player within a single match.
/// </summary>
public class Player(int id, IEnumerable<CardDefinition> initialCards, int baseAP = 1, int maxStartAP = 6) {
  public int Id => id;
  internal int BaseAP { get; } = baseAP;
  /// <summary>
  /// The amount of AP this player starts with each turn.
  /// </summary>
  public int StartAP { get; internal set; } = baseAP;
  /// <summary>
  /// The maximum AP that this player can start their turn with.
  /// </summary>
  public int MaxStartAP { get; } = maxStartAP;
  /// <summary>
  /// Indicates whether this player's team is the match's current team and the player has NOT ended their turn.
  /// </summary>
  public bool Active { get; internal set; } = false;
  /// <summary>
  /// The current amount of AP player has.
  /// </summary>
  public int AP { get; internal set; }
  private readonly List<CardInstance> _hand = [];
  /// <summary>
  /// The player's current hand.
  /// </summary>
  public IReadOnlyList<CardInstance> Hand => _hand;
  internal IReadOnlyList<int> InitialCardIds => [.. initialCards.Select(c => c.Id)];
  /// <summary>
  /// The player's remaining unplayed cards.
  /// </summary>
  private readonly Stack<CardDefinition> _deck = new(initialCards);
  internal IReadOnlyCollection<CardDefinition> Deck => _deck;
  public int DeckCount => _deck.Count;

  /// <summary>
  /// Draw a single card from the top of the deck.
  /// </summary>
  /// <returns>The drawn card.</returns>
  /// <exception cref="InvalidOperationException" />
  internal CardInstance Draw() {
    if (_deck.Count == 0) {
      throw new InvalidOperationException("Deck is empty");
    }
    var cardDefinition = _deck.Pop();
    var cardInstance = new CardInstance(cardDefinition);
    _hand.Add(cardInstance);
    return cardInstance;
  }

  /// <summary>
  /// Removes a card from the player's hand.
  /// </summary>
  /// <param name="cardIndex">The index within the player's hand of the card to remove.</param>
  /// <returns>true if item is successfully removed; otherwise, false. This method also returns false if item was not found in the player's hand.</returns>
  internal bool Remove(CardInstance card) => _hand.Remove(card);
}
