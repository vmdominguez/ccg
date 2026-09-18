using Godot;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Cards;

[Tool]
[GlobalClass]
public partial class Card : Control {
  private static readonly PackedScene _scene = GD.Load<PackedScene>("res://cards/card.tscn");

  public static Card From(CardData cardData) {
    var card = _scene.Instantiate<Card>();
    card.CardData = cardData;
    return card;
  }

  [Signal] public delegate void HoveredEventHandler(Card card);
  [Signal] public delegate void UnhoveredEventHandler(Card card);
  [Signal] public delegate void DragStartedEventHandler(Card card);

  private CardHitbox Hitbox => GetNode<CardHitbox>("Hitbox");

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
  public int HandIndex {
    get {
      var current = GetParent();
      while (current is not null) {
        if (current is Hand hand) {
          return hand.GetIndex(this);
        }
        current = current.GetParent();
      }

      return -1;
    }
  }

  private bool _glow = false;
  [ExportCategory("Visuals")]
  [Export]
  public bool Glow {
    get => _glow;
    set {
      _glow = value;
      if (IsNodeReady()) {
        UpdateGlowEffect();
      }
    }
  }
  private Color _glowColor = Colors.White;
  [Export]
  public Color GlowColor {
    get => _glowColor;
    set {
      _glowColor = value;
      if (IsNodeReady()) {
        UpdateGlowEffect();
      }
    }
  }

  public override void _Ready() {
    CardRenderer?.UpdateCardControls(this, CardData);
    UpdateGlowEffect();
  }

  private void OnHitboxMouseEntered() {
    EmitSignal(SignalName.Hovered, this);
  }

  private void OnHitboxMouseExited() {
    EmitSignal(SignalName.Unhovered, this);
  }

  private const int GlowShadowSize = 12;

  private void UpdateGlowEffect() {
    var panel = GetNode<Panel>("GlowPanel");
    var stylebox = panel.GetThemeStylebox("panel") as StyleBoxFlat;
    stylebox.ShadowColor = GlowColor;
    if (Glow) {
      stylebox.ShadowSize = GlowShadowSize;
    }
    else {
      stylebox.ShadowSize = 0;
    }
  }
}
