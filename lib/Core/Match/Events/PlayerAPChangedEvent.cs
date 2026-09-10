namespace vmd.ccg.Core.Match.Events;

public sealed record PlayerAPChangedEvent(Player Player, int AP, int Delta) : IEvent {
  public string Description => $"{Player.Name} AP set to {AP} ({(Delta < 0 ? "-" : "+")}{Delta})";
}
