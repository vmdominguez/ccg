using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.AI;

public class AIPlayerController(int playerId) : IMatchController {
  public event Action<ICommand>? CommandSubmitted;

  public void OnMatchStateChanged(IMatchState match, MatchLogEntry? entry) {
    // submit the command if the player's turn just started
    if (entry?.Events.OfType<TurnStartedEvent>().FirstOrDefault() is { } turnStartedEvent
      && turnStartedEvent.Team == match.PlayerTeams[match.Players[playerId]]
      && match.Players[playerId].Active) {
      // the most basic AI player controller: just end its player's turn
      CommandSubmitted?.Invoke(new EndTurnCommand(playerId));
    }
  }
}
