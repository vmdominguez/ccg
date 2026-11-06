using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Core;
using System.Threading.Tasks;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Match;

[Tool]
[GlobalClass]
public partial class Hand : Control {
  private const double PositionTweenDuration = 0.43;
  private const double RotationTweenDuration = 0.30;
  private const float HoveredCardScale = 1.5f;
  private const float HoverPositionOffset = 300f;
  private const float MoveAwayPositionOffset = 50f;
  private const float TargetingPositionOffset = 250f;
  private const float CardAddDelay = .2f;

  [Signal] public delegate void CardsAddedEventHandler(Card[] cards);
  [Signal] public delegate void CardsArrangedEventHandler();
  [Signal] public delegate void CardHoveredEventHandler(Card card);
  [Signal] public delegate void CardTargetAcquiredEventHandler(Card card, Vector2 targetGlobalPosition);
  [Signal] public delegate void CardDragStoppedEventHandler(Card card);
  [Signal] public delegate void CardUnhoveredEventHandler(Card card);
  [Signal] public delegate void CardPlacedEventHandler(Card card);

  [Export] public Color TeamColor { get; set; }

  public override void _Ready() {
    UpdateCardGlowStates();
    ArrangeCards();

    UpdateTargetingArrowPreview();
  }

  #region Card Accessors
  public Control Cards => this.EnsureControlNode<Control>("Cards", node => MoveChild(node, 0));
  public IEnumerable<Control> GetCardSlots() => Cards.GetChildren().OfType<Control>();
  public IEnumerable<Card> GetCards() => GetCardSlots().Select(s => s.GetChild<Card>(0));
  public int GetIndex(Card card) => GetCardSlots()
    .Index()
    .Where(element => element.Item.GetChild(0) == card)
    .Select(e => e.Index)
    .FirstOrDefault(-1);
  public Card GetCard(int index) {
    if (index < 0) {
      throw new ArgumentOutOfRangeException(nameof(index), $"{nameof(index)} cannot be negative");
    }

    var cards = GetCards();
    if (index >= cards.Count()) {
      throw new ArgumentOutOfRangeException(nameof(index), $"No card exists at {nameof(index)} {index}");
    }

    return cards.ElementAt(index);
  }
  #endregion

  #region Add/Remove Cards
  /// <summary>
  /// Adds the given <see cref="CardInstance"/>s to the hand.
  /// </summary>
  /// <returns>The <see cref="Tween"/> used to position the hand when adding the cards.</returns>
  public async Task AddCards(IEnumerable<CardInstance> cardDefinitions) {
    List<Card> cards = [];
    // add each card with a delay
    foreach (var cardDefinition in cardDefinitions) {
      if (cards.Count > 0) {
        await ToSignal(GetTree().CreateTimer(CardAddDelay), Timer.SignalName.Timeout);
      }
      cards.AddRange(AddCardsInternal([cardDefinition]));
      ArrangeCardsAnimated();
    }
    AttachListeners(cards);

    await WaitForLayout();
    EmitSignal(SignalName.CardsAdded, [.. cards]);
  }

  public Card RemoveCard(int index, Node newParent) {
    var slot = GetCardSlots().ElementAt(index);
    var card = slot.GetChild<Card>(0);
    OnCardUnhovered(card);
    card.CurrentCostChanged -= UpdateCardGlowStates;
    card.Reparent(newParent, keepGlobalTransform: true);
    slot.Free();
    ArrangeCardsAnimated();
    return card;
  }

  /// <summary>
  /// Frees all cards in the hand (<b>not</b> animated).
  /// </summary>
  private void ClearCards() {
    if (GetNodeOrNull("Cards") is null) {
      return;
    }

    foreach (var child in Cards.GetChildren().OfType<Card>()) {
      child.CurrentCostChanged -= UpdateCardGlowStates;
      child.Free();
    }
  }

