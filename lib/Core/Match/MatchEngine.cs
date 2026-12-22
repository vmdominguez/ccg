using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Match;

public sealed record MatchLogEntry(ICommand Command, IEnumerable<IEvent> Events);

public interface IMatchState {
  public IReadOnlyList<Team> Teams { get; }
  public Team CurrentTeam { get; }
  public IReadOnlyDictionary<int, Player> Players { get; }
  public IReadOnlyDictionary<Player, Team> PlayerTeams { get; }
  public IReadOnlyList<WallSection> Wall { get; }
  public IEnumerable<WinCondition> WinConditions { get; }
  internal IReadOnlyList<InitialTrigger> InitialTriggers { get; }
  public bool Started { get; }
  public bool Completed { get; }
  public int Turn { get; }
  public IReadOnlyList<MatchLogEntry> Log { get; }
}

/// <summary>
/// <see cref="MatchEngine"/> is the aggregate root for the domain of a single match, meaning access to
/// domain objects should be performed through this class.
/// </summary>
public class MatchEngine : IMatchState {
  public IReadOnlyList<Team> Teams { get; }
  internal int CurrentTeamIndex { get; set; } = 0;
  public Team CurrentTeam => Teams[CurrentTeamIndex];
  public IReadOnlyDictionary<int, Player> Players => Teams.SelectMany(t => t.Players).ToDictionary(x => x.Key, x => x.Value);
  public IReadOnlyDictionary<Player, Team> PlayerTeams => Players.Values.ToDictionary(p => p, p => Teams.First(t => t.Players.ContainsKey(p.Id)));
  private readonly List<WallSection> _wall;
  public IReadOnlyList<WallSection> Wall => _wall;
  internal List<ITrigger> Triggers { get; }
  public IEnumerable<WinCondition> WinConditions => Triggers.OfType<WinCondition>();
  internal IReadOnlyList<InitialTrigger> InitialTriggers;
  IReadOnlyList<InitialTrigger> IMatchState.InitialTriggers => InitialTriggers;
  /// <summary>
  /// Indicates whether the match has started.
  /// </summary>
  public bool Started { get; internal set; } = false;
  /// <summary>
  /// Indicates whether the match has completed.
  /// </summary>
  public bool Completed { get; internal set; } = false;
  /// <summary>
  /// The current (0-based) turn number.
  /// </summary>
  public int Turn { get; internal set; } = 0;
  private readonly List<MatchLogEntry> _log = [];
  public IReadOnlyList<MatchLogEntry> Log => _log;
  public event EventHandler<IMatchState, MatchLogEntry>? CommandExecuted;

  public MatchEngine(
    IEnumerable<WallVector> wallSectionSizes,
    IEnumerable<Team> teams,
    params InitialTrigger[] triggers
  ) {
    if (teams.Count() < 2) {
      throw new ArgumentException($"{nameof(teams)} must have length >= 2", nameof(teams));
    }
    var playerIds = teams.SelectMany(t => t.Players.Keys);
    if (playerIds.Distinct().Count() != playerIds.Count()) {
      throw new ArgumentException($"Players in {nameof(teams)} must all have unique Ids");
    }

    Teams = [.. teams];
    _wall = [.. wallSectionSizes.Select(size => new WallSection(size))];
    InitialTriggers = triggers is null ? [] : [.. triggers];
    Triggers = [.. InitialTriggers];
  }
  public MatchEngine(WallVector wallSize, IEnumerable<Team> teams, params InitialTrigger[] triggers) : this([wallSize], teams, triggers) { }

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
    if (Completed) {
      throw new InvalidOperationException("Match has been completed.");
    }

    var actions = command.ProduceActions(this);
    var events = ActionEngine.Resolve(this, actions);
    var entry = new MatchLogEntry(command, events);

    _log.Add(entry);
    CommandExecuted?.Invoke(this, entry);
    return entry;
  }
}
