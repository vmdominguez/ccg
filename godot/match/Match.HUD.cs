using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private Control HUD => GetNode<Control>("UILayer/UI/HUD");
  private HBoxContainer TeamScores => HUD.GetNode<HBoxContainer>("VBoxContainer/TopSection/MarginContainer/TeamScores");
  public TeamScore? GetTeamScore(Team team) => _lastObservedMatchState is null ?
    null
    :
    TeamScores.GetChild<TeamScore>(_lastObservedMatchState.Teams.Index().First(t => t.Item == team).Index);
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

    if (Context is null || _lastObservedMatchState is null) {
      return;
    }

    foreach (var team in _lastObservedMatchState.Teams) {
      var teamScore = TeamScore.From(team.Name, GetTeamColor(team) ?? Colors.Black, team.Score, _lastObservedMatchState.CurrentTeam == team);
      TeamScores.AddChild(teamScore);
    }
  }

  private void UpdateTeamScores(ScoresChangedEvent @event) {
    foreach (var (team, (score, _)) in @event.ScoreChanges) {
      GetTeamScore(team)?.Score = score;
    }
  }

  private void UpdateAPBadge() {
    if (PerspectivePlayer is null) {
      return;
    }

    APBadge.Set("value", new Vector2I(PerspectivePlayer.AP, PerspectivePlayer.StartAP));
  }

  public void EndTurn() {
    if (Context is null) {
      return;
    }

    CommandSubmitted?.Invoke(new EndTurnCommand(Context.PerspectivePlayerId));
  }

  private void OnTeamTurnStarted(TurnStartedEvent @event) {
    if (@event.Team.Players.Values.Contains(PerspectivePlayer)) {
      Hand.EnablePlay = true;
      ToggleHUD(true);
    }
    GetTeamScore(@event.Team)?.Active = true;
  }

  private void OnTeamTurnEnded(TeamTurnEndedEvent @event) => GetTeamScore(@event.Team)?.Active = false;

  private void OnPlayerTurnEnded(PlayerTurnEndedEvent @event) {
    if (@event.Player == PerspectivePlayer) {
      Hand.EnablePlay = false;
      ToggleHUD(false);
    }
  }
}
