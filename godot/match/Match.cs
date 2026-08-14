namespace vmd.ccg;

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core;

[Tool]
public partial class Match : Node3D {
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
  /// <summary>
  /// The id of the player whose perspective we should consider "first-person".
  /// In most cases this means the player representing the actual human player.
  /// </summary>
  public PlayerId? PerspectivePlayerId { get; set; }

  private float _handOffset = 0f;
  [Export]
  public float HandOffset {
    get => _handOffset;
    set {
      _handOffset = value;
      LayoutMatch();
    }
  }

  private Dictionary<PlayerId, Node3D> _playerNodes = [];
  private readonly PackedScene _handScene = GD.Load<PackedScene>("res://match/hand.tscn");

  public override async void _Ready() {
    if (Engine.IsEditorHint()) {
      MatchEngine = new MatchEngine(new Core.Match.Match(
        new Player(new PlayerId(0), "player 1", GeneratePreviewCards()),
        new Player(new PlayerId(1), "player 2", GeneratePreviewCards())
      ));
      await MatchEngine.ExecuteCommand(new StartMatchCommand());
    }

    if (MatchEngine == null) {
      throw new InvalidOperationException($"{Name} requires {nameof(MatchEngine)} to be assigned.");
    }

    if (PerspectivePlayerId == null) {
      PerspectivePlayerId = MatchEngine.Match.Players.First().Value.Id;
    }

    if (!MatchEngine.Match.Players.ContainsKey(PerspectivePlayerId.Value)) {
      throw new InvalidOperationException($"{nameof(PerspectivePlayerId)} {PerspectivePlayerId.Value} is not in the match.");
    }

    LayoutMatch();
  }

  private void LayoutMatch() {
    if (!IsNodeReady()) {
      return;
    }

    /* Place player interfaces on the wall. */
    var wall = GetNode<StaticBody3D>("Wall");
    var wallPhysics = wall.GetNode<CollisionShape3D>("CollisionShape3D").Shape as BoxShape3D;

    var playerCount = MatchEngine.Match.Players.Count;
    // sort the players:
    // - perspective player first
    // - otherwise sort by id value
    var sortedPlayers = MatchEngine.Match.Players.ToList();
    sortedPlayers.Sort((a, b) => {
      if (a.Key == PerspectivePlayerId) {
        return -1;
      }
      if (b.Key == PerspectivePlayerId) {
        return 1;
      }
      return a.Key.Value - b.Key.Value;
    });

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

      var player = sortedPlayers[i];
      if (_playerNodes.TryGetValue(player.Key, out Node3D playerNode)) {
        playerNode.Position = playerPosition;
        playerNode.Rotation = playerRotation;

        var hand = playerNode.GetNode<Node3D>("Hand");
        hand.Position = new Vector3(0, HandOffset, 0);
      }
      else {
        playerNode = new Node3D {
          Owner = null,
          Name = $"Player{player.Key.Value}",
          Position = playerPosition,
          Rotation = playerRotation,
        };
        _playerNodes[player.Key] = playerNode;

        var hand = _handScene.Instantiate<Node3D>();
        hand.Position = new Vector3(0, HandOffset, 0);
        hand.Name = "Hand";
        playerNode.AddChild(hand);
        GetNode("Players").AddChild(playerNode);
      }
    }
  }

  #region Preview
  private record TestCardDefinition(Guid Id, string Name, int BaseCost) : ICardDefinition { }

  readonly Random rnd = new();
  private List<TestCardDefinition> GeneratePreviewCards() {
    List<TestCardDefinition> cards = [];
    for (int i = 0; i < 50; i++) {
      cards.Add(new TestCardDefinition(Guid.NewGuid(), $"Card {i}", rnd.Next(1, 4)));
    }
    return cards;
  }
  #endregion
}
