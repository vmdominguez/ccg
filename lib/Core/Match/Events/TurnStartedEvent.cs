namespace vmd.ccg.Core.Match.Events;

public sealed record TurnStartedEvent(Team Team) : IEvent {
  public string Description => $"{Team.Name} started their turn.";
}
