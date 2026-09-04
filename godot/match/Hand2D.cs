using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Cards;
using vmd.ccg.Core;

namespace vmd.ccg.Match;

[Tool]
[GlobalClass]
public partial class Hand2D : Control {
  private readonly PackedScene _cardScene = GD.Load<PackedScene>("res://cards/card_2d.tscn");

  public override void _Ready() {
    if (Engine.IsEditorHint()) {
      SetCards(MatchDebug.GenerateTestCards(2).Select(CardData.From), true);
    }

    ArrangeCards();
  }

  /// <summary>
  /// Instantiates and adds a card with the given <see cref="CardData"/> to the hand.
  /// </summary>
  /// <returns>The <see cref="Tween"/> used to position the hand when adding the card.</returns>
  public Tween AddCard(CardData cardDefinition) {
    AddCards([cardDefinition]);
    return ArrangeCardsAnimated();
  }

  /// <summary>
  /// Frees all cards in the hand (<b>not</b> animated).
  /// </summary>
  private void ClearCards() {
    foreach (var child in GetChildren()) {
      child.QueueFree();
    }
  }

  /// <summary>
  /// Instantiates and adds cards to the hand (<b>not</b> animated).
  /// </summary>
  private List<Control> AddCards(IEnumerable<CardData> cardData, bool preview = false) {
    List<Control> cards = [];

    foreach (var data in cardData) {
      var card = _cardScene.Instantiate<Control>();
      if (preview) {
        card.Owner = null;
      }
      card.Set("card_data", data);
      card.PivotOffsetRatio = new Vector2(0, 0.5f);

      // position the node outside the visible viewport rect
      var screenStartPosition = new Vector2(-card.Size.X, 0);
      var startPosition = GetGlobalTransformWithCanvas().AffineInverse() * screenStartPosition;
      card.Position = new Vector2(startPosition.X, 0);

      AddChild(card);
      cards.Add(card);
    }

    return cards;
  }

  /// <summary>
  /// Clears existing cards and then instantiates and adds cards to the hand (<b>not</b> animated).
  /// </summary>
  private List<Control> SetCards(IEnumerable<CardData> cardData, bool preview) {
    ClearCards();
    return AddCards(cardData, preview);
  }

  private IEnumerable<(Control, Transform)> GetCardLayout() {
    var cards = GetChildren().OfType<Control>();
    var transforms = Layout.LayoutHorizontal(
      new LayoutConstraints(
        AvailableWidth: Size.X,
        MinOverlapRatio: .3f,
        Arc: (float)Math.PI / 4,
        Radius: Size.X
      ),
      cards.Select(card => card.Size.X)
    );

    for (var i = 0; i < cards.Count() && i < transforms.Length; i++) {
      yield return (cards.ElementAt(i), transforms[i]);
    }
  }

  /// <summary>
  /// Arranges the cards in the hand (<b>not</b> animated).
  /// </summary>
  private void ArrangeCards() {
    foreach (var (card, transform) in GetCardLayout()) {
      card.Position = new Vector2(transform.Position.X, transform.Position.Y);
      card.Rotation = transform.Rotation;
      card.ZIndex = transform.ZIndex;
    }
  }

  private Tween ArrangeCardsAnimated() {
    var tween = CreateTween();

    foreach (var (card, transform) in GetCardLayout()) {
      card.PivotOffset = card.Size / 2;
      card.ZIndex = transform.ZIndex;

      tween.Parallel().TweenProperty(card, "position", new Vector2(transform.Position.X, transform.Position.Y), .5);
      tween.Parallel().TweenProperty(card, "rotation", transform.Rotation, .5);
    }

    return tween;
  }
}
