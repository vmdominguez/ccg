namespace vmd.ccg.Core.Match.Events;

public sealed record CardsDrawnEvent(Player Player, IEnumerable<Guid> CardInstanceIds) : IEvent {
  public string Description => $"{Player.Name} drew {CardInstanceIds.Count()} cards";
}
