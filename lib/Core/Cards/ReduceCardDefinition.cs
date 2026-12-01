using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Cards;

/// <summary>
/// A card that reduces the cost of the next work card played.
/// </summary>
public record ReduceCardDefinition(int Id, int BaseCost, int Reduction) : CardDefinition(Id, BaseCost) {
  internal override void Play(IResolutionContext context, Player player, CardInstance playedCard, IPlayCardArgs? args = null) {
    // reduce card costs of existing cards in the player's hand
    context.PrependActions(
      player.Hand
        .Where(card => card.Definition is WorkCardDefinition)
        .Select(card => new AddCardEffectAction(player, card, new ReduceCostCardEffect(player.Id, Reduction, playedCard)))
    );

    context.MatchEngine.Triggers.Add(new LambdaTrigger((@event, matchState) => {
      if (@event is CardPlayedEvent cardPlayedEvent && cardPlayedEvent.Player.Id == player.Id && cardPlayedEvent.Card.Definition is WorkCardDefinition
        && cardPlayedEvent.Card.Effects.OfType<ReduceCostCardEffect>().Any(effect => effect.EffectiveReduction is not null && effect.Cause == playedCard)) {
        // a work card was played with reduced cost, remove the trigger and card effects
        return new(
          Actions: matchState.Players[player.Id].Hand
            .Where(card => card.Definition is WorkCardDefinition)
            .Select(card => new RemoveCardEffectAction(player, card, card.Effects.OfType<ReduceCostCardEffect>().First(effect => effect.Cause == playedCard))),
          Remove: true
        );
      }

      if (@event is CardsDrawnEvent cardsDrawnEvent && cardsDrawnEvent.Player.Id == player.Id) {
        // cards were drawn, add the effect to the relevant ones
        return new(
          cardsDrawnEvent.Cards
            .Where(card => card.Definition is WorkCardDefinition)
            .Select(card => new AddCardEffectAction(player, card, new ReduceCostCardEffect(player.Id, Reduction, playedCard)))
        );
      }

      return TriggerResult.Noop();
    }));
  }
}

public class ReduceCostCardEffect(int playerId, int baseReduction, CardInstance cause) : CardEffect {
  internal CardInstance Cause => cause;
  public int? EffectiveReduction { get; private set; }

  internal override void OnAdd(IResolutionContext context, int cardIndex, CardInstance card) {
    ApplyReduction(context, cardIndex, card, baseReduction);
  }

  internal override void OnCardCostChange(IResolutionContext context, int cardIndex, CardInstance card) {
    if (EffectiveReduction is null || EffectiveReduction < baseReduction) {
      // if a reduction hasn't been applied (or hasn't been fully applied), try to apply again
      ApplyReduction(context, cardIndex, card, baseReduction - (EffectiveReduction ?? 0));
    }
  }

  private void ApplyReduction(IResolutionContext context, int cardIndex, CardInstance card, int maxReduction) {
    var diff = card.CurrentCost - Math.Max(0, card.CurrentCost - maxReduction);
    if (diff == 0) {
      return;
    }

    EffectiveReduction = diff;
    context.PrependActions([new SetCardInstanceCostsAction(playerId, new Dictionary<int, int>() { [cardIndex] = card.CurrentCost - diff })]);
  }

  internal override void OnRemove(IResolutionContext context, int cardIndex, CardInstance card) {
    if (EffectiveReduction is null) {
      return;
    }

    context.PrependActions([new SetCardInstanceCostsAction(playerId, new Dictionary<int, int>() { [cardIndex] = card.CurrentCost + EffectiveReduction.Value })]);
  }
}
