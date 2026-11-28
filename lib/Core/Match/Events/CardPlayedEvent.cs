using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match.Events;

public record CardPlayedEvent(Player Player, CardInstance Card, int CardIndex, int Cost) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} played {nameof(CardDefinition)} {Card.Definition.Id} ({Cost} AP)";
}
