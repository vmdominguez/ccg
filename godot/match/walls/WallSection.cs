using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match.Walls;

[GlobalClass]
[Tool]
public partial class WallSection : Control {
  [Signal] public delegate void WorkFocusedEventHandler(int sectionIndex, Work work, Rect2 placementRect);
  [Signal] public delegate void WorkUnfocusedEventHandler(int sectionIndex);
  [Signal] public delegate void WorkPlacementCompletedEventHandler(int sectionIndex);

  private const float PositionWorkCardHeightRatio = 0.8f;
  private const float PositionWorkCardDuration = 0.3f;
  private const float PaintWorkDuration = 0.7f;

  public int WallSectionIndex { get; set; } = -1;
  [Export]
  public Vector2I WallSectionSize {
    get;
    set {
      field = value;
      ClearPlacements();
      if (IsNodeReady()) {
        LayoutWorks();
      }
    }
  } = Vector2I.One;

  [Export] public bool EnableMouseInput { get; set; } = true;

  public Vector2 CellSize => Size / WallSectionSize;
  public WallVector WallVectorFromLocalPosition(Vector2 position) => (position / CellSize).ToWallVectorFloor();

  private readonly List<(WorkPlacement, WorkTextureRect)> _placements = [];
  private (WorkPlacement, WorkTextureRect)?[,] _grid;
  private Control Works => this.EnsureControlNode<Control>("Works", node => MoveChild(node, 0));
  private WallSectionTargetRect TargetRect => this.EnsureControlNode(
    name: "TargetRect",
    factory: () => {
      var targetRectScene = GD.Load<PackedScene>("res://match/walls/wall_section_target_rect.tscn");
      var targetRect = targetRectScene.Instantiate<WallSectionTargetRect>();
      targetRect.Visible = false;
      return targetRect;
    },
    initialize: (t) => {
      var lastChildIndex = GetChildren().Count - 1;
      if (t.GetIndex() != lastChildIndex) {
        MoveChild(t, lastChildIndex);
      }
    }
  );

  private bool _isPlacing = false;
  public async Task AddPlacement(Card card, WorkPlacement placement) {
    _isPlacing = true;
    RemoveFocus();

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
    _isPlacing = false;
    if (EnableMouseInput) {
      var mouseLocalPosition = GetLocalMousePosition();
      if (new Rect2(Vector2.Zero, Size).HasPoint(mouseLocalPosition)) {
        OnPositionFocused(mouseLocalPosition);
      }
    }
    EmitSignal(SignalName.WorkPlacementCompleted, WallSectionIndex);

    card.QueueFree();
  }

  private void ClearPlacements() {
    RemoveWorkFocus(emit: false);

    foreach (var child in Works.GetChildren()) {
      child.Free();
    }

    _placements.Clear();
    _grid = new (WorkPlacement, WorkTextureRect)?[WallSectionSize.X, WallSectionSize.Y];
  }

  public void SetPlacements(IEnumerable<WorkPlacement> placements) {
    ClearPlacements();

    foreach (var placement in placements) {
      var work = AddPlacementInternal(placement);
      work.Progress = 1;
    }
  }

  private WorkTextureRect AddPlacementInternal(WorkPlacement placement) {
    var placementRect = GetPlacementRect(placement);
    var workTextureRect = new WorkTextureRect(placement.Work) {
      Owner = null,
      Position = placementRect.Position,
      Size = placementRect.Size,
    };
    if (GetTeamColor(placement) is { } teamColor) {
      workTextureRect.TeamColor = teamColor;
    }
    Works.AddChild(workTextureRect);

    _placements.Add(new(placement, workTextureRect));


    /* Update our grid, which maps WallPosition to the work placed there, if any. */
    var metadata = (placement, workTextureRect);
    var placementFinalPosition = placement.Position + placement.Work.Size;
    // we're placing a work between placement.Position and placementFinalPosition
    for (int x = placement.Position.X; x < placementFinalPosition.X; x++) {
      for (int y = placement.Position.Y; y < placementFinalPosition.Y; y++) {
        _grid[x, y] = metadata;
      }
    }

    return workTextureRect;
  }

  public override void _Ready() {
    SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

    LayoutWorks();
  }

