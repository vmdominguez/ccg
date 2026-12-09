using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record StartTurnAction : IAction {
  public void Resolve(IResolutionContext context) {
    context.PublishEvent(new TurnStartedEvent(context.MatchEngine.CurrentTeam));
    foreach (var player in context.MatchEngine.CurrentTeam.Players.Values) {
      player.Active = true;
      // on the first turn, the first team does _not_ draw a card
      if (context.MatchEngine.Turn != 0 || context.MatchEngine.CurrentTeamIndex != 0) {
        context.EnqueueAction(new DrawCardsAction(player, 1));
      }

      int ap = player.StartAP;
      int? startAP = null;
      if (context.MatchEngine.Turn != 0 && player.StartAP < player.MaxStartAP) {
        ap = player.StartAP + 1;
        startAP = ap;
      }

      context.EnqueueAction(new SetPlayerAPAction(player, ap, startAP));
    }
  }
}
