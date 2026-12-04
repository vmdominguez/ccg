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
  private void OnPlayerAPChanged(EventContext<PlayerAPChangedEvent> context) {
    if (context.Event.Player.Id == PerspectivePlayer?.Id) {
      UpdateAPBadge();

      foreach (var card in Hand.GetCards()) {
        card.Glow = context.Event.AP >= card.CurrentCost;
      }
    }
  }

  private Card.CardState ToCardState(CardInstance cardInstance) {
    var cardData = Context!.EntityMap.Cards[cardInstance.Definition.Id];
    return new(cardData, cardInstance.CurrentCost, PerspectivePlayer is not null && PerspectivePlayer.AP >= cardInstance.CurrentCost);
  }

  private async void OnCardsDrawn(EventContext<CardsDrawnEvent> context) {
    if (context.Event.Player.Id != PerspectivePlayer?.Id) {
      return;
    }

    context.Barrier.Add();
    await Hand.AddCards(context.Event.Cards.Select(ToCardState));
    context.Barrier.Done();
  }

  private void HandleCardTarget(Card card, Vector2 globalPosition, bool selected) {
    var canPlace = false;
    if (card.RequiresTarget && PerspectivePlayer is not null
      && Wall.Sections.FirstOrDefault(section => section.GetGlobalRect().HasPoint(globalPosition)) is { } targetedSection) {
      var localPosition = globalPosition - targetedSection.GlobalPosition;
      var placementPosition = targetedSection.WallVectorFromLocalPosition(localPosition);
      var cardInstance = PerspectivePlayer.Hand[card.HandIndex];
      var playWorkCardArgs = new PlayWorkCardArgs(targetedSection.WallSectionIndex, placementPosition);
      if (_lastObservedMatchState is not null && cardInstance.Definition is WorkCardDefinition workCardDefinition
        && _lastObservedMatchState.Wall[targetedSection.WallSectionIndex].CanPlace(workCardDefinition.Size, placementPosition)
        && workCardDefinition.CanPlay(_lastObservedMatchState, PerspectivePlayer, playWorkCardArgs)
      ) {
        canPlace = true;
        var playCost = cardInstance.Definition.PlayCost(_lastObservedMatchState, PerspectivePlayer, playWorkCardArgs);
        var effectiveCurrentCost = cardInstance.CurrentCost + playCost;
        // canPlay indicates whether the card can be played at all; canPlace just indicates if it fits in the space
        var canPlay = PerspectivePlayer.AP >= effectiveCurrentCost;

        if (selected) {
          if (canPlay) {
            SubmitCommand(new PlayCardCommand(PerspectivePlayer.Id, card.HandIndex, playWorkCardArgs));
          }
          Hand.ReturnPlacedCard();
        }
        else {
          card.CurrentCost = effectiveCurrentCost;
          targetedSection.ShowTargetRect(placementPosition, workCardDefinition.Size);

          Hand.Arrow.UpdateTarget(canPlay);
        }
      }
      else {
        card.CurrentCost = cardInstance.CurrentCost;
      }
      card.Glow = PerspectivePlayer.AP >= card.CurrentCost;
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
    if (cardHandIndex >= 0 && PerspectivePlayer is not null) {
      var cardInstance = PerspectivePlayer.Hand[cardHandIndex];
      card.CurrentCost = cardInstance.CurrentCost;
    }
  }

  private (CardInstance CardInstance, Card Card)? _pendingPlayedCard;

  private void OnCardPlaced(Card card) {
    if (PerspectivePlayer is not null && card.HandIndex < PerspectivePlayer.Hand.Count
      && PerspectivePlayer.AP >= PerspectivePlayer.Hand[card.HandIndex].CurrentCost) {
      SubmitCommand(new PlayCardCommand(PerspectivePlayer.Id, card.HandIndex));
    }
    else {
      Hand.ReturnPlacedCard();
    }
  }

  private async void OnCardPlayed(EventContext<CardPlayedEvent> context) {
    context.Barrier.Add();

    Card card;
    if (context.Event.Player.Id == PerspectivePlayer?.Id) {
      // reparent to our pending played card zone so the card doesn't lose its positioning
      card = Hand.RemoveCard(context.Event.CardIndex, this);
    }
    else {
      // create the card off-screen
      var cardState = ToCardState(context.Event.Card);
      card = Card.From(cardState, Context?.EntityMap.Teams[context.MatchState.PlayerTeams[context.Event.Player].Id].Color);
      var viewportRect = GetViewportRect();
      card.Position = new Vector2(viewportRect.Size.X / 2 - card.Size.X / 2, -card.Size.Y);
      AddChild(card);

      if (card is not WorkCard) {
        // move it to the very center of the screen
        var tween = CreateTween();
        tween.TweenProperty(card, "position", new Vector2(card.Position.X, viewportRect.Size.Y / 2 - card.Size.Y / 2), 0.5f)
          .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
        await ToSignal(tween, Tween.SignalName.Finished);
        // slight delay so the player can see before it goes away
        await ToSignal(GetTree().CreateTimer(1), Timer.SignalName.Timeout);
      }
    }

    if (card is WorkCard) {
      // other events will handle the rest of the card's lifespan
      _pendingPlayedCard = (context.Event.Card, card);
    }
    else {
      // TODO: make this cooler
      var tween = CreateTween();
      tween.TweenProperty(card, "modulate:a", 0, 0.7f);
      tween.Finished += () => card.QueueFree();
    }

    EmitSignal(SignalName.CardPlayed, context.Event.Player.Id, context.Event.CardIndex);
    context.Barrier.Done();
  }

  private void OnCardInstancesChanged(EventContext<CardInstancesChangedEvent> context) {
    if (context.Event.Player.Id != PerspectivePlayer?.Id) {
      return;
    }

    foreach (var (cardIndex, changes) in context.Event.Changes) {
      if (changes.Cost is { } costChange) {
        Hand.GetCard(cardIndex).CurrentCost = costChange.Cost;
      }
    }
  }
}
