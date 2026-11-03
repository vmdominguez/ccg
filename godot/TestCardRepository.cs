using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Test;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot;


/// <summary>
/// A <see cref="IReadOnlyCardRepository"/> implementation that generates cards.
/// </summary>
[GlobalClass]
public partial class TestCardRepository(
  IDictionary<int, int> cardApCosts = null,
  IEnumerable<CardData> testCardData = null
) :
  Resource,
  IReadOnlyCardRepository,
  ICardDataRepository,
  IWorkDataRepository {
  private readonly Dictionary<int, int> _cardApCosts = cardApCosts?.ToDictionary() ?? [];
  private readonly IReadOnlyList<CardData> _cardData = testCardData is null ? TestCards : [.. testCardData];

  protected internal record TestCard(int Index, CardDefinition Definition, CardData Data);
  protected internal readonly Dictionary<Guid, TestCard> cards = [];

  public TestCardRepository() : this(null) { }

  private TestCard Ensure(Guid id) {
    if (cards.TryGetValue(id, out var existing)) {
      return existing;
    }

    var index = cards.Count;
    var cardData = GetNextTestCardData(index);
    var testCard = new TestCard(index, GetTestCardDefinition(cardData), cardData);
    cards[id] = testCard;
    return testCard;
  }

  public ValueTask<CardDefinition> Get(Guid id, CancellationToken ct = default)
    => ValueTask.FromResult(Ensure(id).Definition);

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default)
    => ValueTask.FromResult(true);

  public static CardDataArray TestCardDataArray => GD.Load<CardDataArray>("res://testdata/test_cards.tres");
  public static IReadOnlyList<CardData> TestCards => TestCardDataArray.Items;
  public static IEnumerable<WorkCardData> TestWorkCards => TestCards.OfType<WorkCardData>();

  public static Texture2D GetRandomCardArt() => TestCards[Random.Shared.Next(0, TestCards.Count)].Art;

  CardData ICardDataRepository.Get(CardInstance instance) {
    var cardData = Ensure(instance.Definition.Id).Data.Duplicate() as CardData;
    cardData.CurrentCost = instance.CurrentCost;
    return cardData;
  }

  IWorkDataRepository.WorkData IWorkDataRepository.Get(Guid id) {
    if (Ensure(id).Data is WorkCardData workCardData) {
      return new(workCardData.Work, workCardData.Art);
    }
    throw new ArgumentException($"Card with id {id} does not have a {nameof(Work)} associated with it");
  }

  public CardData GetNextTestCardData(int cardIndex) {
    int? cardApCost = null;
    if (_cardApCosts.TryGetValue(cardIndex, out var specifiedCardApCost)) {
      cardApCost = specifiedCardApCost;
    }
    return GetNextTestCardDataInternal(_cardData, cardIndex, cardApCost);
  }

  public CardDefinition SeedNextTestCardDefinition(int cardIndex) {
    var cardData = GetNextTestCardData(cardIndex);
    var def = GetTestCardDefinition(cardData);
    cards[def.Id] = new TestCard(cardIndex, def, cardData);
    return def;
  }

  private static CardData GetNextTestCardDataInternal(IReadOnlyList<CardData> testCards, int cardIndex, int? currentCost = null) {
    if (cardIndex < testCards.Count) {
      var testCard = testCards[cardIndex];
      if (currentCost is not null) {
        testCard = testCard.Duplicate() as CardData;
        testCard.CurrentCost = currentCost.Value;
      }
      return testCard;
    }
    else {
      return new CardData {
        Name = $"Card {cardIndex + 1}",
        Art = GetRandomCardArt(),
        CurrentCost = currentCost ?? cardIndex + 1,
      };
    }
  }

  public static CardData GetNextTestCardData(int cardIndex, int? currentCost = null)
    => GetNextTestCardDataInternal(TestCards, cardIndex, currentCost);

  public static CardDefinition GetTestCardDefinition(CardData cardData)
    => cardData switch {
      WorkCardData workCardData => new WorkCardDefinition(Guid.NewGuid(), cardData.Name, cardData.CurrentCost, workCardData.Size.ToWallVector()),
      _ => new PropsCardDefinition(Guid.NewGuid(), cardData.CurrentCost, 1),
    };

  public static CardDefinition GetNextTestCardDefinition(int cardIndex) {
    var cardData = GetNextTestCardData(cardIndex);
    return GetTestCardDefinition(cardData);
  }

  public static CardInstance GetNextTestCardInstance(int cardIndex)
    => new(GetNextTestCardDefinition(cardIndex));

  public static List<CardDefinition> GenerateTestCardDefinitions(
    int count,
    bool reverse = false,
    IEnumerable<CardData> testCardData = null
  ) {
    List<CardDefinition> cards = [];
    for (int i = 0; i < count; i++) {
      if (testCardData is not null && i < testCardData.Count()) {
        var cardData = testCardData.ElementAt(i);
        cards.Add(GetTestCardDefinition(cardData));
      }
      else {
        var cardDefinition = GetNextTestCardDefinition(i);
        cards.Add(cardDefinition);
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
