namespace vmd.ccg.Match;

using System.Collections.Generic;
using Godot;
using vmd.ccg.Cards;

[GlobalClass]
[Tool]
public partial class Player : Node3D {
  private readonly PackedScene _cardScene = GD.Load<PackedScene>("res://cards/card_3d.tscn");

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

  private Control Badge => GetNode<Control>("UI/BadgeViewport/Badge");
  private Node3D Deck => GetNode<Node3D>("Layout/DeckMarker/Deck");
  private Node3D Hand => GetNode<Node3D>("Layout/HandMarker/Hand");
  private Node3D Cards => GetNode<Node3D>("Layout/DeckMarker/Cards");

  public override void _Ready() {
    Update();
  }

  private void Update() {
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
