using System.Linq;
using Godot;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;
using vmd.ccg.Godot.Match.Walls;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private void HideAllTargetRects() {
    foreach (var section in Wall.Sections) {
      section.HideTargetRect();
    }
  }

  private WallSection.Placement ToGodotPlacement(Core.Match.WorkPlacement corePlacement)
    => new(
          Context!.EntityMap.Works[corePlacement.Work.Id].Art,
          corePlacement.Work,
          corePlacement.Position,
          Context?.EntityMap.Teams[corePlacement.TeamId].Color
        );

  private async void OnWorkPlaced(EventContext<WorkPlacedEvent> context) {
    if (_pendingPlayedCard is { } pendingPlayedCard && context.Event.Placement.Work.Equals(pendingPlayedCard.CardInstance.Definition)) {
      context.Barrier.Add();
      _pendingPlayedCard = null;
      await Wall[context.Event.WallSectionIndex].AddPlacement(pendingPlayedCard.Card, ToGodotPlacement(context.Event.Placement));
      context.Barrier.Done();
    }
    else {
      GD.PushWarning($"Pending played card not found for placement of work {context.Event.Placement.Work.Id}");
    }
  }

  private void OnWorkPlacementCompleted(int wallSectionIndex) {
    EmitSignal(SignalName.WorkPlacementCompleted, wallSectionIndex);
  }

  private void OnWorkPlacementTriggerActivated(EventContext<WorkPlacementScoredEvent> context) {
    var visiblePositions = context.MatchState.Wall[context.Event.Trigger.WallSectionIndex].GetVisiblePositions(context.Event.Trigger.WorkPlacement);
    if (visiblePositions.Count == 0) {
      GD.PushWarning($"Unable to determine visible positions for work placement");
      return;
    }

    var firstWallPosition = context.Event.Trigger.WorkPlacement.Position + visiblePositions.First();
    Wall[context.Event.Trigger.WallSectionIndex][firstWallPosition]?.PlayValuesRedeemedAnimation(visiblePositions);
  }
}
