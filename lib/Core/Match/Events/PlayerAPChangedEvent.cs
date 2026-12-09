namespace vmd.ccg.Core.Match.Events;

public sealed record PlayerAPChangedEvent(Player Player, ValueChange AP, ValueChange? StartAP = null) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} AP set to {AP}{(StartAP is null ? "" : $", StartAP set to {StartAP}")}";
}
