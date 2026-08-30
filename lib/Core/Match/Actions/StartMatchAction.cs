using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record StartMatchAction : IAction {
  public void Resolve(IResolutionContext context) {
    if (context.Match.Started) {
      throw new InvalidOperationException("Match has already started.");
    }

    context.Match.Started = true;
    context.PublishEvent(new MatchStartedEvent());

    for (var i = 0; i < context.Match.PlayerOrder.Count; i++) {
      var playerId = context.Match.PlayerOrder.ElementAt(i);
      var player = context.Match.Players[playerId];
      // first player draws 3 cards, other players draw 4
      var numCards = i == 0 ? 3 : 4;
      context.EnqueueAction(new DrawCardsAction(player, numCards));
    }
    context.EnqueueAction(new StartTurnAction());
  }
}
