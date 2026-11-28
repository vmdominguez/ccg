namespace vmd.ccg.Core.Match.Events;

public sealed record MatchCompletedEvent(Team? WinningTeam = null) : IEvent {
  public string Description => "Match completed " + (WinningTeam is null ? "in a draw" : $"with {nameof(Team)} {WinningTeam.Id} as the winner");
}
