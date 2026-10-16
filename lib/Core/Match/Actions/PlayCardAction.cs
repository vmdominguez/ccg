using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record PlayCardAction(int PlayerId, int CardIndex, IPlayCardArgs? Args = null) : IAction {
  public void Resolve(IResolutionContext context) {
    if (!context.Match.CurrentTeam.Players.TryGetValue(PlayerId, out var player)) {
      throw new InvalidOperationException($"No player with id {PlayerId} was found on the current team");
    }
    if (CardIndex >= player.Hand.Count) {
      throw new InvalidOperationException($"{player.Name} does not have a card in their hand at index {CardIndex}");
    }
    var card = player.Hand[CardIndex];
    if (card.CurrentCost > player.AP) {
      throw new InvalidOperationException($"{player.Name} does not have enough AP to play {card.Definition.Name} (current cost {card.CurrentCost})");
    }

    if (!player.Remove(card)) {
      throw new Exception($"Could not remove {card.Definition.Name} from {player.Name}'s hand");
    }
    context.EnqueueAction(new SetPlayerAPAction(player, player.AP - card.CurrentCost));
    context.PublishEvent(new CardPlayedEvent(player, card, CardIndex, card.CurrentCost));

    card.Definition.Play(context, player, Args);
  }
}
