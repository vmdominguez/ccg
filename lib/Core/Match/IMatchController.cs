using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Match;

/// <summary>
/// Defines a "controller" that submits commands for execution against a <see cref="Match"/>
/// on behalf of a specific player.
/// </summary>
public interface IMatchController {
  public event Action<ICommand>? CommandSubmitted;

  public void OnMatchStateChanged(IMatchState match, MatchLogEntry? latestEntry);
}
