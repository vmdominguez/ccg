using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Match.AI;

public static class AIMatchController {
  public static ICommand GetCommand(IMatchState match) {
    var player = match.CurrentTeam.Players.Values.FirstOrDefault(p => p.Active)
      ?? throw new InvalidOperationException("Can't find an active player");
    // the most basic AI player controller: just end its player's turn
    return new EndTurnCommand(player.Id);
  }
}
