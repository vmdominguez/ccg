using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Godot.Cards;


/// <summary>
/// A <see cref="IReadOnlyCardRepository"/> implementation that generates cards.
/// </summary>
[GlobalClass]
public partial class TestCardRepository : Resource, IReadOnlyCardRepository {
  protected internal readonly Dictionary<Guid, CardDefinition> cards = [];

  public ValueTask<CardDefinition> Get(Guid id, CancellationToken ct = default) {
    if (cards.TryGetValue(id, out CardDefinition value)) {
      return ValueTask.FromResult(value);
    }

    var card = new WorkCardDefinition(
      id,
      $"Card {cards.Count + 1}",
      cards.Count + 1,
      new WallVector(2, 2)
    );
    cards[id] = card;

    return ValueTask.FromResult<CardDefinition>(card);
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
