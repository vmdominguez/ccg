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
          Context!.ResourceRepository.GetWorkArt(corePlacement.Work),
          corePlacement.Work,
          corePlacement.Position,
          Context?.EntityMap.Teams[corePlacement.TeamId].Color
        );

  private async void OnWorkPlaced(WorkPlacedEvent @event, TaskBarrier barrier) {
    if (_pendingPlayedCards.TryGetValue(@event.Placement.Work, out var card)) {
      barrier.Add();
      _pendingPlayedCards.Remove(@event.Placement.Work);
      await Wall[@event.WallSectionIndex].AddPlacement(card, ToGodotPlacement(@event.Placement));
      barrier.Done();
    }
    else {
      GD.PushWarning($"Pending played card not found for work placement of {@event.Placement.Work.Name}");
    }
  }

  private void OnWorkPlacementCompleted(int wallSectionIndex) {
    EmitSignal(SignalName.WorkPlacementCompleted, wallSectionIndex);
  }

  private void OnWorkPlacementTriggerActivated(WorkPlacementScoredEvent @event) {
    if (_lastObservedMatchState is null) {
      return;
    }

    var visiblePositions = _lastObservedMatchState.Wall[@event.Trigger.WallSectionIndex].GetVisiblePositions(@event.Trigger.WorkPlacement);
    if (visiblePositions.Count == 0) {
      GD.PushWarning($"Unable to determine visible positions for work placement");
      return;
    }

    var firstWallPosition = @event.Trigger.WorkPlacement.Position + visiblePositions.First();
    Wall[@event.Trigger.WallSectionIndex][firstWallPosition]?.PlayValuesRedeemedAnimation(visiblePositions);
  }
}
