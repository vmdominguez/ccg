using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Cards;

[Tool]
[GlobalClass]
public partial class WorkCard : Card {
  private const string _workCardScenePath = "res://cards/work_card.tscn";

  public Control SizeBadge => GetNode<Control>("SizeBadge");

  public static WorkCard From(WorkCardData cardData, Color? sizeBadgeBackgroundSprayColor = null) {
    var scene = GD.Load<PackedScene>(_workCardScenePath);
    var card = scene.Instantiate<WorkCard>();

    if (sizeBadgeBackgroundSprayColor.HasValue && sizeBadgeBackgroundSprayColor.Value != default) {
      card.SizeBadge.Set("background_spray_color", sizeBadgeBackgroundSprayColor.Value);
    }
    card.CardData = cardData;

    return card;
  }
}
