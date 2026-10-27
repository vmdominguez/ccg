using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Triggers;

public class WorkPlacementTrigger(int wallSectionIndex, WorkPlacement workPlacement) : Trigger {
  public int WallSectionIndex => wallSectionIndex;
  public WorkPlacement WorkPlacement => workPlacement;

  internal override IEnumerable<IAction> Resolve(IAction lastAction, IReadOnlyMatch match) {
    // add the values of all visible positions of the work to the team's score when their turn starts
    if (lastAction is StartTurnAction startTurnAction && match.CurrentTeam == WorkPlacement.Team) {
      var visibleCells = match.Wall[WallSectionIndex].GetVisiblePositions(WorkPlacement);
      var sum = visibleCells.Sum(position => WorkPlacement.Work[position]);

      return [new SetScoresAction(new Dictionary<Team, int>() { [WorkPlacement.Team] = WorkPlacement.Team.Score + sum })];
    }

    return [];
  }
}
