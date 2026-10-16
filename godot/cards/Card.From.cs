using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Cards;

public partial class Card {
  private const string _cardScenePath = "res://cards/card.tscn";
  private const string _workCardScenePath = "res://cards/work_card.tscn";

  public static Card From(CardData cardData) {
    string scenePath = cardData switch {
      WorkCardData => _workCardScenePath,
      _ => _cardScenePath,
    };

    var scene = GD.Load<PackedScene>(scenePath);
    var card = scene.Instantiate<Card>();
    card.CardData = cardData;
    return card;
  }
}
