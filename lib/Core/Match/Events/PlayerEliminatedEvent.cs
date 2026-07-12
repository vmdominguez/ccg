namespace vmd.ccg.Core.Match.Events;

public sealed record PlayerEliminated(PlayerId PlayerId) : IEvent {
  public string Description => $"Player {PlayerId} was eliminated";
}
