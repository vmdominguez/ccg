using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Triggers;

public class ReduceWorkCardCostTrigger(Player player, ReduceWorkCardCostCardDefinition cardDefinition) : ITrigger {
  TriggerResult ITrigger.OnEvent(IEvent @event, IMatchState match) => @event switch {
    // reduce the cost when cards are drawn
    CardsDrawnEvent cardsDrawnEvent => new(cardsDrawnEvent.Player.Id == player.Id ? Actions(true, cardsDrawnEvent.Cards, player.Hand.Count - cardsDrawnEvent.Cards.Count()) : []),
    // increase the cost and remove this trigger if it's been used
    CardPlayedEvent cardPlayedEvent => cardPlayedEvent.Player.Id == player.Id && cardPlayedEvent.Card.Definition is WorkCardDefinition ?
      new(Actions(false, player.Hand), Remove: true) : TriggerResult.Noop(),
    _ => TriggerResult.Noop(),
  };

  internal static SetCardInstanceCostsAction? GetSetCardCostsAction(int playerId, int reduction, IEnumerable<CardInstance> cards, bool reduce, int indexOffset = 0)
    => cards.Any(c => c.Definition is WorkCardDefinition) ?
      new SetCardInstanceCostsAction(
        playerId,
        cards.Index().Where(pair => pair.Item.Definition is WorkCardDefinition).ToDictionary(
          pair => pair.Index + indexOffset,
          pair => Math.Max(0, pair.Item.CurrentCost + (reduction * (reduce ? -1 : 1)))
        )
      ) : null;

  private IEnumerable<IAction> Actions(bool reduce, IEnumerable<CardInstance> cards, int indexOffset = 0)
    => GetSetCardCostsAction(player.Id, cardDefinition.Reduction, cards, reduce, indexOffset) is { } action ? [action] : [];
}
