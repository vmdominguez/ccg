using Godot;

namespace vmd.ccg.Godot.Match;

[Tool]
[GlobalClass]
public partial class TeamScore : HBoxContainer {
  public const string ScenePath = "res://match/team_score.tscn";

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
      field = value;
      if (IsNodeReady()) {
        UpdateScore();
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
  }

  private void UpdateTeamName() => TeamNameLabel.Text = TeamName;
  private void UpdateTeamColor() => GetNode("ScoreBadge").Set("background_spray_color", Active ? TeamColor : new Color(TeamColor, 0.6f));
  private void UpdateScore() => GetNode("ScoreBadge").Set("value", Score);
  private void UpdateGlow() {
    if (Active) {
      TeamNameLabel.AddThemeColorOverride("font_shadow_color", new Color(Colors.White, .6f));
    }
    else {
      TeamNameLabel.RemoveThemeColorOverride("font_shadow_color");
    }
  }
}
