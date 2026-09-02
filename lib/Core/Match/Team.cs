namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents a team of players in a match.
/// </summary>
public class Team {
  public string Name { get; }
  public IReadOnlyDictionary<int, Player> Players { get; }
  public int Score { get; internal set; } = 0;

  public Team(string name, IEnumerable<Player> players) {
    if (players.Select(p => p.Id).Distinct().Count() != players.Count()) {
      throw new ArgumentException($"Players in {nameof(players)} must all have unique Ids");
    }

    Name = name;
    Players = players.ToDictionary(p => p.Id);
  }

  public Team(string name, params Player[] players) : this(name, (IEnumerable<Player>)players) { }
}
