namespace vmd.ccg.Core.Match.Events;

public sealed record MatchStartedEvent : IEvent {
  public string Description => "Match started";
}
