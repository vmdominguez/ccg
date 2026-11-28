using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private Control UI => GetNode<Control>("UILayer/UI");
  private Label CenterMessage => UI.GetNode<Label>("CenterContainer/CenterMessage");
  private Control HUD => UI.GetNode<Control>("HUD");
  private HBoxContainer TeamScores => HUD.GetNode<HBoxContainer>("VBoxContainer/TopSection/MarginContainer/TeamScores");
  public TeamScore? GetTeamScore(Team team) => _lastObservedMatchState is null ?
    null
    :
    TeamScores.GetChild<TeamScore>(_lastObservedMatchState.Teams.Index().First(t => t.Item == team).Index);
  private Control APBadge => HUD.GetNode<Control>("VBoxContainer/BottomSection/APBadge");

  public void EndTurn() {
    if (Context is null) {
      return;
    }

    SubmitCommand(new EndTurnCommand(Context.PerspectivePlayerId));
  }

  private void OnMatchStarted(TaskBarrier barrier) {
    CenterMessage.Call("enqueue_message", "Match Start", barrier);

    var winConditions = _lastObservedMatchState?.WinConditions ?? [];
    if (winConditions.Any()) {
      CenterMessage.Call("enqueue_message", string.Join("\nor\n", winConditions.Select(t => t.Description)), barrier);
    }
  }

  private void OnMatchCompleted(MatchCompletedEvent @event, TaskBarrier barrier) {
    string message;
    if (@event.WinningTeam is { } winningTeam) {
      CenterMessage.Call("enqueue_message", "Match Complete", barrier);
      var teamDisplayName = winningTeam.GetDisplayName(Context?.EntityMap);
      message = $"{teamDisplayName} Win{(teamDisplayName.ToLower().EndsWith('s') ? "" : "s")}";
    }
    else {
      message = "Match Complete";
    }
    CenterMessage.Call("enqueue_message", message, barrier, false);

    Hand.EnablePlay = false;
    ToggleHUD(false);

    EmitSignal(SignalName.MatchCompleted);
  }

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
    var context = Context;

    foreach (var team in _lastObservedMatchState.Teams) {
      var teamScore = TeamScore.From(team.GetDisplayName(Context?.EntityMap), context.EntityMap.Teams[team.Id].Color, team.Score, _lastObservedMatchState.CurrentTeam == team);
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

  private void OnTeamTurnStarted(TurnStartedEvent @event, TaskBarrier barrier) {
    var perspectivePlayerTeamTurnStarted = @event.Team.Players.Values.Contains(PerspectivePlayer);

    if (perspectivePlayerTeamTurnStarted) {
      Hand.EnablePlay = true;
      ToggleHUD(true);
    }
    GetTeamScore(@event.Team)?.Active = true;

    var teamDisplayName = @event.Team.GetDisplayName(Context?.EntityMap);
    var possessive = $"{teamDisplayName}'{(teamDisplayName.ToLowerInvariant().EndsWith('s') ? "" : "s")}";
    CenterMessage.Call("enqueue_message", $"{possessive} Turn", barrier);
  }

  private void OnTeamTurnEnded(TeamTurnEndedEvent @event) => GetTeamScore(@event.Team)?.Active = false;

  private void OnPlayerTurnEnded(PlayerTurnEndedEvent @event) {
    if (@event.Player == PerspectivePlayer) {
      Hand.EnablePlay = false;
      ToggleHUD(false);
    }
  }
}
