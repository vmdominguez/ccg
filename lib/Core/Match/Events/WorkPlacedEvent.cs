namespace vmd.ccg.Core.Match.Events;

public record WorkPlacedEvent(Player Player, int WallSectionIndex, WorkPlacement Placement) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} placed {Placement.Work.Name} at {Placement.Position} in wall section {WallSectionIndex}";
}
