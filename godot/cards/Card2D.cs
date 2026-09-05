using Godot;

namespace vmd.ccg.Cards;

[Tool]
[GlobalClass]
public partial class Card2D : Control {
  private static readonly PackedScene _scene = GD.Load<PackedScene>("res://cards/card_2d.tscn");

  public static Card2D From(CardData cardData) {
    var card = _scene.Instantiate<Card2D>();
    card.CardData = cardData;
    return card;
  }

  [Signal] public delegate void HoveredEventHandler(Card2D card);
  [Signal] public delegate void UnhoveredEventHandler(Card2D card);

  private CardData _cardData;
  [Export]
  public CardData CardData {
    get => _cardData;
    set {
      _cardData = value;
      CardRenderer?.UpdateCardControls(this, value);
    }
  }
  private CardRenderer _cardRenderer;
  [Export]
  public CardRenderer CardRenderer {
    get => _cardRenderer;
    set {
      _cardRenderer = value;
      value?.UpdateCardControls(this, CardData);
    }
  }

  public override void _Ready() {
    CardRenderer?.UpdateCardControls(this, CardData);
  }

  private void OnHitboxMouseEntered() {
    EmitSignal(SignalName.Hovered, this);
  }

  private void OnHitboxMouseExited() {
    EmitSignal(SignalName.Unhovered, this);
  }
}
