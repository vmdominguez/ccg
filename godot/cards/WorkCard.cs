using Godot;

namespace vmd.ccg.Godot.Cards;

[Tool]
[GlobalClass]
public partial class WorkCard : Card {
  private const string _workCardScenePath = "res://cards/work_card.tscn";

  public Control SizeBadge => GetNode<Control>("SizeBadge");

  [Export]
  public Vector2I WorkSize {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        SizeBadge.Set("value", WorkSize);
      }
    }
  }
  [Export]
  public Color SizeBadgeBackgroundSprayColor {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        SizeBadge.Set("background_spray_color", SizeBadgeBackgroundSprayColor);
      }
    }
  } = Colors.Black;

  public override void _Ready() {
    base._Ready();

    SizeBadge.Set("value", WorkSize);
    SizeBadge.Set("background_spray_color", SizeBadgeBackgroundSprayColor);
  }

  protected override void OnCardDataSet(CardViewModel cardData) {
    if (cardData is WorkCardViewModel workCardData) {
      WorkSize = workCardData.Size;
    }
    else {
      GD.PushWarning($"{nameof(WorkCard)}.{nameof(CardData)} set with {nameof(Cards.CardViewModel)} of type {typeof(CardViewModel)}");
    }
  }

  public static WorkCard From(WorkCardViewModel cardData, Color? sizeBadgeBackgroundSprayColor = null) {
    var scene = GD.Load<PackedScene>(_workCardScenePath);
    var card = scene.Instantiate<WorkCard>();

    card.CardData = cardData;
    if (sizeBadgeBackgroundSprayColor is { } color) {
      card.SizeBadgeBackgroundSprayColor = color;
    }

    return card;
  }
}