  private void LayoutWorks() {
    foreach (var (placement, workTextureRect) in _placements) {
      var placementRect = GetPlacementRect(placement);

      workTextureRect.Position = placementRect.Position;
      workTextureRect.Size = placementRect.Size;

      if (GetTeamColor(placement) is { } teamColor) {
        workTextureRect.TeamColor = teamColor;
      }
    }
  }

  private Rect2 GetPlacementRect(WorkPlacement placement)
    => new(CellSize * placement.Position.ToGodot(), CellSize * placement.Work.Size.ToGodot());

  private Color? GetTeamColor(WorkPlacement placement) {
    var matchContext = this.GetContext<MatchContext>();
    if (matchContext is not null && matchContext.TeamColors.TryGetValue(placement.Team, out var color)) {
      return color;
    }

    return null;
  }

  public override void _Notification(int what) {
    switch ((long)what) {
      case NotificationMouseExitSelf:
        if (!EnableMouseInput) {
          break;
        }
        TargetRect.Visible = false;
        RemoveFocus();
        break;
    }
  }

  #region focusing
  private WorkTextureRect _focusedWorkTextureRect = null;
  public void FocusPosition(WallVector position) => OnPositionFocused(position);
  private void OnPositionFocused(WallVector position) {
    Overlay.Visible = true;
    foreach (var workTexture in Works.GetChildren().OfType<WorkTextureRect>()) {
      workTexture.ShowValues();
    }

    var positionMetadata = _grid[position.X, position.Y];
    if (positionMetadata.HasValue) {
      var prevFocusedWorkTextureRect = _focusedWorkTextureRect;
      RemoveWorkFocus(emit: false);
      _focusedWorkTextureRect = positionMetadata.Value.Item2;
      if (!_showFocusedWorkValues) {
        _focusedWorkTextureRect.HideValues();
      }

      // determine which of the work's cells are currently visible
      List<WallVector> visibleCells = [];
      var placement = positionMetadata.Value.Item1;
      var placementFinalPosition = placement.Position + placement.Work.Size;
      for (var x = placement.Position.X; x < placementFinalPosition.X; x++) {
        for (var y = placement.Position.Y; y < placementFinalPosition.Y; y++) {
          if (_grid[x, y] == positionMetadata) {
            visibleCells.Add(new WallVector(x, y));
          }
        }
      }
      Overlay.SetHighlightedCells(visibleCells);
      // move the WorkTextureRect to be the last child so it is visible on top of all of the other works
      Works.MoveChild(_focusedWorkTextureRect, _placements.Count - 1);

      if (_focusedWorkTextureRect.Work != default) {
        EmitSignal(SignalName.WorkFocused, WallSectionIndex, _focusedWorkTextureRect.Work, GetPlacementRect(placement));
      }
      else if (prevFocusedWorkTextureRect is not null) {
        EmitSignal(SignalName.WorkUnfocused, WallSectionIndex);
      }
    }
    else {
      Overlay.ClearHighlightedCells();
      RemoveWorkFocus();
    }
  }
  // translate the local position to the corresponding wall vector
  private void OnPositionFocused(Vector2 position) => OnPositionFocused(WallVectorFromLocalPosition(position));

  private bool _showFocusedWorkValues = false;
  public void ShowFocusedWorkValues() {
    _focusedWorkTextureRect?.ShowValues();
    _showFocusedWorkValues = true;
  }
  public void HideFocusedWorkValues() {
    _showFocusedWorkValues = false;
    _focusedWorkTextureRect?.HideValues();
  }

  public void RemoveFocus() {
    Overlay.Visible = false;
    Overlay.ClearHighlightedCells();
    foreach (var workTexture in Works.GetChildren().OfType<WorkTextureRect>()) {
      workTexture.HideValues();
    }

    RemoveWorkFocus();
  }
  private void RemoveWorkFocus(bool emit = true) {
    if (_focusedWorkTextureRect is not null) {
      // move the WorkTextureRect back to its original position
      var originalIndex = _placements.Index().First(pair => pair.Item.Item2 == _focusedWorkTextureRect).Index;
      Works.MoveChild(_focusedWorkTextureRect, originalIndex);

      if (emit) {
        EmitSignal(SignalName.WorkUnfocused, WallSectionIndex);
      }
      _focusedWorkTextureRect = null;
    }
  }
  #endregion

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

  public override void _GuiInput(InputEvent @event) {
    if (EnableMouseInput && @event is InputEventMouseMotion motion && !_isPlacing) {
      OnPositionFocused(motion.Position);
    }
  }
}