  /// <summary>
  /// Instantiates and adds cards to the hand (<b>not</b> animated).
  /// </summary>
  private List<Card> AddCardsInternal(IEnumerable<CardInstance> instances) {
    var cardDataRepo = this.GetContext<ICardDataRepository>();
    if (cardDataRepo is null) {
      GD.PushWarning($"{nameof(ICardDataRepository)} not found");
      return [];
    }

    List<Card> cards = [];

    foreach (var instance in instances) {
      // create a slot control with a "base" transform so that cards can animate
      // independently and then return to this base transform
      var slot = new Control() {
        Owner = null,
        PivotOffsetRatio = new Vector2(0.5f, 0.5f),
      };

      var card = Card.From(cardDataRepo.Get(instance), TeamColor);
      card.Glow = instance.CurrentCost <= PlayerAP;
      card.CurrentCostChanged += UpdateCardGlowStates;

      // position the node outside the visible viewport rect
      var screenStartPosition = new Vector2(-card.Size.X, 0);
      var startPosition = GetGlobalTransformWithCanvas().AffineInverse() * screenStartPosition;
      slot.Size = card.Size;
      slot.Position = new Vector2(startPosition.X, 0);

      slot.AddChild(card);
      Cards.AddChild(slot);
      cards.Add(card);
    }

    return cards;
  }

  /// <summary>
  /// Clears existing cards and then instantiates and adds cards to the hand and arranges (<b>not</b> animated).
  /// Event listeners are attached to the created cards.
  /// </summary>
  public List<Card> SetCards(IEnumerable<CardInstance> instances) {
    ClearCards();
    var cards = AddCardsInternal(instances);
    AttachListeners(cards);
    ArrangeCards();
    return cards;
  }
  #endregion

  #region Layout
  private IEnumerable<(Control, Transform)> GetCardLayout() {
    var cardSlots = GetCardSlots();
    var layoutCardSlots = cardSlots
      // exclude the dragged card; we'll add its transform manually
      .Where(slot => slot.GetChild(0) != _draggedCard);
    var transforms = Layout.LayoutHorizontal(
      new LayoutConstraints(
        AvailableWidth: Size.X,
        MinOverlapRatio: .3f,
        Arc: (float)Math.PI / 4,
        Radius: Size.X
      ),
      layoutCardSlots.Select(pivot => pivot.Size.X)
    );

    var draggedCardIndex = GetIndex(_draggedCard);
    for (var i = 0; i < cardSlots.Count(); i++) {
      Transform transform;
      if (i == draggedCardIndex) {
        // move the card to the targeting position
        transform = new(new System.Numerics.Vector2(
          (Size.X - _draggedCard.Size.X) / 2,
          -TargetingPositionOffset
        ));
      }
      else if (draggedCardIndex >= 0) {
        // account for the skipped slot
        transform = transforms[i < draggedCardIndex ? i : i - 1];
      }
      else {
        transform = transforms[i];
      }

      yield return (cardSlots.ElementAt(i), transform);
    }
  }

  /// <summary>
  /// Arranges the cards in the hand (<b>not</b> animated).
  /// </summary>
  private void ArrangeCards() {
    var layout = GetCardLayout().ToList();
    foreach (var (slot, transform) in layout) {
      slot.Position = new Vector2(transform.Position.X, transform.Position.Y);
      slot.Rotation = transform.Rotation;
      slot.ZIndex = 0;
      var card = slot.GetChild<Card>(0);
      card.Position = Vector2.Zero;
      card.Rotation = 0;
    }

    if (Engine.IsEditorHint() && layout.Count > 0) {
      var hoveredIndex = 0;
      ApplyImmediateHoverTransform(layout[hoveredIndex].Item1.GetChild<Card>(0));

      for (var index = 0; index < layout.Count; index++) {
        var (slot, _) = layout[index];
        if (index < hoveredIndex) {
          slot.Position = new Vector2(slot.Position.X - MoveAwayPositionOffset, slot.Position.Y);
        }
        else if (index > hoveredIndex) {
          slot.Position = new Vector2(slot.Position.X + MoveAwayPositionOffset, slot.Position.Y);
        }
      }
    }
  }

