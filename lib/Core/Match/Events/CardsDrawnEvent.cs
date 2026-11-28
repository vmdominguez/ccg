namespace vmd.ccg.Core.Match.Events;

public sealed record CardsDrawnEvent(Player Player, IEnumerable<CardInstance> Cards) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} drew {Cards.Count()} cards";
}
