using Godot;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private Control HUD => GetNode<Control>("UILayer/UI/HUD");
  private void ToggleHUD(bool enabled, Node root = null) {
    root ??= HUD;
    foreach (var child in root.GetChildren()) {
      if (child is BaseButton baseButton) {
        if (baseButton is DropShadowButton dropShadowButton) {
          if (enabled) {
            dropShadowButton.Enable();
          }
          else {
            dropShadowButton.Disable();
          }
        }
        else {
          baseButton.Disabled = !enabled;
        }
      }
      ToggleHUD(enabled, child);
    }
  }

  public void EndTurn() => Context.Match.ExecuteCommand(new EndTurnCommand(Context.PerspectivePlayerId));
}
