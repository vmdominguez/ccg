namespace vmd.ccg.Match;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Cards;
using vmd.ccg.Core.Match;

[GlobalClass]
[Tool]
public partial class Player : Node3D {
  private readonly CancellationTokenSource _cts = new();
  private readonly PackedScene _cardScene = GD.Load<PackedScene>("res://cards/card_3d.tscn");
  private readonly TestCardRepository _repo = new();

  private Core.Match.Player _player;
  public Core.Match.Player CorePlayer {
    get => _player;
    set {
      _player = value;
      if (IsNodeReady()) {
        Update();
      }
    }
  }

  private bool _interactive = true;
  [Export]
  public bool Interactive {
    get => _interactive;
    set {
      _interactive = value;
      GetNode<Marker3D>("Layout/BadgeMarker").Rotation = value ? Vector3.Zero : new Vector3(Mathf.Pi, 0, Mathf.Pi);
      GetNode<Marker3D>("Layout/HandMarker").Rotation = value ? Vector3.Zero : new Vector3(Mathf.Pi, 0, 0);
      Hand.Set("interactive", value);
    }
  }

  [ExportCategory("Layout")]
  private Vector3 _badgePosition = Vector3.Zero;
  [Export]
  public Vector3 BadgePosition {
    get => _badgePosition;
    set {
      _badgePosition = value;
      GetNode<Marker3D>("Layout/BadgeMarker").Position = _badgePosition;
    }
  }
  private Vector3 _deckPosition = Vector3.Zero;
  [Export]
  public Vector3 DeckPosition {
    get => _deckPosition;
    set {
      _deckPosition = value;
      GetNode<Marker3D>("Layout/DeckMarker").Position = _deckPosition;
      _ = Hand.Call("arrange_cards");
    }
  }
  private Vector3 _handPosition = Vector3.Zero;
  [Export]
  public Vector3 HandPosition {
    get => _handPosition;
    set {
      _handPosition = value;
      GetNode<Marker3D>("Layout/HandMarker").Position = _handPosition;
      _ = Hand.Call("arrange_cards");
    }
  }
  [Export]
  private Node3D _drawnCardMarker;
  public Node3D DrawnCardsMarker {
    get => _drawnCardMarker;
    set {
      _drawnCardMarker = value;
      if (IsNodeReady()) {
        Hand.Set("drawn_card_marker", _drawnCardMarker);
      }
    }
  }

  private Control Badge => GetNode<Control>("UI/BadgeViewport/Badge");
  private Node3D Deck => GetNode<Node3D>("Layout/DeckMarker/Deck");
  private Node3D Hand => GetNode<Node3D>("Layout/HandMarker/Hand");
  private Node3D Cards => GetNode<Node3D>("Layout/DeckMarker/Cards");

  public override void _Ready() {
    Update();
  }

  public override void _ExitTree() {
    _cts.Cancel();
  }

  internal async void OnCardsDrawn(int playerId, Godot.Collections.Array<string> cardInstanceIds, TaskBarrier barrier) {
    if (new PlayerId(playerId) != CorePlayer.Id) {
      return;
    }

    var cardNodes = await Task.WhenAll(cardInstanceIds.Select(async id => {
      var card = _cardScene.Instantiate<Node3D>();
      card.Name = $"Card_{id}";
      var cardDefinition = await _repo.Get(Guid.Parse(id), _cts.Token);
      card.Set("card_data", CardData.From(cardDefinition));
      Cards.AddChild(card);
      return card;
    }));

    // we'll indicate the task is done when the card_added signal is emitted
    // for each card we added to the hand
    barrier.Add();
    var remainingCardNodes = cardNodes.ToList();
    Callable onCardAddedCallable = Callable.From(() => { });
    onCardAddedCallable = Callable.From((Node3D card) => {
      remainingCardNodes.Remove(card);

      if (remainingCardNodes.Count == 0) {
        barrier.Done();
        Hand.Disconnect("card_added", onCardAddedCallable);
      }
    });
    Hand.Connect("card_added", onCardAddedCallable);

    try {
      Hand.Call("add_cards", new Godot.Collections.Array<Node3D>(cardNodes));
    }
    catch {
      barrier.Done();
      throw;
    }
  }

  private void Update() {
    Hand.Set("drawn_cards_marker", DrawnCardsMarker);

    if (_player == null) {
      return;
    }

    UpdateBadgeDecal();

    Deck.Set("max_card_count", _player.DeckCount * 2);
    Deck.Set("card_count", _player.DeckCount);

    List<Node3D> handCards = [];
    foreach (var cardDefinition in _player.Hand) {
      var card = _cardScene.Instantiate<Node3D>();
      card.Name = $"Card_{cardDefinition.Id}";
      card.Set("card_data", CardData.From(cardDefinition));
      Cards.AddChild(card);
      handCards.Add(card);
    }
    var clearedCardNodes = Hand.Call("set_cards", new Godot.Collections.Array<Node3D>(handCards.ToArray()))
      .AsGodotArray<Node3D>();
    foreach (var cleared in clearedCardNodes) {
      cleared.QueueFree();
    }
  }

  private async void UpdateBadgeDecal() {
    if (_player == null) {
      return;
    }

    Badge.Set("value", _player.Health);

    await ToSignal(
      RenderingServer.Singleton,
      RenderingServer.SignalName.FramePostDraw
    );

    var badgeDecal = GetNode<Decal>("Layout/BadgeMarker/BadgeDecal");
    var badgeViewport = GetNode<SubViewport>("UI/BadgeViewport");
    var image = badgeViewport.GetTexture().GetImage();
    badgeDecal.TextureAlbedo = ImageTexture.CreateFromImage(image);
  }
}
