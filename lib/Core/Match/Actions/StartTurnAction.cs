using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record StartTurnAction : IAction {
  public void Resolve(IResolutionContext context) {
    context.PublishEvent(new TurnStartedEvent(context.Match.CurrentPlayer.Id));
    // on the first turn, the first player does _not_ draw a card
    if (context.Match.Turn != 0 || context.Match.CurrentPlayer.Id.Value != 0) {
      context.EnqueueAction(new DrawCardsAction(context.Match.CurrentPlayer, 1));
    }
  }
}
