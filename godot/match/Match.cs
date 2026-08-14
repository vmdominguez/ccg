namespace vmd.ccg;

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Cards;
using System.Threading.Tasks;
using vmd.ccg.Core.Serialization;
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

  private float _handOffset = 0f;
  [Export]
  public float HandOffset {
    get => _handOffset;
    set {
      _handOffset = value;
      LayoutMatch();
    }
  }

  private readonly Dictionary<PlayerId, Node3D> _playerNodes = [];
  private readonly PackedScene _cardScene = GD.Load<PackedScene>("res://cards/card_3d.tscn");
  private readonly PackedScene _handScene = GD.Load<PackedScene>("res://match/hand.tscn");

  public override async void _Ready() {
    if (Engine.IsEditorHint()) {
      MatchEngine = await LoadPreviewMatch();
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
      if (_playerNodes.TryGetValue(playerId, out Node3D playerNode)) {
        playerNode.Position = playerPosition;
        playerNode.Rotation = playerRotation;

        var hand = playerNode.GetNode<Node3D>("Hand");
        hand.Position = new Vector3(0, HandOffset, 0);
      }
      else {
        playerNode = new Node3D {
          Owner = null,
          Name = $"Player{playerId.Value}",
          Position = playerPosition,
          Rotation = playerRotation,
        };
        _playerNodes[playerId] = playerNode;

        var hand = _handScene.Instantiate<Node3D>();
        hand.Position = new Vector3(0, HandOffset, 0);
        hand.Name = "Hand";
        hand.Set("preview_enabled", false);
        List<Node3D> handCards = [];
        var player = MatchEngine.Match.Players[playerId];
        foreach (var cardDefinition in player.Hand) {
          var card = _cardScene.Instantiate<Node3D>();
          card.Set("card_data", CardData.From(cardDefinition));
          GetNode("Cards").AddChild(card);
          handCards.Add(card);
        }
        _ = hand.Call("set_cards", new Godot.Collections.Array<Node3D>(handCards.ToArray()));
        playerNode.AddChild(hand);

        GetNode("Players").AddChild(playerNode);
      }
    }
  }

  public override void _ExitTree() {
    _cts.Cancel();
    _cts.Dispose();
  }

  #region Preview
  private Task<MatchEngine> LoadPreviewMatch() {
    var json = FileAccess.GetFileAsString("res://testdata/match-started.json");
    return MatchDeserializer.FromJson(json, new TestCardRepository(), _cts.Token);
  }
  #endregion
}
