using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match.Walls;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private void OnPlayerAPChanged(PlayerAPChangedEvent @event) {
    if (@event.Player.Id == Context!.PerspectivePlayerId) {
      UpdateAPBadge();

      foreach (var card in Hand.GetCards()) {
        card.Glow = @event.AP >= card.CurrentCost;
      }
    }
  }

  private Card.CardState ToCardState(CardInstance cardInstance) {
    var cardArt = Context!.ResourceRepository.GetCardArt(cardInstance.Definition);
    var cardData = CardData.From(cardInstance.Definition, cardArt);
    return new(cardData, cardInstance.CurrentCost, Context.PerspectivePlayer.AP >= cardInstance.CurrentCost);
  }

  private async void OnCardsDrawn(CardsDrawnEvent @event, TaskBarrier barrier) {
    if (@event.Player.Id != Context!.PerspectivePlayerId) {
      return;
    }

    barrier.Add();
    await Hand.AddCards(@event.Cards.Select(ToCardState));
    barrier.Done();
  }

  private void HandleCardTarget(Card card, Vector2 globalPosition, bool selected) {
    var canPlace = false;
    if (card.RequiresTarget && Wall.Sections.FirstOrDefault(section => section.GetGlobalRect().HasPoint(globalPosition)) is { } targetedSection) {
      var localPosition = globalPosition - targetedSection.GlobalPosition;
      var placementPosition = targetedSection.WallVectorFromLocalPosition(localPosition);
      var cardInstance = Context!.PerspectivePlayer.Hand[card.HandIndex];
      if (cardInstance.Definition is WorkCardDefinition workCardDefinition
        && Context.Match.Wall[targetedSection.WallSectionIndex].CanPlace(workCardDefinition, placementPosition)) {
        canPlace = true;
        var playWorkCardArgs = new PlayWorkCardArgs(targetedSection.WallSectionIndex, placementPosition);
        var playCost = cardInstance.Definition.PlayCost(Context.Match, Context.PerspectivePlayer, playWorkCardArgs);
        var effectiveCurrentCost = cardInstance.CurrentCost + playCost;

        if (selected) {
          if (Context.PerspectivePlayer.AP >= effectiveCurrentCost) {
            Context.Match.ExecuteCommand(new PlayCardCommand(Context.PerspectivePlayerId, card.HandIndex, playWorkCardArgs));
          }
          Hand.ReturnPlacedCard();
        }
        else {
          card.CurrentCost = effectiveCurrentCost;
          targetedSection.ShowTargetRect(placementPosition, workCardDefinition.Size);

          if (Context.PerspectivePlayer.AP >= effectiveCurrentCost) {
            Hand.Arrow.UpdateTarget(true);
          }
        }
      }
      else {
        card.CurrentCost = cardInstance.CurrentCost;
      }
      card.Glow = Context.PerspectivePlayer.AP >= card.CurrentCost;
    }

    if (!canPlace) {
      if (selected) {
        Hand.ReturnPlacedCard();
      }
      else {
        Hand.Arrow.UpdateTarget(false);
        HideAllTargetRects();
      }
    }
  }

  private void OnCardTargetAcquired(Card card, Vector2 globalPosition) => HandleCardTarget(card, globalPosition, false);
  private void OnCardTargetSelected(Card card, Vector2 globalPosition) => HandleCardTarget(card, globalPosition, true);

  private void OnCardDragStopped(Card card) {
    HideAllTargetRects();

    var cardHandIndex = card.HandIndex;
    if (cardHandIndex >= 0) {
      var cardInstance = Context!.PerspectivePlayer.Hand[cardHandIndex];
      card.CurrentCost = cardInstance.CurrentCost;
    }
  }

  private readonly Dictionary<CardDefinition, Card> _pendingPlayedCards = [];

  private void OnCardPlaced(Card card) {
    var cardInstance = Context!.PerspectivePlayer.Hand[card.HandIndex];
    if (Context.PerspectivePlayer.AP >= cardInstance.CurrentCost) {
      Context.Match.ExecuteCommand(new PlayCardCommand(Context.PerspectivePlayerId, card.HandIndex));
    }
    else {
      Hand.ReturnPlacedCard();
    }
  }

  private void OnCardPlayed(CardPlayedEvent @event) {
    if (@event.Player.Id != Context!.PerspectivePlayerId) {
      return;
    }

    // reparent to our pending played card zone so the card doesn't lose its positioning
    var card = Hand.RemoveCard(@event.CardIndex, this);

    if (card is WorkCard) {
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
}
