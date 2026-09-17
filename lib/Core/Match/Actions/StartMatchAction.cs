using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record StartMatchAction : IAction {
  public void Resolve(IResolutionContext context) {
    if (context.Match.Started) {
      throw new InvalidOperationException("Match has already started.");
    }

    context.Match.Started = true;
    context.PublishEvent(new MatchStartedEvent());

    foreach (var team in context.Match.Teams) {
      foreach (var player in team.Players.Values) {
        context.EnqueueAction(new SetPlayerAPAction(player, player.BaseAP));
        context.EnqueueAction(new DrawCardsAction(player, 3));
      }
    }
    context.EnqueueAction(new StartTurnAction());
  }
}
