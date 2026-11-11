using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private Control HUD => GetNode<Control>("UILayer/UI/HUD");
  private HBoxContainer TeamScores => HUD.GetNode<HBoxContainer>("VBoxContainer/TopSection/MarginContainer/TeamScores");
  private TeamScore GetTeamScore(Team team) => TeamScores.GetChild<TeamScore>(Context!.Match.Teams.Index().First(t => t.Item == team).Index);
  private Control APBadge => HUD.GetNode<Control>("VBoxContainer/BottomSection/APBadge");

  private void ToggleHUD(bool enabled, Node? root = null) {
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

  private void ResetTeamScores() {
    foreach (var child in TeamScores.GetChildren()) {
      child.Free();
    }

    if (Context is null) {
      return;
    }

    foreach (var team in Context.Match.Teams) {
      var teamScore = TeamScore.From(team.Name, Context.TeamColors.TryGetValue(team, out var teamColor) ? teamColor : Colors.Black, team.Score, Context.Match.CurrentTeam == team);
      TeamScores.AddChild(teamScore);
    }
  }

  private void UpdateTeamScores(ScoresChangedEvent @event) {
    foreach (var (team, (score, _)) in @event.ScoreChanges) {
      GetTeamScore(team).Score = score;
    }
  }

  private void UpdateAPBadge() => APBadge.Set("value", new Vector2I(Context!.PerspectivePlayer.AP, Context.PerspectivePlayer.StartAP));

  public void EndTurn() => Context?.Match.ExecuteCommand(new EndTurnCommand(Context.PerspectivePlayerId));
}
