using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record PlayCardAction(int PlayerId, int CardIndex, IPlayCardArgs? Args = null) : IAction {
  public void Resolve(IResolutionContext context) {
    if (!context.MatchEngine.CurrentTeam.Players.TryGetValue(PlayerId, out var player)) {
      throw new InvalidOperationException($"No player with id {PlayerId} was found on the current team");
    }
    if (CardIndex >= player.Hand.Count) {
      throw new InvalidOperationException($"{nameof(Player)} {player.Id} does not have a card in their hand at index {CardIndex}");
    }
    var card = player.Hand[CardIndex];
    var playCost = card.Definition.PlayCost(context.MatchEngine, player, Args);
    var effectiveCost = card.CurrentCost + playCost;
    if (effectiveCost > player.AP) {
      var playCostMsg = "";
      if (playCost != 0) {
        playCostMsg = $", play cost {((playCost > 0) ? "+" : "")}{playCost}";
      }
      throw new InvalidOperationException($"{nameof(Player)} {player.Id} does not have enough AP to play {nameof(CardDefinition)} {card.Definition.Id} (current cost {card.CurrentCost}){playCostMsg}");
    }

    if (!player.Remove(card)) {
      throw new Exception($"Could not remove instance of {nameof(CardDefinition)} {card.Definition.Id} from {nameof(Player)} {player.Id}'s hand");
    }
    context.EnqueueAction(new SetPlayerAPAction(player, player.AP - effectiveCost));
    context.PublishEvent(new CardPlayedEvent(player, card, CardIndex, effectiveCost));

    card.Definition.Play(context, player, card, Args);
  }
}
