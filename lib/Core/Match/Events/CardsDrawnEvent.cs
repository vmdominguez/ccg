namespace vmd.ccg.Core.Match.Events;

public sealed record CardsDrawnEvent(Player Player, IEnumerable<CardInstance> Cards) : IEvent {
  public string Description => $"{Player.Name} drew {Cards.Count()} cards";
}
