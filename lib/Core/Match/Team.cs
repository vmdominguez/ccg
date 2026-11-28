namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents a team of players in a match.
/// </summary>
public class Team {
  public int Id { get; }
  public IReadOnlyDictionary<int, Player> Players { get; }
  public int Score { get; internal set; } = 0;

  public Team(int id, IEnumerable<Player> players) {
    if (players.Select(p => p.Id).Distinct().Count() != players.Count()) {
      throw new ArgumentException($"Players in {nameof(players)} must all have unique Ids");
    }

    Id = id;
    Players = players.ToDictionary(p => p.Id);
  }

  public Team(int id, params Player[] players) : this(id, (IEnumerable<Player>)players) { }
}
