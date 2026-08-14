using System.Collections.ObjectModel;

namespace vmd.ccg.Core.Match;

/// <summary>
/// <see cref="Match"/> is the aggregate root for the domain of a single match, meaning access to
/// domain objects should be performed through this class.
/// </summary>
public class Match {
  protected readonly ReadOnlyDictionary<PlayerId, Player> players;
  public IReadOnlyDictionary<PlayerId, Player> Players => players;
  protected readonly ReadOnlyCollection<PlayerId> playerOrder;
  public IReadOnlyCollection<PlayerId> PlayerOrder => playerOrder;
  protected PlayerId currentPlayerId;
  public Player CurrentPlayer => players[currentPlayerId];
  /// <summary>
  /// Indicates whether the match has started.
  /// </summary>
  public bool Started { get; internal set; } = false;
  /// <summary>
  /// The number of turns that each player's max paint will increase automatically.
  /// </summary>
  public int MaxPaintTurns { get; init; } = 12;
  /// <summary>
  /// The current (0-based) turn number.
  /// </summary>
  public int Turn { get; internal set; } = 0;

  public Match(params Player[] players) {
    if (players.Length < 2) {
      throw new ArgumentException($"{nameof(players)} must have length >= 2", nameof(players));
    }
    if (players.Select(p => p.Id).Distinct().Count() != players.Length) {
      throw new ArgumentException($"Players in {nameof(players)} must all have unique Ids");
    }

    this.players = new(players.ToDictionary(p => p.Id));
    playerOrder = [.. players.Select(p => p.Id)];
    currentPlayerId = players[0].Id;
  }
}
