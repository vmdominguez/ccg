using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;

namespace vmd.ccg.Cards;


public record TestCardDefinition(Guid Id, string Name, int BaseCost) : ICardDefinition { }

/// <summary>
/// A <see cref="IReadOnlyCardRepository"/> implementation that generates cards.
/// </summary>
[GlobalClass]
public partial class TestCardRepository : Resource, IReadOnlyCardRepository {
  protected internal readonly Dictionary<Guid, ICardDefinition> cards = [];

  public ValueTask<ICardDefinition> Get(Guid id, CancellationToken ct = default) {
    if (cards.TryGetValue(id, out ICardDefinition value)) {
      return ValueTask.FromResult(value);
    }

    var card = new TestCardDefinition(
      id,
      $"Card {cards.Count + 1}",
      Random.Shared.Next(1, 5)
    );
    cards[id] = card;

    return ValueTask.FromResult<ICardDefinition>(card);
  }

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default) {
    return ValueTask.FromResult(true);
  }

  public static readonly IReadOnlyList<CardData> TestCards = [.. new []
    {
      "res://testdata/samurai_no_bushi.tres",
      "res://testdata/i_flowers.tres",
      "res://testdata/long_name_card.tres",
    }
    .Select(GD.Load<CardData>)];

  public static Texture2D GetRandomCardArt() => TestCards[Random.Shared.Next(0, TestCards.Count)].Art;

  public static CardData GetNextTestCard(int cardIndex) {
    if (cardIndex < TestCards.Count) {
      return TestCards[cardIndex];
    }
    else {
      return new CardData {
        Name = $"Card {cardIndex + 1}",
        Art = GetRandomCardArt(),
        CurrentCost = cardIndex + 1,
      };
    }
  }
}
