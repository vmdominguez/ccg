using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match;

public sealed record MatchLogEntry(ICommand Command, IEnumerable<IEvent> Events);

/// <summary>
/// <see cref="Match"/> is the aggregate root for the domain of a single match, meaning access to
/// domain objects should be performed through this class.
/// </summary>
public class Match {
  public IReadOnlyList<Team> Teams { get; }
  internal int CurrentTeamIndex { get; private set; } = 0;
  public Team CurrentTeam => Teams[CurrentTeamIndex];
  public IReadOnlyDictionary<int, Player> Players { get; }
  private readonly List<WallSection> _wall;
  public IReadOnlyList<WallSection> Wall => _wall;
  /// <summary>
  /// Indicates whether the match has started.
  /// </summary>
  public bool Started { get; internal set; } = false;
  /// <summary>
  /// The current (0-based) turn number.
  /// </summary>
  public int Turn { get; internal set; } = 0;
  private readonly List<MatchLogEntry> _log = [];
  public IReadOnlyList<MatchLogEntry> Log => _log;
  public event EventHandler<MatchLogEntry>? CommandExecuted;

  public Match(IEnumerable<WallVector> wallSectionSizes, IEnumerable<Team> teams) {
    if (teams.Count() < 2) {
      throw new ArgumentException($"{nameof(teams)} must have length >= 2", nameof(teams));
    }
    var playerIds = teams.SelectMany(t => t.Players.Keys);
    if (playerIds.Distinct().Count() != playerIds.Count()) {
      throw new ArgumentException($"Players in {nameof(teams)} must all have unique Ids");
    }

    Teams = [.. teams];
    Players = teams.SelectMany(t => t.Players).ToDictionary(x => x.Key, x => x.Value);
    _wall = [.. wallSectionSizes.Select(size => new WallSection(size))];
  }
  public Match(IEnumerable<WallVector> wallSectionSizes, params Team[] teams) : this(wallSectionSizes, (IEnumerable<Team>)teams) { }
  public Match(WallVector wallSize, IEnumerable<Team> teams) : this([wallSize], teams) { }
  public Match(WallVector wallSize, params Team[] teams) : this([wallSize], teams) { }

  /// <summary>
  /// Executes the given command against the match.
  /// </summary>
  /// <param name="command">The command to execute.</param>
  /// <returns>A <see cref="Task"/> whose result is a <see cref="MatchLogEntry"/> representing
  /// the command execution and match state changes.</returns>
  /// <exception cref="NotSupportedException"></exception>
  /// <exception cref="InvalidOperationException"></exception>
  public MatchLogEntry ExecuteCommand(ICommand command) {
    if (!Started && command is not StartMatchCommand) {
      throw new InvalidOperationException("Match has not been started.");
    }

    var actions = command.ProduceActions(this);
    var events = ActionEngine.Resolve(this, actions);
    var entry = new MatchLogEntry(command, events);

    _log.Add(entry);
    CommandExecuted?.Invoke(this, entry);
    return entry;
  }
}
