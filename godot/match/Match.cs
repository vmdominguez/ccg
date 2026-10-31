namespace vmd.ccg.Godot.Match;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using global::Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Match.Walls;

[Tool]
public partial class Match :
  Node2D,
  IContextContainer<MatchContext>,
  IContextContainer<ICardDataRepository>,
  IContextContainer<IWorkDataRepository> {
  public record MatchSceneContext(
    Core.Match.Match Match,
    int PerspectivePlayerId,
    IReadOnlyDictionary<Team, Color> TeamColors,
    PackedScene WallScene,
    ICardDataRepository CardDataRepository,
    IWorkDataRepository WorkRepository
  ) : MatchContext(Match, PerspectivePlayerId, TeamColors) {
    public MatchSceneContext(
      Core.Match.Match Match,
      IReadOnlyDictionary<Team, Color> TeamColors,
      PackedScene WallScene,
      ICardDataRepository CardArtTextureRepository,
      IWorkDataRepository WorkRepository
    ) : this(Match, Match.Teams[0].Players.First().Key, TeamColors, WallScene, CardArtTextureRepository, WorkRepository) { }
  };

  private readonly CancellationTokenSource _cts = new();

  private MatchSceneContext _ctx;
  public MatchSceneContext Context {
    get => _ctx;
    set {
      if (!value.Match.Teams.Any(t => t.Players.ContainsKey(value.PerspectivePlayerId))) {
        throw new ArgumentOutOfRangeException(nameof(Context), $"{nameof(Context)}.{nameof(Context.PerspectivePlayerId)} must be an id of a player within {nameof(Context)}.{nameof(MatchContext.Match)}");
      }

      _ctx?.Match.CommandExecuted -= OnCommandExecuted;

      _ctx = value;
      value.Match.CommandExecuted += OnCommandExecuted;

      if (IsNodeReady()) {
        UpdateMatchContext();
      }
    }
  }
  MatchContext IContextContainer<MatchContext>.Context => Context;
  ICardDataRepository IContextContainer<ICardDataRepository>.Context => Context?.CardDataRepository;
  IWorkDataRepository IContextContainer<IWorkDataRepository>.Context => Context?.WorkRepository;
  public Node2D WallContainer => GetNode<Node2D>("WallContainer");
  public Hand Hand => GetNode<Hand>("UILayer/UI/MarginContainer/Hand");
  public Wall Wall => GetNode("WallContainer").GetChild<Wall>(0);

  [ExportCategory("Debug")]
  [Export]
  public bool Debug { get; set; } = false;

  public override async void _Ready() {
    if (Engine.IsEditorHint()) {
      var match = await MatchDebug.LoadPreviewMatch(_cts.Token);
      Context = MatchDebug.DebugContext(match);
    }

    if (Context == null) {
      if (Debug) {
        var match = MatchDebug.CreateMatch();
        Context = MatchDebug.DebugContext(match);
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
    _ctx?.Match.CommandExecuted -= OnCommandExecuted;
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
    wall.SetSections(Context.Match.Wall);
    WallContainer.AddChild(wall);

    var player = Context.PerspectivePlayer;
    var team = Context.Match.Teams.First(t => t.Players.Keys.Contains(Context.PerspectivePlayerId));
    if (Context.TeamColors.TryGetValue(team, out var teamColor)) {
      Hand.TeamColor = teamColor;
    }
    Hand.PlayerAP = player.AP;
    Hand.SetCards(player.Hand);
  }

  private void OnPlayerAPChanged(PlayerAPChangedEvent @event) {
    if (@event.Player.Id == Context.PerspectivePlayerId) {
      Hand.PlayerAP = @event.AP;
    }
  }

  private async void OnCardsDrawn(CardsDrawnEvent @event, TaskBarrier barrier) {
    if (@event.Player.Id != Context.PerspectivePlayerId) {
      return;
    }

    barrier.Add();
    await Hand.AddCards(@event.Cards);
    barrier.Done();
  }

  private readonly Dictionary<CardDefinition, Card> _pendingPlayedCards = [];

  private void OnCardPlaced(Card card) {
    var cardInstance = Context.PerspectivePlayer.Hand[card.HandIndex];
    if (Context.PerspectivePlayer.AP >= cardInstance.CurrentCost) {
      Context.Match.ExecuteCommand(new PlayCardCommand(Context.PerspectivePlayerId, card.HandIndex));
    }
    else {
      Hand.ReturnPlacedCard();
    }
  }

  private void OnCardPlayed(CardPlayedEvent @event) {
    if (@event.Player.Id != Context.PerspectivePlayerId) {
      return;
    }

    // reparent to our pending played card zone so the card doesn't lose its positioning
    var card = Hand.RemoveCard(@event.CardIndex, this);

    if (card.CardData is WorkCardData) {
      // other events will handle the rest of the card's lifespan
      _pendingPlayedCards[@event.Card.Definition] = card;
    }
    else {
      // TODO: make this cooler
      var tween = CreateTween();
      tween.TweenProperty(card, "modulate:a", 0, 0.7f);
      tween.Finished += () => card.QueueFree();
    }
  }

  private async void OnWorkPlaced(WorkPlacedEvent @event, TaskBarrier barrier) {
    if (@event.Player.Id != Context.PerspectivePlayerId) {
      return;
    }

    if (_pendingPlayedCards.TryGetValue(@event.Placement.Work, out var card)) {
      barrier.Add();
      _pendingPlayedCards.Remove(@event.Placement.Work);
      await Wall[@event.WallSectionIndex].AddPlacement(card, @event.Placement);
      barrier.Done();
    }
    else {
      GD.PushWarning($"Pending played card not found for work placement of {@event.Placement.Work.Name}");
    }
  }

  private void OnWorkPlacementCompleted(int wallSectionIndex) {
    EmitSignal(SignalName.WorkPlacementCompleted, wallSectionIndex);
  }
}
