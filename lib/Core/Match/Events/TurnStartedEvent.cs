namespace vmd.ccg.Core.Match.Events;

public sealed record TurnStartedEvent(PlayerId PlayerId) : IEvent {
  public string Description => $"Player {PlayerId} started their turn.";
}
