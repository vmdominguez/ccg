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
  [Signal] public delegate void CurrentCostChangedEventHandler();

  private CardHitbox Hitbox => GetNode<CardHitbox>("Hitbox");
  public Control CostBadge => GetNode<Control>("CostBadge");

  [Export]
  public CardData CardData {
    get;
    set {
      field?.Changed -= UpdateCardControls;
      field?.CurrentCostChanged -= OnCardDataCurrentCostChanged;

      field = value;
      UpdateCardControls();

      value?.Changed += UpdateCardControls;
      value?.CurrentCostChanged += OnCardDataCurrentCostChanged;
    }
  }
  public bool RequiresTarget => CardData is WorkCardData;

  [Export] public BadgeBinding[] BadgeBindings { get; set; }
  private void UpdateCardControls() {
    if (CardData is null) {
      return;
    }

    var face = GetNode<Control>("CardFacePanel/CardFace");
    face.Set("card_data", CardData);

    if (BadgeBindings is not null) {
      foreach (var binding in BadgeBindings) {
        var badge = GetNode(binding.Badge);
        var @value = CardData.Get(binding.CardDataProperty);
        badge.Set("value", @value);

        if (!string.IsNullOrEmpty(binding.CardDataBaseProperty)) {
          var baseValue = CardData.Get(binding.CardDataBaseProperty);
          if ((@value.VariantType == Variant.Type.Int || @value.VariantType == Variant.Type.Float)
            && (baseValue.VariantType == Variant.Type.Int || baseValue.VariantType == Variant.Type.Float)) {
            var diff = @value.AsDouble() - baseValue.AsDouble();
            if (diff < 0) {
              badge.Set("value_color", binding.PreferNegativeDifference ? Palette.Positive : Palette.Negative);
            }
            else if (diff > 0) {
              badge.Set("value_color", binding.PreferNegativeDifference ? Palette.Negative : Palette.Positive);
            }
          }
          else {
            GD.PushWarning($"Cannot compare non-numeric variant types");
          }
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

  private void OnCardDataCurrentCostChanged() => EmitSignal(SignalName.CurrentCostChanged);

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
