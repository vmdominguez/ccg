using System.Collections.ObjectModel;

namespace vmd.ccg.Core.Match;

public readonly record struct PlayerId(int Value) {
  public override string ToString() {
    return Value.ToString();
  }
};

public class Player {
  public PlayerId Id { get; }
  /// <summary>
  /// The name of this player.
  /// </summary>
  public string Name { get; }
  private readonly int initialHealth;
  /// <summary>
  /// The player's remaining HP.
  /// </summary>
  public int InitialHealth => initialHealth;
  public int Health { get; internal set; }
  /// <summary>
  /// The maximum amount of paint this player can have.
  /// </summary>
  public int MaxPaint { get; internal set; } = 1;
  /// <summary>
  /// The current amount of paint this player has.
  /// </summary>
  public int Paint { get; internal set; }
  private readonly List<Guid> initialCardIds;
  protected internal IReadOnlyList<Guid> InitialCards => initialCardIds;
  /// <summary>
  /// The player's remaining unplayed cards.
  /// </summary>
  protected internal Stack<ICardDefinition> deck;
  public IReadOnlyList<ICardDefinition> Deck => [.. deck];
  /// <summary>
  /// The number of cards remaining in the player's deck.
  /// </summary>
  public int DeckCount => deck.Count;
  protected readonly List<ICardDefinition> hand = [];
  /// <summary>
  /// The player's current hand.
  /// </summary>
  public IReadOnlyList<ICardDefinition> Hand => hand;
  protected readonly ReadOnlyDictionary<int, List<ICardInstance>> walls;
  /// <summary>
  /// The player's cards in play, keyed by wall index (0-based).
  /// </summary>
  public IReadOnlyDictionary<int, IReadOnlyList<ICardInstance>> Walls =>
    walls.ToDictionary(
      kvp => kvp.Key,
      kvp => kvp.Value as IReadOnlyList<ICardInstance>
    );

  public Player(
    PlayerId id,
    string name,
    IEnumerable<ICardDefinition> cards,
    int initialHealth = 30,
    int numWalls = 2
  ) {
    Id = id;
    Name = name;
    this.initialHealth = initialHealth;
    Health = initialHealth;
    initialCardIds = [.. cards.Select(c => c.Id)];
    deck = new(cards);
    Dictionary<int, List<ICardInstance>> tmpWalls = [];
    for (int i = 0; i < numWalls; i++) {
      tmpWalls.Add(i, []);
    }
    walls = new(tmpWalls);
  }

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
    hand.Add(card);
    return card;
  }
}
