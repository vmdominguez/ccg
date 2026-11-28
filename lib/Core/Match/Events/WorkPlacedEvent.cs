namespace vmd.ccg.Core.Match.Events;

public record WorkPlacedEvent(Player Player, int WallSectionIndex, WorkPlacement Placement) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} placed work {Placement.Work.Id} at {Placement.Position} in wall section {WallSectionIndex}";
}
