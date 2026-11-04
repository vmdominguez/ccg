using Godot;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  public override void _Input(InputEvent @event) {
    if (@event.IsActionPressed("ui_activate") && !@event.IsEcho()) {
      Wall.ShowFocusedWorkValues();
    }
    else if (@event.IsActionReleased("ui_activate")) {
      Wall.HideFocusedWorkValues();
    }
  }
}
