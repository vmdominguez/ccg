using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Triggers;

public sealed record WorkPlacementScoredEvent : TriggerEvent {
  public new WorkPlacementTrigger Trigger { get; }
  public WorkPlacementScoredEvent(WorkPlacementTrigger trigger) : base(trigger) {
    Trigger = trigger;
  }
}

public class WorkPlacementTrigger(int wallSectionIndex, WorkPlacement workPlacement) : ITrigger {
  public int WallSectionIndex => wallSectionIndex;
  public WorkPlacement WorkPlacement => workPlacement;

  TriggerResult ITrigger.OnEvent(IEvent @event, IMatchState match) {
    // add the values of all visible positions of the work to the team's score when their turn starts
    if (@event is TurnStartedEvent turnStartedEvent && turnStartedEvent.Team.Id == WorkPlacement.TeamId) {
      var visibleCells = match.Wall[WallSectionIndex].GetVisiblePositions(WorkPlacement);
      var sum = visibleCells.Sum(position => WorkPlacement.Work[position]);

      if (sum != 0) {
        var team = match.Teams.Single(t => t.Id == WorkPlacement.TeamId);
        return new(
          [new SetScoresAction(new Dictionary<Team, int>() { [team] = team.Score + sum })],
          new WorkPlacementScoredEvent(this)
        );
      }
    }

    return TriggerResult.Noop();
  }
}
