using System.Linq;
using Godot;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Cards;

[Tool]
[GlobalClass]
public partial class Card : Control {
  [Signal] public delegate void HoveredEventHandler(Card card);
  [Signal] public delegate void UnhoveredEventHandler(Card card);
  [Signal] public delegate void DragStartedEventHandler(Card card);

  private Control CardFace => GetNode<Control>("CardFacePanel/CardFace");
  private CardHitbox Hitbox => GetNode<CardHitbox>("Hitbox");
  public Control CostBadge => GetNode<Control>("CostBadge");

  [Export]
  public string? CardName {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        CardFace.Set("card_name", CardName ?? "");
      }
    }
  }
  [Export]
  int BaseCost {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        UpdateCostBadge();
      }
    }
  }
  [Export]
  public Texture2D? Art {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        CardFace.Set("art", Art ?? default(Variant));
      }
    }
  }
  [Export]
  public string[] Keywords {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        CardFace.Set("keywords", new global::Godot.Collections.Array<string>(Keywords.Distinct()));
      }
    }
  } = [];
  [Export]
  public string? Description {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        CardFace.Set("description", Description ?? "");
      }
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

  public bool RequiresTarget => this is WorkCard;

  private void UpdateCostBadge() {
    CostBadge.Set("value", CurrentCost);

    var diff = CurrentCost - BaseCost;
    Color valueColor;
    if (diff == 0) {
      valueColor = Colors.White;
    }
    else {
      valueColor = diff > 0 ? Palette.Negative : Palette.Positive;
    }
    CostBadge.Set("value_color", valueColor);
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
    CardFace.Set("card_name", CardName ?? "");
    CardFace.Set("art", Art ?? default(Variant));
    CardFace.Set("description", Description ?? "");
    CardFace.Set("keywords", new global::Godot.Collections.Array<string>(Keywords.Distinct()));
    UpdateCostBadge();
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
