using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Match.Walls;

namespace vmd.ccg.Godot;


/// <summary>
/// A <see cref="IReadOnlyCardRepository"/> implementation that generates cards.
/// </summary>
[GlobalClass]
public partial class TestCardRepository(IDictionary<int, int> cardApCosts = null) :
  Resource,
  IReadOnlyCardRepository,
  ICardArtTextureRepository,
  IWorkArtTextureRepository {
  private readonly Dictionary<int, int> _cardApCosts = cardApCosts?.ToDictionary() ?? [];
  protected internal record TestCard(int Index, CardDefinition Definition, Texture2D Art);
  protected internal readonly Dictionary<Guid, TestCard> cards = [];

  public TestCardRepository() : this(null) { }

  private TestCard Ensure(Guid id) {
    if (cards.TryGetValue(id, out var existing)) {
      return existing;
    }

    var index = cards.Count;
    int? cardApCost = null;
    if (_cardApCosts.TryGetValue(index, out var specifiedCardApCost)) {
      cardApCost = specifiedCardApCost;
    }
    var cardData = GetNextTestCardData(index, cardApCost);
    var testCard = new TestCard(index, GetTestCardDefinition(cardData), cardData.Art);
    cards[id] = testCard;
    return testCard;
  }

  public ValueTask<CardDefinition> Get(Guid id, CancellationToken ct = default)
    => ValueTask.FromResult(Ensure(id).Definition);

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default)
    => ValueTask.FromResult(true);

  public static readonly IReadOnlyList<string> TestCardPaths = [
      "res://testdata/san_antonio_no_bushi.tres",
      "res://testdata/i_flowers.tres",
      "res://testdata/long_name_card.tres",
      "res://testdata/props.tres",
  ];
  public static readonly IReadOnlyList<CardData> TestCards = [.. TestCardPaths.Select(GD.Load<CardData>)];

  public static Texture2D GetRandomCardArt() => TestCards[Random.Shared.Next(0, TestCards.Count)].Art;

  Texture2D ICardArtTextureRepository.Get(Guid id) => Ensure(id).Art;

  Texture2D IWorkArtTextureRepository.Get(Guid id) => ((ICardArtTextureRepository)this).Get(id);

  public static CardData GetNextTestCardData(int cardIndex, int? currentCost = null) {
    if (cardIndex < TestCards.Count) {
      return TestCards[cardIndex];
    }
    else {
      return new WorkCardData {
        Name = $"Card {cardIndex + 1}",
        Art = GetRandomCardArt(),
        CurrentCost = currentCost ?? cardIndex + 1,
        Size = new Vector2I(1, 1),
      };
    }
  }

  public static WorkCardDefinition GetTestCardDefinition(CardData cardData)
    => new(Guid.NewGuid(), cardData.Name, cardData.CurrentCost, new WallVector(2, 2));

  public static WorkCardDefinition GetNextTestCardDefinition(int cardIndex) {
    var cardData = GetNextTestCardData(cardIndex);
    return GetTestCardDefinition(cardData);
  }

  public static CardInstance GetNextTestCardInstance(int cardIndex)
    => new(GetNextTestCardDefinition(cardIndex));

  public static List<WorkCardDefinition> GenerateTestCardDefinitions(int count, bool random = false, bool reverse = false) {
    List<WorkCardDefinition> cards = [];
    for (int i = 0; i < count; i++) {
      if (random) {
        cards.Add(new WorkCardDefinition(Guid.NewGuid(), $"Card {i}", Random.Shared.Next(1, 4), new WallVector(2, 2)));
      }
      else {
        var cardData = GetNextTestCardDefinition(i);
        cards.Add(cardData);
      }
    }

    if (reverse) {
      cards.Reverse();
    }

    return cards;
  }

  public static IEnumerable<CardInstance> GenerateTestCardInstances(int count, bool random = false)
    => GenerateTestCardDefinitions(count, random).Select(definition => new CardInstance(definition));
}
