namespace vmd.ccg.Core.Match.Events;

public sealed record CardInstancesChangedEvent(Player Player, IEnumerable<(int CardIndex, CardInstance Card)> Cards) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} card changes: (${Cards.Count()} cards changed)";
}
