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
    await Hand.AddCards([From(TestCardRepository.GetNextTestCardData(cardIndex))]);
  }

  public override void _Ready() {
    if (Engine.IsEditorHint()) {
      Hand.SetCards(Enumerable.Range(0, 4).Select(i => From(TestCardRepository.GetNextTestCardData(i))));
    }
  }

  private void OnCardPlaced(Card _) => Hand.ReturnPlacedCard();
  private void OnCardTargetSelected(Card _, Vector2 __) => Hand.ReturnPlacedCard();
}
