using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Triggers;

public class WorkPlacementTrigger(int wallSectionIndex, WorkPlacement workPlacement) : Trigger {
  public int WallSectionIndex => wallSectionIndex;
  public WorkPlacement WorkPlacement => workPlacement;

  internal override IEnumerable<IAction> OnEvent(IEvent @event, IMatchState match) {
    // add the values of all visible positions of the work to the team's score when their turn starts
    if (@event is TurnStartedEvent turnStartedEvent && turnStartedEvent.Team == WorkPlacement.Team) {
      var visibleCells = match.Wall[WallSectionIndex].GetVisiblePositions(WorkPlacement);
      var sum = visibleCells.Sum(position => WorkPlacement.Work[position]);

      if (sum != 0) {
        return [new SetScoresAction(new Dictionary<Team, int>() { [WorkPlacement.Team] = WorkPlacement.Team.Score + sum })];
      }
    }

    return [];
  }

  internal override TriggerActivatedEvent GetActivatedEvent() => new TriggerActivatedEvent<WorkPlacementTrigger>(this);
  internal override TriggerResolvedEvent GetResolvedEvent() => new TriggerResolvedEvent<WorkPlacementTrigger>(this);
}
