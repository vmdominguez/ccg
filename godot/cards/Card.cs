using Godot;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Cards;

[Tool]
[GlobalClass]
public partial class Card : Control {
  [Signal] public delegate void HoveredEventHandler(Card card);
  [Signal] public delegate void UnhoveredEventHandler(Card card);
  [Signal] public delegate void DragStartedEventHandler(Card card);

  private CardHitbox Hitbox => GetNode<CardHitbox>("Hitbox");
  public Control CostBadge => GetNode<Control>("CostBadge");

  [Export]
  public CardData? CardData {
    get;
    set {
      field = value;
      UpdateCardControls();
    }
  }
  [Export]
  public int CurrentCost {
    get;
    set {
      field = value;
      UpdateCostBadge();
    }
  }

  [Export] public BadgeBinding[]? BadgeBindings { get; set; }
  public bool RequiresTarget => CardData is WorkCardData;

  private void UpdateCostBadge() {
    CostBadge.Set("value", CurrentCost);

    int diff;
    if (CardData is null) {
      diff = 0;
    }
    else {
      diff = CurrentCost - CardData.BaseCost;
    }
    Color valueColor;
    if (diff == 0) {
      valueColor = Colors.White;
    }
    else {
      valueColor = diff > 0 ? Palette.Negative : Palette.Positive;
    }
    CostBadge.Set("value_color", valueColor);
  }
  private void UpdateCardControls() {
    UpdateCostBadge();

    if (CardData is null) {
      return;
    }

    var face = GetNode<Control>("CardFacePanel/CardFace");
    face.Set("card_data", CardData);

    if (BadgeBindings is not null) {
      foreach (var binding in BadgeBindings) {
        if (binding.CardDataProperty is not null) {
          var badge = GetNode(binding.Badge);
          var @value = CardData.Get(binding.CardDataProperty);
          badge.Set("value", @value);
        }
      }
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
    UpdateCardControls();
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
    stylebox?.ShadowColor = GlowColor;
    if (Glow) {
      stylebox?.ShadowSize = GlowShadowSize;
    }
    else {
      stylebox?.ShadowSize = 0;
    }
  }
}
