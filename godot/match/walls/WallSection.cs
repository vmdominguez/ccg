using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Godot.Cards;

namespace vmd.ccg.Godot.Match.Walls;

[GlobalClass]
[Tool]
public partial class WallSection : Control {
  [Signal] public delegate void WorkPlacementCompletedEventHandler(int sectionIndex);

  private const float PositionWorkCardHeightRatio = 0.8f;
  private const float PositionWorkCardDuration = 0.3f;
  private const float PaintWorkDuration = 0.7f;

  public int WallSectionIndex { get; set; } = -1;
  private Vector2 _wallSectionSize = Vector2.One;
  [Export]
  public Vector2 WallSectionSize {
    get => _wallSectionSize;
    set {
      _wallSectionSize = value;
      if (IsNodeReady()) {
        LayoutWorks();
      }
    }
  }

  public Vector2 CellSize => Size / WallSectionSize;

  private readonly Dictionary<WallVector, WorkTextureRect> _placements = [];
  private Control Works => this.EnsureControlNode<Control>("Works", node => MoveChild(node, 0));
  private WallSectionTargetRect TargetRect => this.EnsureControlNode(
    name: "TargetRect",
    factory: () => {
      var targetRectScene = GD.Load<PackedScene>("res://match/walls/wall_section_target_rect.tscn");
      var targetRect = targetRectScene.Instantiate<WallSectionTargetRect>();
      targetRect.Visible = false;
      return targetRect;
    }
  );

  public async Task AddPlacement(Card card, WorkPlacement placement) {
    /* Move the card to the placement position */

    card.Reparent(Works, keepGlobalTransform: true);
    var placementRect = GetPlacementRect(placement);
    var targetCardHeight = placementRect.Size.Y * PositionWorkCardHeightRatio;
    var targetCardScale = targetCardHeight / card.Size.Y;
    var targetCardPosition = placementRect.Position
      + new Vector2(placementRect.Size.X - card.Size.X * targetCardScale, placementRect.Size.Y - targetCardHeight) / 2;

    var positionWorkCardTween = CreateTween();
    positionWorkCardTween.Parallel().TweenProperty(card, "position", targetCardPosition, PositionWorkCardDuration)
      .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
    positionWorkCardTween.Parallel().TweenProperty(card, "scale", Vector2.One * targetCardScale, PositionWorkCardDuration)
      .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
    positionWorkCardTween.Parallel().TweenProperty(card, "rotation", 0.0f, PositionWorkCardDuration)
      .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);

    await ToSignal(positionWorkCardTween, Tween.SignalName.Finished);


    var work = AddPlacementInternal(placement);


    /* "Paint" the work over the card */

    var paintWorkTween = CreateTween();
    paintWorkTween.Parallel().TweenProperty(work, "Progress", 1f, PaintWorkDuration)
      .SetTrans(Tween.TransitionType.Linear);
    paintWorkTween.Parallel().TweenProperty(card, "modulate:a", 0, PaintWorkDuration)
      .SetTrans(Tween.TransitionType.Linear);

    await ToSignal(paintWorkTween, Tween.SignalName.Finished);
    EmitSignal(SignalName.WorkPlacementCompleted, WallSectionIndex);

