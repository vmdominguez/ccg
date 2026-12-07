using Godot;

namespace vmd.ccg.Godot.Cards;

public partial class Card {
  private const string _scenePath = "res://cards/card.tscn";

  public record CardState(CardViewModel CardData, int CurrentCost, bool Glow);

  public CardViewModel CardData {
    set {
      CardName = value.Name;
      BaseCost = value.BaseCost;
      Art = value.Art;
      Description = value.Description;
      Keywords = value.Keywords is null ? [] : [.. value.Keywords];

      OnCardDataSet(value);
    }
  }

  protected virtual void OnCardDataSet(CardViewModel _) { }

  public static Card From(CardState state, Color? teamColor = null) {
    Card card;
    if (state.CardData is WorkCardViewModel workCardData) {
      card = WorkCard.From(workCardData, teamColor);
    }
    else {
      var scene = GD.Load<PackedScene>(_scenePath);
      card = scene.Instantiate<Card>();
      card.CardData = state.CardData;
    }

    card.CurrentCost = state.CurrentCost;
    card.Glow = state.Glow;
    return card;
  }
}
