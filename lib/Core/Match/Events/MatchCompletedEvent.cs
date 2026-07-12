namespace vmd.ccg.Core.Match.Events;

public sealed record MatchCompletedEvent : IEvent {
  public string Description => "Match completed";
}
