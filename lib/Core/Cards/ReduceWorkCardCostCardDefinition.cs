using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Cards;

public record ReduceWorkCardCostCardDefinition(Guid Id, string Name, int BaseCost, int Reduction)
  : CardDefinition(Id, Name, BaseCost, $"Reduce the cost of the next work card you play by {Reduction}.") {
  internal override void Play(IResolutionContext context, Player player, IPlayCardArgs? args = null) {
    // reduce card costs of existing cards in the player's hand
    if (ReduceWorkCardCostTrigger.GetSetCardCostsAction(player.Id, Reduction, player.Hand, true) is { } action) {
      context.EnqueueAction(action);
    }

    context.MatchEngine.Triggers.Add(new ReduceWorkCardCostTrigger(player, this));
  }
}