  private Card _hoveredCard;
  private Card _draggedCard;
  // the position (relative to the dragged card) of the mouse when its drag was started
  private Vector2 _draggedCardMousePositionOffset;
  private bool _draggedCardIsPlaced;
  private Tween _layoutTween;

  private void ArrangeCardsAnimated() {
    _layoutTween?.Kill();

    var layout = GetCardLayout().ToList();
    if (layout.Count == 0) {
      _layoutTween = null;
      return;
    }

    var tween = CreateTween();
    _layoutTween = tween;

    tween.Connect(Tween.SignalName.Finished, Callable.From(() => EmitSignal(SignalName.CardsArranged)));

    var hoveredIndex = _hoveredCard is null
      ? -1
      : layout.FindIndex(entry => entry.Item1.GetChild<Card>(0) == _hoveredCard);

    for (var index = 0; index < layout.Count; index++) {
      var (slot, transform) = layout[index];
      var card = slot.GetChild<Card>(0);

      // we won't apply any transforms to the dragged card unless it needs to move to the targeting position
      if (card == _draggedCard && !card.RequiresTarget) {
        continue;
      }

      var targetPosition = new Vector2(transform.Position.X, transform.Position.Y);
      var targetRotation = transform.Rotation;
      var targetZIndex = 0;

      if (_hoveredCard is not null) {
        if (card == _hoveredCard) {
          targetPosition.Y -= HoverPositionOffset;
          targetRotation = 0;
          targetZIndex = 1;
        }
        else if (index < hoveredIndex) {
          targetPosition.X -= MoveAwayPositionOffset;
        }
        else {
          targetPosition.X += MoveAwayPositionOffset;
        }
      }
      if (card == _draggedCard) {
        targetZIndex = 1;
      }

      slot.ZIndex = targetZIndex;
      tween.Parallel().TweenProperty(slot, "position", targetPosition, PositionTweenDuration)
        .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
      tween.Parallel().TweenProperty(slot, "rotation", targetRotation, RotationTweenDuration)
        .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
      tween.Parallel().TweenProperty(card, "scale", _hoveredCard == card ? Vector2.One * HoveredCardScale : Vector2.One, PositionTweenDuration)
        .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
      tween.Parallel().TweenProperty(card, "position", Vector2.Zero, PositionTweenDuration)
        .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
      tween.Parallel().TweenProperty(card, "rotation", 0.0f, RotationTweenDuration)
        .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
    }

    if (!tween.HasTweeners()) {
      tween.Kill();
    }
  }

