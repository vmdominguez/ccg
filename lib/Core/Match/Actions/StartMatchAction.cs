using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record StartMatchAction : IAction {
  public void Resolve(IResolutionContext context) {
    if (context.MatchEngine.Started) {
      throw new InvalidOperationException("Match has already started.");
    }

    context.MatchEngine.Started = true;
    context.PublishEvent(new MatchStartedEvent());

    foreach (var team in context.MatchEngine.Teams) {
      foreach (var player in team.Players.Values) {
        context.EnqueueAction(new SetPlayerAPAction(player, player.BaseAP));
        context.EnqueueAction(new DrawCardsAction(player, 3));
      }
    }
    context.EnqueueAction(new StartTurnAction());
  }
}
