using Godot;
using vmd.ccg.Core.Match.Events;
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
          Context.TeamColors.TryGetValue(corePlacement.Team, out var teamColor) ? teamColor : null
        );

  private async void OnWorkPlaced(WorkPlacedEvent @event, TaskBarrier barrier) {
    if (@event.Player.Id != Context!.PerspectivePlayerId) {
      return;
    }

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
}
