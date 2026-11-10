using Godot;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private Control HUD => GetNode<Control>("UILayer/UI/HUD");
  private Control APBadge => HUD.GetNode<Control>("VBoxContainer/BottomSection/APBadge");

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

  private void UpdateAPBadge() => APBadge.Set("value", new Vector2I(Context.PerspectivePlayer.AP, Context.PerspectivePlayer.StartAP));

  public void EndTurn() => Context.Match.ExecuteCommand(new EndTurnCommand(Context.PerspectivePlayerId));
}
