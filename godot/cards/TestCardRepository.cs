using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Cards;


/// <summary>
/// A <see cref="IReadOnlyCardRepository"/> implementation that generates cards.
/// </summary>
[GlobalClass]
public partial class TestCardRepository(IDictionary<int, int> cardApCosts = null) : Resource, IReadOnlyCardRepository, ICardArtTextureRepository {
  private readonly Dictionary<int, int> _cardApCosts = cardApCosts?.ToDictionary() ?? [];
  protected internal record TestCard(CardDefinition Definition, Texture2D Art);
  protected internal readonly Dictionary<Guid, TestCard> cards = [];

  public TestCardRepository() : this(null) { }

  private void Ensure(Guid id) {
    if (cards.ContainsKey(id)) {
      return;
    }

    int? cardApCost = null;
    if (_cardApCosts.TryGetValue(cards.Count, out var specifiedCardApCost)) {
      cardApCost = specifiedCardApCost;
    }
    var cardData = GetNextTestCardData(cards.Count, cardApCost);
    var testCard = new TestCard(GetTestCardDefinition(cardData), cardData.Art);
    cards[id] = testCard;
  }

  public ValueTask<CardDefinition> Get(Guid id, CancellationToken ct = default) {
    Ensure(id);
    return ValueTask.FromResult(cards[id].Definition);
  }

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default) {
    return ValueTask.FromResult(true);
  }

  public static readonly IReadOnlyList<string> TestCardPaths = [
      "res://testdata/samurai_no_bushi.tres",
      "res://testdata/i_flowers.tres",
      "res://testdata/long_name_card.tres",
  ];

  public static readonly IReadOnlyList<CardData> TestCards = [.. TestCardPaths.Select(GD.Load<CardData>)];

  public static Texture2D GetRandomCardArt() => TestCards[Random.Shared.Next(0, TestCards.Count)].Art;

  Texture2D ICardArtTextureRepository.Get(Guid id) {
    Ensure(id);
    return cards[id].Art;
  }

  public static CardData GetNextTestCardData(int cardIndex, int? currentCost = null) {
    if (cardIndex < TestCards.Count) {
      return TestCards[cardIndex];
    }
    else {
      return new CardData {
        Name = $"Card {cardIndex + 1}",
        Art = GetRandomCardArt(),
        CurrentCost = currentCost ?? cardIndex + 1,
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
