namespace vmd.ccg.Match;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

[Tool]
public partial class Match : Node3D {
  private readonly CancellationTokenSource _cts = new();

  private MatchEngine _matchEngine;
  public MatchEngine MatchEngine {
    get => _matchEngine;
    set {
      _matchEngine?.CommandExecuted -= OnCommandExecuted;

      _matchEngine = value;
      value.CommandExecuted += OnCommandExecuted;

      foreach (var playerNode in _playerNodes) {
        CardsDrawn -= playerNode.Value.OnCardsDrawn;
        playerNode.Value.QueueFree();
      }
      if (IsNodeReady()) {
        LayoutMatch();
      }
    }
  }
  private PlayerId? _perspectivePlayerId;
  /// <summary>
  /// The id of the player whose perspective we should consider "first-person".
  /// In most cases this means the player representing the actual human player.
  /// </summary>
  public PlayerId PerspectivePlayerId {
    get {
      return _perspectivePlayerId ?? MatchEngine.Match.PlayerOrder.First();
    }
    set {
      _perspectivePlayerId = value;
      if (IsNodeReady()) {
        LayoutMatch();
      }
    }
  }

  private readonly PackedScene _playerScene = GD.Load<PackedScene>("res://match/player.tscn");
  private readonly Dictionary<PlayerId, Player> _playerNodes = [];

  [ExportCategory("Layout")]
  private float _playerInset = 0.0f;
  [Export(PropertyHint.Range, "0,1,0.01")]
  public float PlayerInset {
    get => _playerInset;
    set {
      _playerInset = value;
      if (IsNodeReady()) {
        LayoutMatch();
      }
    }
  }
  private Vector3 _badgePosition = Vector3.Zero;
  [Export]
  public Vector3 BadgePosition {
    get => _badgePosition;
    set {
      _badgePosition = value;
      SetAll("BadgePosition", value);
    }
  }
  private Vector3 _deckPosition = Vector3.Zero;
  [Export]
  public Vector3 DeckPosition {
    get => _deckPosition;
    set {
      _deckPosition = value;
      SetAll("DeckPosition", value);
    }
  }
  private Vector3 _handPosition = Vector3.Zero;
  [Export]
  public Vector3 HandPosition {
    get => _handPosition;
    set {
      _handPosition = value;
      SetAll("HandPosition", value);
    }
  }

  [ExportCategory("Debug")]
  [Export]
  public bool Debug { get; set; } = false;

  public override async void _Ready() {
    if (Engine.IsEditorHint()) {
      MatchEngine = await MatchDebug.LoadPreviewMatch(_cts.Token);
      if (!MatchEngine.Match.Started) {
        await MatchEngine.ExecuteCommand(new StartMatchCommand());
      }
    }

    if (MatchEngine == null) {
      if (Debug) {
        MatchEngine = MatchDebug.CreateMatchEngine();
      }
      else {
        throw new InvalidOperationException($"{Name} requires {nameof(MatchEngine)} to be assigned.");
      }
    }

    if (!MatchEngine.Match.Players.ContainsKey(PerspectivePlayerId)) {
      throw new InvalidOperationException($"{nameof(PerspectivePlayerId)} {PerspectivePlayerId} is not in the match.");
    }

    LayoutMatch();

    if (!MatchEngine.Match.Started) {
      await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
      await MatchEngine.ExecuteCommand(new StartMatchCommand());
    }
  }

  public override void _ExitTree() {
    _matchEngine?.CommandExecuted -= OnCommandExecuted;
    _cts.Cancel();
  }

  private void LayoutMatch() {
    if (!IsNodeReady() || MatchEngine == null) {
      return;
    }

    /* Place player interfaces on the wall. */
    var wall = GetNode<StaticBody3D>("Wall");
    var wallPhysics = wall.GetNode<CollisionShape3D>("CollisionShape3D").Shape as BoxShape3D;

    var playerCount = MatchEngine.Match.Players.Count;
    // sort the players:
    // - perspective player first
    // - follow order; wrap around
    var playerIds = MatchEngine.Match.PlayerOrder.ToList();
    var perspectivePlayerIdIndex = playerIds.IndexOf(PerspectivePlayerId);
    var sortedPlayerIds = playerIds
      .Skip(perspectivePlayerIdIndex)
      .Concat(playerIds.Take(perspectivePlayerIdIndex))
      .ToList();

    // we'll imagine an ellipse around the perimeter of the wall and place players along it
    // separated by an equal amount of radians
    var radiusX = wallPhysics.Size.X * (1.0f - PlayerInset);
    var radiusZ = wallPhysics.Size.Z * (1.0f - PlayerInset);
    for (int i = 0; i < playerCount; i++) {
      float playerAngle = 2.0f * MathF.PI * i / playerCount + (MathF.PI / 2.0f);
      var playerPosition = wall.Position + new Vector3(
        radiusX * MathF.Cos(playerAngle),
        wall.Position.Y,
        radiusZ * MathF.Sin(playerAngle)
      );
      var playerRotation = new Vector3(0, playerAngle - (MathF.PI / 2.0f), 0);

      var playerId = sortedPlayerIds[i];
      bool exists;
      if (!(exists = _playerNodes.TryGetValue(playerId, out Player playerNode))) {
        playerNode = _playerScene.Instantiate<Player>();
        playerNode.Owner = null;
        playerNode.Name = $"Player{playerId.Value}";
        CardsDrawn += playerNode.OnCardsDrawn;

        _playerNodes[playerId] = playerNode;
      }

      playerNode.Position = playerPosition;
      playerNode.Rotation = playerRotation;
      playerNode.BadgePosition = BadgePosition;
      playerNode.DeckPosition = DeckPosition;
      playerNode.HandPosition = HandPosition;
      playerNode.CorePlayer = MatchEngine.Match.Players[playerId];
      playerNode.Interactive = playerId == PerspectivePlayerId;
      if (playerNode.Interactive) {
        playerNode.DrawnCardsMarker = GetNode<Node3D>("DrawnCardsMarker");
      }

      if (!exists) {
        GetNode("Players").AddChild(playerNode);
      }
    }
  }

  private void SetAll(string property, Variant val) {
    foreach (var playerNode in _playerNodes.Values) {
      playerNode.Set(property, val);
    }
  }
}
