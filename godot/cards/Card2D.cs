using Godot;

namespace vmd.ccg.Cards;

[Tool]
[GlobalClass]
public partial class Card2D : Control {
  private Node CardRenderer => GetNode("CardRenderer");

  [Signal] public delegate void HoveredEventHandler(Card2D card);
  [Signal] public delegate void UnhoveredEventHandler(Card2D card);

  private CardData _cardData;
  [Export]
  public CardData CardData {
    get => _cardData;
    set {
      _cardData = value;
      if (IsInstanceValid(CardRenderer)) {
        CardRenderer.Set("card_data", value);
      }
    }
  }

  public override void _Ready() {
    if (IsInstanceValid(CardRenderer)) {
      CardRenderer.Set("card_data", CardData);
    }
  }

  private void OnHitboxMouseEntered() {
    EmitSignal(SignalName.Hovered, this);
  }

  private void OnHitboxMouseExited() {
    EmitSignal(SignalName.Unhovered, this);
  }
}