  private async Task WaitForLayout() {
    while (_layoutTween is { } tween) {
      // our initial layout tween has been killed and no new one has been set
      if (!tween.IsValid()) {
        if (ReferenceEquals(_layoutTween, tween)) {
          return;
        }
        continue;
      }

      var finished = false;
      var finishedHandler = Callable.From(() => finished = true);

      tween.Connect(Tween.SignalName.Finished, finishedHandler);
      try {
        // poll process_frame so a killed tween can interrupt the signal wait
        while (!finished && tween.IsValid() && ReferenceEquals(_layoutTween, tween)) {
          await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
      }
      finally {
        if (tween.IsValid() && tween.IsConnected(Tween.SignalName.Finished, finishedHandler)) {
          tween.Disconnect(Tween.SignalName.Finished, finishedHandler);
        }
      }

      // the current tween finished normally, so the layout is settled
      if (finished && ReferenceEquals(_layoutTween, tween)) {
        return;
      }

      // the current tween was killed without being replaced; there is nothing left to wait for
      if (!tween.IsValid() && ReferenceEquals(_layoutTween, tween)) {
        return;
      }

      // a replacement tween is now current; continue and wait for it
    }
  }

  public void HoverCard(int index) => OnCardHovered(GetCard(index));
  public void UnhoverCard(int index) => OnCardUnhovered(GetCard(index));

  private void OnCardHovered(Card card) {
    if (_hoveredCard == card) {
      return;
    }

    _hoveredCard = card;
    ApplyImmediateHoverTransform(card);
    EmitSignal(SignalName.CardHovered, _hoveredCard);
    ArrangeCardsAnimated();
  }

  private void OnCardUnhovered(Card card) {
    if (_hoveredCard != card) {
      return;
    }


    _hoveredCard = null;
    if (card is not null) {
      EmitSignal(SignalName.CardUnhovered, card);
    }
    ArrangeCardsAnimated();
  }

  public void DragCard(int index) => OnCardDragStarted(GetCard(index));

  private void OnCardDragStarted(Card card) {
    _draggedCard = card;
    _draggedCardIsPlaced = false;
    if (EnableMouseInput) {
      _draggedCardMousePositionOffset = GetGlobalMousePosition() - _draggedCard.GlobalPosition;
    }

    OnCardUnhovered(_hoveredCard);
    DetachListeners(GetCards());

    if (card.RequiresTarget) {
      Arrow.StartTargeting(card);
    }
  }

  public void SetDragPosition(Vector2 position) {
    if (_draggedCard is null) {
      return;
    }

    if (_draggedCard.RequiresTarget) {
      Arrow.UpdateTarget(position);
      EmitSignal(SignalName.CardTargetAcquired, _draggedCard, GlobalPosition + position);
    }
    else {
      _draggedCard.Position = position;
    }
  }

  private bool DraggedCardIsInCancelZone()
    => _draggedCard is null || _draggedCard.Position.Y > 0;

  public void StopDraggingCard() {
    _draggedCardMousePositionOffset = default;
    if (_draggedCard is null) {
      GD.PushWarning($"{nameof(StopDraggingCard)} called but {nameof(_draggedCard)} is null");
      return;
    }
    EmitSignal(SignalName.CardDragStopped, _draggedCard);

    if (_draggedCard.RequiresTarget || DraggedCardIsInCancelZone()) {
      if (_draggedCard.RequiresTarget) {
        Arrow.StopTargeting();
      }
      ReturnPlacedCard();
      AttachListeners(GetCards());
    }
    else {
      // not in the cancel zone; the card remains where it was "placed"
      _draggedCardIsPlaced = true;
      EmitSignal(SignalName.CardPlaced, _draggedCard);
      AttachListeners(GetCards().Where(card => card != _draggedCard));
    }
  }

  public void ReturnPlacedCard() {
    if (_draggedCard is not null) {
      _draggedCard = null;
      _draggedCardIsPlaced = false;
      ArrangeCardsAnimated();
    }
  }

  public override void _Notification(int what) {
    switch ((long)what) {
      case NotificationResized:
        ArrangeCards();
        break;
      case NotificationDragEnd:
        if (_draggedCard is null) {
          // this might be another drag that we don't need to worry about
          return;
        }
        StopDraggingCard();
        break;
    }
  }

  private void ApplyImmediateHoverTransform(Card card) {
    foreach (var (pivot, transform) in GetCardLayout()) {
      if (pivot.GetChild<Card>(0) != card) {
        continue;
      }

      pivot.Position = new Vector2(transform.Position.X, transform.Position.Y - HoverPositionOffset);
      pivot.Rotation = 0;
      pivot.ZIndex = 1;
      card.Position = Vector2.Zero;
      card.Rotation = 0;
      card.Scale = Vector2.One * HoveredCardScale;
      return;
    }
  }
  #endregion

  #region Player AP
  private int _playerAp = 0;
  public int PlayerAP {
    get => _playerAp;
    set {
      _playerAp = value;
      if (IsNodeReady()) {
        UpdateCardGlowStates();
      }
    }
  }

  private void UpdateCardGlowStates() {
    foreach (var card in GetCards()) {
      card.Glow = card.CardData?.CurrentCost <= PlayerAP;
    }
  }
  #endregion

  #region Event/Signal Handling
  private bool _enableMouseInput = true;
  [Export]
  public bool EnableMouseInput {
    get => _enableMouseInput;
    set {
      bool prev = _enableMouseInput;
      _enableMouseInput = value;
      if (_draggedCard is null) {
        // we're not dragging a card, so listeners are attached if mouse input was enabled/detached if disabled
        if (value && !prev) {
          // enable mouse input was toggled on; attach listeners
          AttachListeners(GetCards());
        }

        if (!value && prev) {
          // enable mouse input was toggled off; detach listeners
          DetachListeners(GetCards());
        }
      } // else: we're currently dragging a card so listeners aren't attached and shouldn't be
    }
  }

  public override void _Process(double delta) {
    if (EnableMouseInput && _draggedCard is not null) {
      if (_draggedCard.RequiresTarget) {
        if (Arrow is not null) {
          // dragging a work card; update the targeting arrow
          var canDrop = false;
          // check drag data to see if we're on a valid drop target
          var viewport = GetViewport();
          var dragData = viewport.GuiGetDragData();
          if (dragData.VariantType == Variant.Type.Dictionary) {
            var dict = dragData.AsGodotDictionary();
            if (dict.TryGetValue("can_drop", out var canDropDictVariant)
              && canDropDictVariant.VariantType == Variant.Type.Dictionary) {
              var canDropDict = canDropDictVariant.AsGodotDictionary();
              if (canDropDict.TryGetValue("can_drop", out var canDropVariant)
                && canDropVariant.VariantType == Variant.Type.Bool && canDropVariant.AsBool()
                && canDropDict.TryGetValue("position", out var positionVariant)
                && positionVariant.VariantType == Variant.Type.Vector2) {
                var canDropAtGlobalPosition = positionVariant.AsVector2();
                canDrop = GetGlobalMousePosition() == canDropAtGlobalPosition;
              }
            }
          }

          Arrow.UpdateTarget(canDrop);
          SetDragPosition(GetLocalMousePosition());
        }
      }
      else if (!_draggedCardIsPlaced) {
        // dragging another kind of card; update its position
        _draggedCard.GlobalPosition = GetGlobalMousePosition() - _draggedCardMousePositionOffset;
        // change its scale if necessary to indicate whether it will be placed when the drag ends
        Vector2? newScale = null;
        if (DraggedCardIsInCancelZone()) {
          if (_draggedCard.Scale != Vector2.One) {
            newScale = Vector2.One;
          }
        }
        else {
          if (_draggedCard.Scale != Vector2.One * HoveredCardScale) {
            newScale = Vector2.One * HoveredCardScale;
          }
        }
        if (newScale.HasValue) {
          CreateTween().TweenProperty(_draggedCard, "scale", newScale.Value, PositionTweenDuration)
            .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
        }
      }
    }
  }

  private void AttachListeners(IEnumerable<Card> cards) {
    if (!EnableMouseInput) {
      return;
    }

    foreach (var card in cards) {
      // using Connect to get automatic disconnection,
      // see https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_signals.html#no-automatic-disconnection-a-custom-signal
      card.Connect(Card.SignalName.Hovered, Callable.From<Card>(OnCardHovered));
      card.Connect(Card.SignalName.Unhovered, Callable.From<Card>(OnCardUnhovered));
      card.Connect(Card.SignalName.DragStarted, Callable.From<Card>(OnCardDragStarted));
    }
  }

  private void DetachListeners(IEnumerable<Card> cards) {
    if (!EnableMouseInput) {
      return;
    }

    foreach (var card in cards) {
      card.Disconnect(Card.SignalName.Hovered, Callable.From<Card>(OnCardHovered));
      card.Disconnect(Card.SignalName.Unhovered, Callable.From<Card>(OnCardUnhovered));
      card.Disconnect(Card.SignalName.DragStarted, Callable.From<Card>(OnCardDragStarted));
    }
  }
  #endregion
}
