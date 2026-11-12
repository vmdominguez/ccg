using System.Linq;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Test.Match;

[Tool]
public partial class TestHandScene : Node2D {
  private Hand Hand => GetNode<Hand>("HandLayer/MarginContainer/Hand");

  private int cardCount = 0;

  private static Card.CardState From(CardData cardData) => new(cardData, cardData.BaseCost, false);

  public async void AddCard() {
    var cardIndex = cardCount;
    cardCount += 1;
    await Hand.AddCards([From(TestCardCollection.Shared[cardIndex].CardData)]);
  }

  public override void _Ready() {
    if (Engine.IsEditorHint()) {
      Hand.SetCards(TestCardCollection.Shared.Take(4).Select(c => From(c.CardData)));
    }
  }

  private void OnCardPlaced(Card _) => Hand.ReturnPlacedCard();
  private void OnCardTargetSelected(Card _, Vector2 __) => Hand.ReturnPlacedCard();
}
