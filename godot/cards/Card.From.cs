using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Cards;

public partial class Card {
  private const string _scenePath = "res://cards/card.tscn";

  public static Card From(CardData cardData, Color? teamColor = null) {
    if (cardData is WorkCardData workCardData) {
      return WorkCard.From(workCardData, teamColor);
    }

    var scene = GD.Load<PackedScene>(_scenePath);
    var card = scene.Instantiate<Card>();
    card.CardData = cardData;
    return card;
  }
}
