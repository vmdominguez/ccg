using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record CompleteMatchAction(Team? WinningTeam = null) : IAction {
  public void Resolve(IResolutionContext context) {
    context.MatchEngine.Completed = true;
    context.PublishEvent(new MatchCompletedEvent(WinningTeam));
  }
}
