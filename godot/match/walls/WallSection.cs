using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Godot.Match.Walls;

[GlobalClass]
[Tool]
public partial class WallSection : Control {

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

  private readonly Dictionary<WallVector, Work> _placements = [];
  private Control Works => this.EnsureNode<Control>("Works", node => MoveChild(node, 0));
  // TODO make this look better
  private WallSectionTargetRect TargetRect => this.EnsureNode(
    name: "TargetRect",
    factory: () => {
      var targetRectScene = GD.Load<PackedScene>("res://match/walls/wall_section_target_rect.tscn");
      var targetRect = targetRectScene.Instantiate<WallSectionTargetRect>();
      // targetRect.Color = new Color(Colors.Aquamarine, 0.3f);
      targetRect.Visible = false;
      return targetRect;
    }
  );

  public Task AddPlacement(WorkPlacement placement) {
    // TODO: animate this
    AddPlacementInternal(placement);
    return Task.CompletedTask;
  }

  public void SetPlacements(IEnumerable<Core.Match.WorkPlacement> placements) {
    foreach (var placement in placements) {
      AddPlacementInternal(placement);
    }
  }

  private void AddPlacementInternal(Core.Match.WorkPlacement placement) {
    var work = new Work(placement.Work) {
      Owner = null,
      Position = CellSize * placement.Position.ToGodot(),
      Size = CellSize * placement.Work.Size.ToGodot(),
    };
    Works.AddChild(work);
    _placements.Add(placement.Position, work);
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
    Match.MatchContext,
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

    var matchContext = this.GetMatchContext();
    if (matchContext is null) {
      GD.PushWarning($"{nameof(Match.MatchContext)} not found");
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
