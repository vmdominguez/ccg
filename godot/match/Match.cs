namespace vmd.ccg.Match;

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Cards;
using System.Threading;

[Tool]
public partial class Match : Node3D {
  private readonly CancellationTokenSource _cts = new();

  private MatchEngine _matchEngine;
  public MatchEngine MatchEngine {
    get => _matchEngine;
    set {
      _matchEngine = value;
      foreach (var playerNode in _playerNodes) {
        playerNode.Value.QueueFree();
      }
      LayoutMatch();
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
      LayoutMatch();
    }
  }

  private readonly PackedScene _playerScene = GD.Load<PackedScene>("res://match/player.tscn");
  private readonly Dictionary<PlayerId, Player> _playerNodes = [];

  [ExportCategory("Layout")]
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
    if (Engine.IsEditorHint() || Debug) {
      MatchEngine = await TestCardRepository.LoadPreviewMatch();
      if (!MatchEngine.Match.Started) {
        await MatchEngine.ExecuteCommand(new StartMatchCommand());
      }
    }

    if (MatchEngine == null) {
      throw new InvalidOperationException($"{Name} requires {nameof(MatchEngine)} to be assigned.");
    }

    if (!MatchEngine.Match.Players.ContainsKey(PerspectivePlayerId)) {
      throw new InvalidOperationException($"{nameof(PerspectivePlayerId)} {PerspectivePlayerId} is not in the match.");
    }

    LayoutMatch();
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
    for (int i = 0; i < playerCount; i++) {
      float playerAngle = 2.0f * MathF.PI * i / playerCount + (MathF.PI / 2.0f);
      var playerPosition = wall.Position + new Vector3(
        wallPhysics.Size.X / 2.0f * MathF.Cos(playerAngle),
        wall.Position.Y,
        wallPhysics.Size.X / 2.0f * MathF.Sin(playerAngle)
      );
      var playerRotation = new Vector3(0, playerAngle - (MathF.PI / 2.0f), 0);

      var playerId = sortedPlayerIds[i];
      if (_playerNodes.TryGetValue(playerId, out Player playerNode)) {
        playerNode.Position = playerPosition;
        playerNode.Rotation = playerRotation;
        playerNode.Set("DeckPosition", DeckPosition);
        playerNode.Set("HandPosition", HandPosition);
        playerNode.CorePlayer = MatchEngine.Match.Players[playerId];
      }
      else {
        playerNode = _playerScene.Instantiate<Player>();
        playerNode.Owner = null;
        playerNode.Name = $"Player{playerId.Value}";
        playerNode.Position = playerPosition;
        playerNode.Rotation = playerRotation;
        playerNode.Set("DeckPosition", DeckPosition);
        playerNode.Set("HandPosition", HandPosition);
        playerNode.CorePlayer = MatchEngine.Match.Players[playerId];
        _playerNodes[playerId] = playerNode;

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
