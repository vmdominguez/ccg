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
  private MarginContainer TopSection => HUD.GetNode<MarginContainer>("VBoxContainer/TopSection");
  private HBoxContainer TeamScores => TopSection.GetNode<HBoxContainer>("TopRightSection/TeamScores");
  public TeamScore GetTeamScore(IMatchState matchState, int teamId)
    => TeamScores.GetChild<TeamScore>(matchState.Teams.Index().First(t => t.Item.Id == teamId).Index);
  private Control APBadge => HUD.GetNode<Control>("VBoxContainer/BottomSection/APBadge");

  public void EndTurn() {
    if (Context is null) {
      return;
    }

    SubmitCommand(new EndTurnCommand(Context.PerspectivePlayerId));
  }

  public void ShowExitConfirmationDialog() => GetNode<ConfirmationDialog>("ExitConfirmationDialog").PopupCenteredClamped();

  public void ExitToMainMenu() => GetTree().ChangeSceneToFile("res://main_menu.tscn");

  private void OnMatchStarted(EventContext<MatchStartedEvent> context) {
    CenterMessage.Call("enqueue_message", "Match Start", context.Barrier);

    var winConditions = _lastObservedMatchState?.WinConditions ?? [];
    if (winConditions.Any()) {
      CenterMessage.Call("enqueue_message", string.Join("\nor\n", winConditions.Select(t => t.Description)), context.Barrier);
    }
  }

  private void OnMatchCompleted(EventContext<MatchCompletedEvent> context) {
    string message;
    if (context.Event.WinningTeam is { } winningTeam) {
      CenterMessage.Call("enqueue_message", "Match Complete", context.Barrier);
      var teamDisplayName = winningTeam.GetDisplayName(Context?.EntityMap);
      message = $"{teamDisplayName} Win{(teamDisplayName.ToLower().EndsWith('s') ? "" : "s")}";
    }
    else {
      message = "Match Complete";
    }
    CenterMessage.Call("enqueue_message", message, context.Barrier, false);

    Hand.EnablePlay = false;
    ToggleHUD(false);

    EmitSignal(SignalName.MatchCompleted);
  }

  private void ToggleHUD(bool enabled, Node? root = null) {
    root ??= HUD;
    foreach (var child in root.GetChildren().Where(c => c.Name != "TopLeftSection")) {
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

  private void UpdateTeamScores(EventContext<ScoresChangedEvent> context) {
    foreach (var (team, (score, _)) in context.Event.ScoreChanges) {
      GetTeamScore(context.MatchState, team.Id).Score = score;
    }
  }

  private void UpdateAPBadge() {
    if (PerspectivePlayer is null) {
      return;
    }

    APBadge.Set("value", new Vector2I(PerspectivePlayer.AP, PerspectivePlayer.StartAP));
  }

  private void OnTeamTurnStarted(EventContext<TurnStartedEvent> context) {
    var perspectivePlayerTeamTurnStarted = context.Event.Team.Players.Values.Contains(PerspectivePlayer);

    if (perspectivePlayerTeamTurnStarted) {
      Hand.EnablePlay = true;
      ToggleHUD(true);
    }
    GetTeamScore(context.MatchState, context.Event.Team.Id).Active = true;

    var teamDisplayName = context.Event.Team.GetDisplayName(Context?.EntityMap);
    var possessive = $"{teamDisplayName}'{(teamDisplayName.ToLowerInvariant().EndsWith('s') ? "" : "s")}";
    CenterMessage.Call("enqueue_message", $"{possessive} Turn", context.Barrier);
  }

  private void OnTeamTurnEnded(EventContext<TeamTurnEndedEvent> context) => GetTeamScore(context.MatchState, context.Event.Team.Id).Active = false;

  private void OnPlayerTurnEnded(EventContext<PlayerTurnEndedEvent> context) {
    if (context.Event.Player.Id == PerspectivePlayer?.Id) {
      Hand.EnablePlay = false;
      ToggleHUD(false);
    }
  }
}
