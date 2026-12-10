namespace vmd.ccg.Godot.Match;

using System;
using System.Linq;
using global::Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.AI;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Triggers;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Test.Match;

public record MatchContext(int PerspectivePlayerId, PackedScene WallScene, EntityMap EntityMap);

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

  public Node2D WallContainer => GetNode<Node2D>("WallContainer");
  public Hand Hand => GetNode<Hand>("UILayer/UI/MarginContainer/Hand");
  public Wall Wall => GetNode("WallContainer").GetChild<Wall>(0);

  [ExportCategory("Debug")]
  [Export]
  public bool Debug { get; set; } = false;

  public bool EnableAI { get; set; } = true;

  public void SetMatchState(IMatchState matchState) {
    _lastObservedMatchState = matchState;
    if (IsNodeReady()) {
      ResetMatchVisuals();
    }
  }

  public override void _Ready() {
    if (Context == null) {
      if (Debug) {
        var testMatch = TestMatch.CreateMatch(
          [new WallVector(6, 2)],
          player1BaseAP: 1, player2BaseAP: 1,
          triggers: [new MatchPointWinCondition(20)]
        );
        var matchEngine = testMatch.MatchEngine;
        Context = new(
          matchEngine.Teams[0].Players.First().Key,
          GD.Load<PackedScene>("res://match/walls/braga/braga.tscn"),
          testMatch.EntityMap
        );
        ConnectMatchEngine(matchEngine);
      }
      else {
        throw new InvalidOperationException($"{nameof(Match)} requires {nameof(Match)} to be assigned.");
      }
    }

    ResetMatchVisuals();

    // wire up AI commands when the perspective player is not active
    if (EnableAI) {
      MatchLogEntryProcessed += async (_) => {
        if (PerspectivePlayer is not null && !PerspectivePlayer.Active && _lastObservedMatchState is not null) {
          // add a random delay for the AI to appear to "think"
          await ToSignal(GetTree().CreateTimer(Random.Shared.NextDouble() * 2), Timer.SignalName.Timeout);
          SubmitCommand(AIMatchController.GetCommand(_lastObservedMatchState));
        }
      };
    }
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
    Hand.TeamColor = Context.EntityMap.Teams[team.Id].Color;
    if (PerspectivePlayer is null) {
      GD.PushError($"No player with id {Context.PerspectivePlayerId} found in last observed match state");
    }
    else {
      Hand.SetCards(PerspectivePlayer.Hand.Select(ToCardState));
      Hand.EnablePlay = PerspectivePlayer.Active;
    }

    // start/resume the match after a short delay
    var timer = GetTree().CreateTimer(1);
    timer.Connect(Timer.SignalName.Timeout, Callable.From(() => {
      if (_lastObservedMatchState.Started) {
        if (EnableAI && PerspectivePlayer is not null && !PerspectivePlayer.Active && _lastObservedMatchState is not null) {
          SubmitCommand(AIMatchController.GetCommand(_lastObservedMatchState));
        }
      }
      else {
        SubmitCommand(new StartMatchCommand());
      }
    }), (uint)ConnectFlags.OneShot);
  }
}
