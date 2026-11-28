namespace vmd.ccg.Core.Match.Events;

public record CardPlayedEvent(Player Player, CardInstance Card, int CardIndex, int Cost) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} played {Card.Definition.Name} ({Cost} AP)";
}
