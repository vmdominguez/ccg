using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record EndPlayerTurnAction(Player Player) : IAction {
  public void Resolve(IResolutionContext context) {
    var playerTeam = context.Match.Teams.SingleOrDefault(t => t.Players.ContainsKey(Player.Id))
      ?? throw new InvalidOperationException($"Player {Player.Name} was not found on any team");
    if (playerTeam != context.Match.CurrentTeam) {
      throw new InvalidOperationException($"Player {Player.Name}'s team ({playerTeam.Name}) is not the current team");
    }
    if (!Player.Active) {
      throw new InvalidOperationException($"Player {Player.Name} is not active");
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
    if (context.Match.CurrentTeam != Team) {
      throw new InvalidOperationException($"Team {Team.Name} is not the current team");
    }

    context.Match.CurrentTeamIndex = (context.Match.CurrentTeamIndex + 1) % context.Match.Teams.Count;
    if (context.Match.CurrentTeamIndex == 0) {
      context.Match.Turn += 1;
    }
    context.PublishEvent(new TeamTurnEndedEvent(Team));

    context.EnqueueAction(new StartTurnAction());
  }
}