    card.QueueFree();
  }

  public void SetPlacements(IEnumerable<Core.Match.WorkPlacement> placements) {
    foreach (var placement in placements) {
      var work = AddPlacementInternal(placement);
      work.Progress = 1;
    }
  }

  private WorkTextureRect AddPlacementInternal(WorkPlacement placement) {
    var placementRect = GetPlacementRect(placement);
    var work = new WorkTextureRect(placement.Work) {
      Owner = null,
      Position = placementRect.Position,
      Size = placementRect.Size,
    };
    Works.AddChild(work);
    _placements.Add(placement.Position, work);
    return work;
  }

  public override void _Ready() {
    SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

    LayoutWorks();
  }

  private void LayoutWorks() {
    foreach (var (placementPosition, work) in _placements) {
      work.Position = CellSize * placementPosition.ToGodot();
      work.Size = CellSize * work.Definition.Size.ToGodot();
    }
  }

  private Rect2 GetPlacementRect(WorkPlacement placement)
    => new(CellSize * placement.Position.ToGodot(), CellSize * placement.Work.Size.ToGodot());

  public override void _Notification(int what) {
    switch ((long)what) {
      case NotificationMouseExitSelf:
        TargetRect.Visible = false;
        break;
    }
  }

  #region drag and drop
  public override bool _CanDropData(Vector2 atPosition, Variant data) {
    var parsed = ParseDropData(atPosition, data);
    if (parsed is null) {
      return false;
    }
    var (dict, matchContext, _, cardInstance, workCardDefinition, placementPosition) = parsed.Value;

    if (WallSectionIndex < 0 || WallSectionIndex >= matchContext.Match.Wall.Count) {
      GD.PushWarning($"Match wall does not have a section at index ${WallSectionIndex}");
      return false;
    }

    // - player has enough AP
    // - the work fits in on the wall section at the placement position
    var canDrop = matchContext.Match.Players[matchContext.PerspectivePlayerId].AP >= cardInstance.CurrentCost
      && matchContext.Match.Wall[WallSectionIndex].CanPlace(workCardDefinition, placementPosition);

    if (canDrop) {
      TargetRect.Position = placementPosition.ToGodot() * CellSize;
      TargetRect.Size = workCardDefinition.Size.ToGodot() * CellSize;
    }
    TargetRect.Visible = canDrop;

    // update drop data so it can be used for other UI elements
    dict["can_drop"] = new global::Godot.Collections.Dictionary() {
      {"position", GlobalPosition + atPosition},
      {"can_drop", canDrop},
    };

    return canDrop;
  }

  public override void _DropData(Vector2 atPosition, Variant data) {
    TargetRect.Visible = false;

    var parsed = ParseDropData(atPosition, data);
    if (parsed is null) {
      return;
    }
    var (_, matchContext, cardIndex, _, _, placementPosition) = parsed.Value;

    matchContext.Match.ExecuteCommand(new PlayCardCommand(
      matchContext.PerspectivePlayerId,
      cardIndex,
      new PlayWorkCardArgs(WallSectionIndex, placementPosition)
    ));
  }

  private (
    global::Godot.Collections.Dictionary,
    MatchContext,
    int, CardInstance,
    WorkCardDefinition,
    WallVector
  )? ParseDropData(Vector2 atPosition, Variant data) {
    if (data.VariantType != Variant.Type.Dictionary) {
      return null;
    }
    var dict = data.AsGodotDictionary();
    if (!dict.TryGetValue("card_index", out var indexVariant)
      || indexVariant.VariantType != Variant.Type.Int) {
      return null;
    }
    var cardIndex = indexVariant.As<int>();
    if (cardIndex < 0) {
      GD.PushWarning("Could not determine hand index of card");
      return null;
    }

    var matchContext = this.GetContext<MatchContext>();
    if (matchContext is null) {
      GD.PushWarning($"{nameof(MatchContext)} not found");
      return null;
    }

    if (cardIndex >= matchContext.Match.Players[matchContext.PerspectivePlayerId].Hand.Count) {
      GD.PushWarning($"{matchContext.Match.Players[matchContext.PerspectivePlayerId].Name} does not have a work card in their hand at index {cardIndex}");
      return null;
    }
    var card = matchContext.Match.Players[matchContext.PerspectivePlayerId].Hand[cardIndex];
    if (card.Definition is not WorkCardDefinition workCardDefinition) {
      return null;
    }

    return (dict, matchContext, cardIndex, card, workCardDefinition, (atPosition / CellSize).ToWallVectorFloor());
  }
  #endregion
}
