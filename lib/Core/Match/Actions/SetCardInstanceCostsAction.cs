using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record SetCardInstanceCostsAction(int PlayerId, IReadOnlyDictionary<int, int> Costs) : IAction {
  public void Resolve(IResolutionContext context) {
    if (!context.MatchEngine.Players.TryGetValue(PlayerId, out var player)) {
      throw new InvalidOperationException($"No player with id {PlayerId} found");
    }
    Dictionary<int, CardInstanceChanges> changes = Costs.ToDictionary(
      pair => pair.Key,
      pair => {
        var cardIndex = pair.Key;
        if (cardIndex < 0 || cardIndex >= player.Hand.Count) {
          throw new InvalidOperationException($"Player {nameof(Player)} {player.Id} does not have cards at all indices [{string.Join(",", Costs.Keys)}]");
        }
        return new CardInstanceChanges(new CardInstanceCostChange(pair.Value, pair.Value - player.Hand[cardIndex].CurrentCost));
      }
    );

    foreach (var (cardIndex, newCost) in Costs) {
      player.Hand[cardIndex].CurrentCost = newCost;
    }
    context.PublishEvent(new CardInstancesChangedEvent(player, changes));

    foreach (var (cardIndex, _) in changes) {
      var card = player.Hand[cardIndex];
      foreach (var effect in card.Effects) {
        effect.OnCardCostChange(context, cardIndex, card);
      }
    }
  }
}
