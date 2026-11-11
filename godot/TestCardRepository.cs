using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Test;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot;


/// <summary>
/// A <see cref="IReadOnlyCardRepository"/> implementation that generates cards.
/// </summary>
[GlobalClass]
public partial class TestCardRepository(
  IDictionary<int, int>? cardBaseCosts = null
) :
  Resource,
  IReadOnlyCardRepository,
  IResourceRepository {
  private readonly Dictionary<int, int> _cardBaseCosts = cardBaseCosts?.ToDictionary() ?? [];

  protected internal record RepoCard(int Index, TestCard TestCard);
  protected internal readonly Dictionary<Guid, RepoCard> cards = [];

  public TestCardRepository() : this(null) { }

  private RepoCard Ensure(Guid id) {
    if (cards.TryGetValue(id, out var existing)) {
      return existing;
    }

    var index = cards.Count;
    var testCard = GetNextTestCard(index);
    var repoCard = new RepoCard(index, testCard);
    cards[id] = repoCard;
    return repoCard;
  }

  public ValueTask<CardDefinition> Get(Guid id, CancellationToken ct = default) {
    var repoCard = Ensure(id);
    return ValueTask.FromResult(GetCardDefinition(repoCard));
  }

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default)
    => ValueTask.FromResult(true);

  public static TestCardArray TestCardDataArray => GD.Load<TestCardArray>("res://testdata/test_cards.tres");
  public static IReadOnlyList<TestCard> TestCards => TestCardDataArray.Items!;
  public static IEnumerable<TestWorkCard> TestWorkCards => TestCards.OfType<TestWorkCard>();

  public static Texture2D? GetRandomCardArt() => TestCards[Random.Shared.Next(0, TestCards.Count)].CardData?.Art;
  public static Texture2D? GetNextCardArt(int index) => TestCards[index % TestCards.Count].CardData?.Art;

  public CardData CreateCardData(CardInstance instance)
    => (CardData)Ensure(instance.Definition.Id).TestCard.CardData!.Duplicate();

  public WorkData GetWorkData(WorkCardDefinition definition) {
    if (Ensure(definition.Id).TestCard is TestWorkCard testWorkCard) {
      return testWorkCard.WorkData!;
    }
    throw new ArgumentException($"Card with id {definition.Id} does not have a {nameof(WorkData)} associated with it");
  }

  public Texture2D GetWorkArt(WorkCardDefinition definition) {
    if (Ensure(definition.Id).TestCard is TestWorkCard testWorkCard) {
      return testWorkCard.CardData!.Art!;
    }
    throw new ArgumentException($"Card with id {definition.Id} does not have work art associated with it");
  }

  private CardDefinition GetCardDefinition(RepoCard repoCard) {
    CardData cardData = repoCard.TestCard.CardData!;
    if (_cardBaseCosts.TryGetValue(repoCard.Index, out var baseCost)) {
      cardData = (CardData)cardData.Duplicate();
      cardData.BaseCost = baseCost;
    }
    return GetTestCardDefinition(cardData);
  }

  public CardDefinition SeedNextTestCardDefinition(int cardIndex) {
    var testCard = GetNextTestCard(cardIndex);
    var repoCard = new RepoCard(cardIndex, testCard);
    var def = GetCardDefinition(repoCard);
    cards[def.Id] = repoCard;
    return def;
  }

  private static TestCard GetNextTestCard(int index) {
    if (index < TestCards.Count) {
      return TestCards[index];
    }
    else {
      return new TestCard {
        CardData = new CardData {
          Name = $"Card {index + 1}",
          Art = GetNextCardArt(index),
          BaseCost = index + 1,
        },
      };
    }
  }

  public static CardData GetNextTestCardData(int cardIndex) => GetNextTestCard(cardIndex).CardData!;

  public static CardDefinition GetTestCardDefinition(CardData cardData)
    => cardData switch {
      WorkCardData workCardData => new WorkCardDefinition(Guid.NewGuid(), cardData.Name!, cardData.BaseCost, workCardData.Size.ToWallVector()),
      _ => new PropsCardDefinition(Guid.NewGuid(), cardData.BaseCost, 1),
    };

  public static CardDefinition GetNextTestCardDefinition(int cardIndex) {
    var cardData = GetNextTestCardData(cardIndex);
    return GetTestCardDefinition(cardData);
  }
}
