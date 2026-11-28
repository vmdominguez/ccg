namespace vmd.ccg.Core.Match.Events;

public sealed record PlayerTurnEndedEvent(Player Player) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} ended their turn.";
}

public sealed record TeamTurnEndedEvent(Team Team) : IEvent {
  public string Description => $"{nameof(Team)} {Team.Id} ended their turn.";
}
