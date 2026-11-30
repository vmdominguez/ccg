using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Simulation;

public static class MatchEngineExtensions {
  public static void EndCurrentTeamTurn(this MatchEngine matchEngine) {
    var currentTeam = matchEngine.CurrentTeam;
    while (currentTeam.Players.Values.FirstOrDefault(p => p.Active) is { } activePlayer) {
      matchEngine.ExecuteCommand(new EndTurnCommand(activePlayer.Id));
    }
  }
}
