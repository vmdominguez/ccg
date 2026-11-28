namespace vmd.ccg.Godot.Match;

using System;
using System.Collections.Generic;
using System.Linq;
using global::Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.AI;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Triggers;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Test.Match;

public record MatchContext(
  int PerspectivePlayerId,
  IReadOnlyDictionary<Team, Color> TeamColors,
  PackedScene WallScene,
  IResourceRepository ResourceRepository,
  EntityMap EntityMap
);

[Tool]
public partial class Match : Node2D {
  private IMatchState? _lastObservedMatchState;
  public MatchContext? Context {
    get;
    set {
      field = value;

      if (IsNodeReady()) {
        ResetMatchVisuals();
      }
    }
  }
  public Player? PerspectivePlayer => Context is null || _lastObservedMatchState is null ?
    null
    :
    _lastObservedMatchState.Players.Values.SingleOrDefault(p => p.Id == Context.PerspectivePlayerId);
  public Color? GetTeamColor(Team? team) => Context is not null && team is not null && Context.TeamColors.TryGetValue(team, out var color) ? color : null;
  public Node2D WallContainer => GetNode<Node2D>("WallContainer");
  public Hand Hand => GetNode<Hand>("UILayer/UI/MarginContainer/Hand");
  public Wall Wall => GetNode("WallContainer").GetChild<Wall>(0);

  [ExportCategory("Debug")]
  [Export]
  public bool Debug { get; set; } = false;

  public void SetMatchState(IMatchState matchState) {
    _lastObservedMatchState = matchState;
    if (IsNodeReady()) {
      ResetMatchVisuals();
    }
  }

  public override void _Ready() {
    if (Context == null) {
      if (Debug) {
        var testMatch = TestMatch.CreateMatch([new WallVector(6, 2)], triggers: [new MatchPointWinCondition(50)]);
        var matchEngine = testMatch.MatchEngine;
        Context = new(
          matchEngine.Teams[0].Players.First().Key,
          matchEngine.Teams.ToDictionary(
            team => team,
            team => new Color(Test.TestColors.Next(matchEngine.Teams.Index().First(t => t.Item == team).Index), 1f)
          ),
          GD.Load<PackedScene>("res://match/walls/braga/braga.tscn"),
          TestMatch.TestResourceRepository.Shared,
          testMatch.EntityMap
        );
        matchEngine.CommandExecuted += OnCommandExecuted;
        // wire up AI commands when the perspective player is not active
        MatchLogEntryProcessed += async (_) => {
          if (PerspectivePlayer is not null && !PerspectivePlayer.Active && _lastObservedMatchState is not null) {
            // add a random delay for the AI to appear to "think"
            await ToSignal(GetTree().CreateTimer(Random.Shared.NextDouble() * 2), Timer.SignalName.Timeout);
            SubmitCommand(AIMatchController.GetCommand(_lastObservedMatchState));
          }
        };
        CommandSubmitted += (sender, submission) => {
          try {
            matchEngine.ExecuteCommand(submission.Command);
          }
          catch (Exception e) {
            sender.OnCommandResponse(new CommandSubmissionResponse(submission.Id, CommandResult.Rejected, e.Message));
            return;
          }
          sender.OnCommandResponse(new CommandSubmissionResponse(submission.Id, CommandResult.Accepted));
        };
        SetMatchState(matchEngine);

        Connect(Node.SignalName.Ready, Callable.From(async void () => {
          await ToSignal(GetTree().CreateTimer(1), Timer.SignalName.Timeout);
          if (matchEngine.Started) {
            if (PerspectivePlayer is not null && !PerspectivePlayer.Active && _lastObservedMatchState is not null) {
              SubmitCommand(AIMatchController.GetCommand(_lastObservedMatchState));
            }
          }
          else {
            SubmitCommand(new StartMatchCommand());
          }
        }), (uint)ConnectFlags.OneShot);
      }
      else {
        throw new InvalidOperationException($"{nameof(Match)} requires {nameof(Match)} to be assigned.");
      }
    }

    ResetMatchVisuals();
  }

  private void ResetMatchVisuals() {
    if (Context is null || _lastObservedMatchState is null) {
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
      _lastObservedMatchState.Wall.Select(s
        => new Wall.SectionState(s.Size, s.Works.Select(ToGodotPlacement))
      )
    );
    WallContainer.AddChild(wall);

    ResetTeamScores();
    UpdateAPBadge();

    var team = _lastObservedMatchState.Teams.First(t => t.Players.Keys.Contains(Context.PerspectivePlayerId));
    if (GetTeamColor(team) is { } teamColor) {
      Hand.TeamColor = teamColor;
    }
    if (PerspectivePlayer is null) {
      GD.PushError($"No player with id {Context.PerspectivePlayerId} found in last observed match state");
    }
    else {
      Hand.SetCards(PerspectivePlayer.Hand.Select(ToCardState));
      Hand.EnablePlay = PerspectivePlayer.Active;
    }
  }
}
