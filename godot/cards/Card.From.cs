using System;
using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Cards;

public partial class Card {
  private const string _workCardScenePath = "res://cards/work_card.tscn";

  public static Card From(CardData cardData) {
    string scenePath = cardData switch {
      WorkCardData => _workCardScenePath,
      _ => throw new ArgumentOutOfRangeException($"Cannot create {nameof(Card)} from unknown {nameof(CardData)} type {cardData.GetType()}"),
    };

    var scene = GD.Load<PackedScene>(scenePath);
    var card = scene.Instantiate<Card>();
    card.CardData = cardData;
    return card;
  }
}
