namespace vmd.ccg.Godot.Match;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using global::Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Test.Match;

public record MatchContext(
  Core.Match.Match Match,
  int PerspectivePlayerId,
  IReadOnlyDictionary<Team, Color> TeamColors,
  PackedScene WallScene,
  IResourceRepository ResourceRepository
) {
  public Player PerspectivePlayer => Match.Players[PerspectivePlayerId];
}

[Tool]
public partial class Match : Node2D {
  private readonly CancellationTokenSource _cts = new();

  public MatchContext? Context {
    get;
    set {
      if (value is not null && !value.Match.Teams.Any(t => t.Players.ContainsKey(value.PerspectivePlayerId))) {
        throw new ArgumentOutOfRangeException(nameof(Context), $"{nameof(Context)}.{nameof(Context.PerspectivePlayerId)} must be an id of a player within {nameof(Context)}.{nameof(MatchContext.Match)}");
      }

      if (field is not null) {
        field.Match.CommandExecuted -= OnCommandExecuted;
        foreach (var controller in _controllers) {
          DetachController(controller, field.Match);
        }
      }

      field = value;

      if (value is not null) {
        value.Match.CommandExecuted += OnCommandExecuted;
        foreach (var controller in _controllers) {
          AttachController(controller, value.Match);
        }
      }

      if (IsNodeReady()) {
        UpdateMatchContext();
      }
    }
  }
  public Color? GetTeamColor(Team team) => Context is not null && Context.TeamColors.TryGetValue(team, out var color) ? color : null;
  public Node2D WallContainer => GetNode<Node2D>("WallContainer");
  public Hand Hand => GetNode<Hand>("UILayer/UI/MarginContainer/Hand");
  public Wall Wall => GetNode("WallContainer").GetChild<Wall>(0);

  [ExportCategory("Debug")]
  [Export]
  public bool Debug { get; set; } = false;

  public override async void _Ready() {
    if (Context == null) {
      if (Debug) {
        var match = TestMatch.CreateMatch([new WallVector(6, 2)]);
        Context = new(
          match,
          match.Teams[0].Players.First().Key,
          match.Teams.ToDictionary(
            team => team,
            team => new Color(Test.TestColors.Next(match.Teams.Index().First(t => t.Item == team).Index), 1f)
          ),
          GD.Load<PackedScene>("res://match/walls/braga/braga.tscn"),
          TestMatch.TestResourceRepository.Shared
        );

        // create AI player controllers for non-perspective players
        foreach (var (playerId, _) in match.Players) {
          if (playerId == Context.PerspectivePlayerId) {
            continue;
          }

          AddController(new AIPlayerController(playerId, this));
        }
      }
      else {
        throw new InvalidOperationException($"{nameof(Match)} requires {nameof(Match)} to be assigned.");
      }
    }

    UpdateMatchContext();

    if (!Context.Match.Started) {
      await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
      Context.Match.ExecuteCommand(new StartMatchCommand());
    }
  }

  public override void _ExitTree() {
    Context?.Match.CommandExecuted -= OnCommandExecuted;
    _cts.Cancel();
  }

  private void UpdateMatchContext() {
    if (Context is null) {
      Hand.SetCards([]);
      return;
    }

    foreach (var child in WallContainer.GetChildren()) {
      if (child is Wall wallChild) {
        wallChild.WorkPlacementCompleted -= OnWorkPlacementCompleted;
      }

      child.Free();
    }
    var wall = Context.WallScene.Instantiate<Wall>();
    wall.Owner = null;
    wall.WorkFocused += OnWorkFocused;
    wall.WorkUnfocused += OnWorkUnfocused;
    wall.WorkPlacementCompleted += OnWorkPlacementCompleted;
    wall.SetSections(
      Context.Match.Wall.Select(s
        => new Wall.SectionState(s.Size, s.Works.Select(ToGodotPlacement))
      )
    );
    WallContainer.AddChild(wall);

    ResetTeamScores();
    UpdateAPBadge();

    var team = Context.Match.Teams.First(t => t.Players.Keys.Contains(Context.PerspectivePlayerId));
    if (GetTeamColor(team) is { } teamColor) {
      Hand.TeamColor = teamColor;
    }
    Hand.SetCards(Context.PerspectivePlayer.Hand.Select(ToCardState));
    Hand.EnablePlay = Context.PerspectivePlayer.Active;
  }

  private void OnTeamTurnStarted(TurnStartedEvent @event) {
    if (@event.Team.Players.Values.Contains(Context?.PerspectivePlayer)) {
      Hand.EnablePlay = true;
      ToggleHUD(true);
    }
    GetTeamScore(@event.Team).Active = true;
  }

  private void OnTeamTurnEnded(TeamTurnEndedEvent @event) {
    GetTeamScore(@event.Team).Active = false;
  }

  private void OnPlayerTurnEnded(PlayerTurnEndedEvent @event) {
    if (@event.Player == Context!.PerspectivePlayer) {
      Hand.EnablePlay = false;
      ToggleHUD(false);
    }
  }
}
