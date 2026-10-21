namespace vmd.ccg.Core.Match.Events;

public sealed record MatchCompletedEvent(Team? WinningTeam = null) : IEvent {
  public string Description => "Match completed " + (WinningTeam is null ? "in a draw" : $" with {WinningTeam.Name} as the winner");
}
