namespace vmd.ccg.Core.Match.Events;

public sealed record CardsDrawnEvent(PlayerId PlayerId, IEnumerable<Guid> CardInstanceIds) : IEvent {
  public string Description => $"Player {PlayerId} drew {CardInstanceIds.Count()} cards";
}
