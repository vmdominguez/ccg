using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record EndPlayerTurnAction(Player Player) : IAction {
  public void Resolve(IResolutionContext context) {
    var playerTeam = context.MatchEngine.Teams.SingleOrDefault(t => t.Players.ContainsKey(Player.Id))
      ?? throw new InvalidOperationException($"{nameof(Player)} {Player.Id} was not found on any team");
    if (playerTeam != context.MatchEngine.CurrentTeam) {
      throw new InvalidOperationException($"{nameof(Player)} {Player.Id}'s {nameof(Team)} ({playerTeam.Id}) is not the current team");
    }
    if (!Player.Active) {
      throw new InvalidOperationException($"{nameof(Player)} {Player.Id} is not active");
    }

    Player.Active = false;
    context.PublishEvent(new PlayerTurnEndedEvent(Player));

    if (playerTeam.Players.Values.All(p => !p.Active)) {
      context.EnqueueAction(new EndTeamTurnAction(playerTeam));
    }
  }
}

internal sealed record EndTeamTurnAction(Team Team) : IAction {
  public void Resolve(IResolutionContext context) {
    if (context.MatchEngine.CurrentTeam != Team) {
      throw new InvalidOperationException($"{nameof(Team)} {Team.Id} is not the current team");
    }

    context.MatchEngine.CurrentTeamIndex = (context.MatchEngine.CurrentTeamIndex + 1) % context.MatchEngine.Teams.Count;
    if (context.MatchEngine.CurrentTeamIndex == 0) {
      context.MatchEngine.Turn += 1;
    }
    context.PublishEvent(new TeamTurnEndedEvent(Team));

    context.EnqueueAction(new StartTurnAction());
  }
}
