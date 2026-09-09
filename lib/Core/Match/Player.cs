using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents the state of a player within a single match.
/// </summary>
public class Player(int id, string name, IEnumerable<CardDefinition> initialCards, int baseAP = 3) {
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
  private readonly List<CardInstance> _hand = [];
  /// <summary>
  /// The player's current hand.
  /// </summary>
  public IReadOnlyList<CardInstance> Hand => _hand;
  internal IReadOnlyList<Guid> InitialCardIds => [.. initialCards.Select(c => c.Id)];
  /// <summary>
  /// The player's remaining unplayed cards.
  /// </summary>
  internal readonly Stack<CardDefinition> deck = new(initialCards);
  public int DeckCount => deck.Count;

  /// <summary>
  /// Draw a single card from the top of the deck.
  /// </summary>
  /// <returns>The drawn card.</returns>
  /// <exception cref="InvalidOperationException" />

  internal CardInstance Draw() {
    if (deck.Count == 0) {
      throw new InvalidOperationException("Deck is empty");
    }
    var cardDefinition = deck.Pop();
    var cardInstance = new CardInstance(cardDefinition);
    _hand.Add(cardInstance);
    return cardInstance;
  }
}
