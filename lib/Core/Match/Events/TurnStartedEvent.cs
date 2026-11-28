namespace vmd.ccg.Core.Match.Events;

public sealed record TurnStartedEvent(Team Team) : IEvent {
  public string Description => $"{nameof(Team)} {Team.Id} started their turn.";
}
