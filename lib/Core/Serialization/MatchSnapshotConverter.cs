namespace vmd.ccg.Core.Serialization;

using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Commands;

/// <summary>
/// Converts between <see cref="MatchEngine"/> and <see cref="MatchSnapshot"/>.
/// </summary>
public static class MatchSnapshotConverter {
  public static MatchSnapshot ToSnapshot(Match match, CommandConverter commandConverter) => new(
    1,
    match.Teams.Select(ToSnapshot),
    match.Log.Select(x => ToSnapshot(x, commandConverter))
  );

  public static TeamSnapshot ToSnapshot(Team team) => new(
      team.Name,
      team.Players.Values.Select(ToSnapshot)
    );

  public static PlayerSnapshot ToSnapshot(Player player) => new(
      player.Id,
      player.Name,
      player.InitialCardIds,
      player.BaseAP
    );

  public static CommandSnapshot ToSnapshot(MatchLogEntry entry, CommandConverter commandConverter)
    => commandConverter.ToSnapshot(entry.Command);

  public static async Task<Match> FromSnapshot(
    MatchSnapshot matchSnapshot,
    IReadOnlyCardRepository repo,
    CommandConverter commandConverter,
    CancellationToken ct = default
  ) {
    var match = await FromSnapshot(matchSnapshot, repo, ct);

    foreach (var commandDto in matchSnapshot.CommandLog) {
      var command = commandConverter.FromSnapshot(commandDto);
      await match.ExecuteCommand(command);
    }

    return match;
  }

  public static async Task<Match> FromSnapshot(MatchSnapshot matchSmapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
    await Task.WhenAll(matchSmapshot.Teams.Select(p => FromSnapshot(p, repo, ct)))
  );

  public static async Task<Team> FromSnapshot(TeamSnapshot teamSnapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
    teamSnapshot.Name,
    await Task.WhenAll(teamSnapshot.Players.Select(p => FromSnapshot(p, repo, ct)))
  );

  public static async Task<Player> FromSnapshot(PlayerSnapshot playerSnapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
      playerSnapshot.PlayerId,
      playerSnapshot.Name,
      await Task.WhenAll(playerSnapshot.InitialCards.Select(async id => {
        try {
          return await repo.Get(id, ct);
        }
        catch (KeyNotFoundException ex) {
          throw new InvalidOperationException($"Card definition for id {id} was not found.", ex);
        }
      })),
      playerSnapshot.BaseAP
  );
}
