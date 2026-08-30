using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match;

public sealed record MatchLogEntry(ICommand Command, IEnumerable<IEvent> Events);

/// <summary>
/// Coordinates controller intent (<see cref="ICommand"/>s) with match rules and state and
/// emits <see cref="IEvent"/>s as match state changes.
/// </summary>
public class MatchEngine(Match match) {
  public Match Match => match;
  protected readonly List<MatchLogEntry> log = [];
  public IReadOnlyList<MatchLogEntry> Log => log;
  public event EventHandler<MatchLogEntry>? CommandExecuted;
  private protected readonly ActionEngine actionEngine = new();

  /// <summary>
  /// Executes the given command against the match.
  /// </summary>
  /// <param name="command">The command to execute.</param>
  /// <returns>A <see cref="Task"/> whose result is a <see cref="MatchLogEntry"/> representing
  /// the command execution and match state changes.</returns>
  /// <exception cref="NotSupportedException"></exception>
  /// <exception cref="InvalidOperationException"></exception>
  public async Task<MatchLogEntry> ExecuteCommand(ICommand command) {
    if (!Match.Started && command is not StartMatchCommand) {
      throw new InvalidOperationException("Match has not been started.");
    }

    var entry = command switch {
      StartMatchCommand cmd => ExecuteCommand(cmd),
      _ => throw new NotSupportedException($"Command type {command.GetType().Name} is not supported."),
    };

    log.Add(entry);
    CommandExecuted?.Invoke(this, entry);
    return entry;
  }

  private MatchLogEntry ExecuteCommand(StartMatchCommand command) {
    if (Match.Started) {
      throw new InvalidOperationException("Match has already started.");
    }

    Match.Started = true;

    List<IAction> actions = [];
    for (var i = 0; i < Match.PlayerOrder.Count; i++) {
      var playerId = Match.PlayerOrder.ElementAt(i);
      var player = Match.Players[playerId];
      // first player draws 3 cards, other players draw 4
      var numCards = i == 0 ? 3 : 4;
      actions.Add(new DrawCardsAction(player, numCards));
    }
    actions.Add(new StartTurnAction());

    return new MatchLogEntry(
      command,
      actionEngine.Resolve(Match, [.. actions])
    );
  }
}
