using Godot;

namespace vmd.ccg.Godot.Match;

[Tool]
[GlobalClass]
public partial class TeamScore : HBoxContainer {
  public const string ScenePath = "res://match/team_score.tscn";

  public const float ScoreDiffDisplayDuration = 1f;
  public const float ScoreDiffFontSizeRatio = .8f;
  public static readonly Vector2 ScoreDiffPositionOffset = new(0, 7);

  public Control ScoreBadge => GetNode<Control>("ScoreBadge");
  public Label TeamNameLabel => GetNode<Label>("TeamNameLabel");

  [Export]
  public string? TeamName {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        UpdateTeamName();
      }
    }
  }
  [Export]
  public Color TeamColor {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        UpdateTeamColor();
      }
    }
  }
  [Export]
  public int Score {
    get;
    set {
      var diff = value - field;
      field = value;
      if (IsNodeReady()) {
        if (ScoreDiffDebounceTimer.IsInsideTree() && diff != 0) {
          ChangeScore(diff);
        }
        else {
          UpdateScore();
        }
      }
    }
  }
  [Export]
  public bool Active {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        UpdateTeamColor();
        UpdateGlow();
      }
    }
  }

  public static TeamScore From(string name, Color teamColor, int score, bool active) {
    var scene = GD.Load<PackedScene>(ScenePath);
    var teamScore = scene.Instantiate<TeamScore>();
    teamScore.TeamName = name;
    teamScore.TeamColor = teamColor;
    teamScore.Score = score;
    teamScore.Active = active;
    return teamScore;
  }

  public override void _Ready() {
    UpdateTeamName();
    UpdateTeamColor();
    UpdateScore();
    UpdateGlow();

    if (Engine.IsEditorHint()) {
      SetScoreDiff(1);
    }
    else {
      ScoreDiffLabel.Visible = false;
    }
  }

  private void UpdateTeamName() => TeamNameLabel.Text = TeamName;
  private void UpdateTeamColor() => ScoreBadge.Set("background_spray_color", Active ? TeamColor : new Color(TeamColor, 0.6f));
  private void UpdateScore() => ScoreBadge.Set("value", Score);
  private void UpdateGlow() {
    if (Active) {
      TeamNameLabel.AddThemeColorOverride("font_shadow_color", new Color(Colors.White, .6f));
    }
    else {
      TeamNameLabel.RemoveThemeColorOverride("font_shadow_color");
    }
  }

  int? _pendingScoreDiff;
  private Timer ScoreDiffDebounceTimer => ScoreBadge.GetNode<Timer>("ScoreDiffDebounceTimer");
  private Label ScoreDiffLabel => ScoreBadge.GetNode<Label>("ScoreDiffLabel");
  private void ChangeScore(int diff) {
    var newDiff = _pendingScoreDiff is null ? diff : _pendingScoreDiff.Value + diff;
    _pendingScoreDiff = newDiff;
    SetScoreDiff(newDiff);

    ScoreDiffDebounceTimer.Start();
  }
  private async void OnScoreDiffDebounceTimeout() {
    var diff = _pendingScoreDiff ?? 0;
    if (diff == 0) {
      return;
    }

    ScoreDiffLabel.Visible = true;

    await ToSignal(GetTree().CreateTimer(ScoreDiffDisplayDuration), Timer.SignalName.Timeout);

    UpdateScore();
    ScoreDiffLabel.Visible = false;
    _pendingScoreDiff = null;
  }
  private void SetScoreDiff(int diff) {
    ScoreDiffLabel.Text = $"{(diff > 0 ? "+" : "")}{diff}";
    if (diff == 0) {
      ScoreDiffLabel.RemoveThemeColorOverride("font_color");
    }
    else {
      ScoreDiffLabel.AddThemeColorOverride("font_color", diff > 0 ? Palette.Positive : Palette.Negative);
    }
  }
  private void RepositionScoreDiffLabel() => ScoreDiffLabel.Position = new Vector2((ScoreBadge.Size.X - ScoreDiffLabel.Size.X) / 2, ScoreBadge.Size.Y) + ScoreDiffPositionOffset;
}
