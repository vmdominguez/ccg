namespace vmd.ccg.Core.Serialization;

using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Commands;

/// <summary>
/// Converts between <see cref="MatchEngine"/> and <see cref="MatchSnapshot"/>.
/// </summary>
public static class MatchSnapshotConverter {
  public static MatchSnapshot ToDto(MatchEngine matchEngine, CommandConverter commandConverter) => new(
    1,
    ToDto(matchEngine.Match),
    [.. matchEngine.Log.Select(x => ToDto(x, commandConverter))]
  );

  public static MatchDto ToDto(Match match) => new(
      match.PlayerOrder.Select(playerId => ToDto(match.Players[playerId])),
      match.MaxPaintTurns
    );

  public static PlayerDto ToDto(Player player) => new(
      player.Id.Value,
      player.Name,
      player.InitialCards,
      player.InitialHealth,
      player.Walls.Count
    );

  public static CommandDto ToDto(MatchLogEntry entry, CommandConverter commandConverter) => commandConverter.ToDto(entry.Command);

  public static async Task<MatchEngine> FromDto(
    MatchSnapshot matchSnapshot,
    IReadOnlyCardRepository repo,
    CommandConverter commandConverter,
    CancellationToken ct = default
  ) {
    var match = await FromDto(matchSnapshot.Match, repo, ct);

    var matchEngine = new MatchEngine(match);

    foreach (var commandDto in matchSnapshot.CommandLog) {
      var command = commandConverter.FromDto(commandDto);
      await matchEngine.ExecuteCommand(command);
    }

    return matchEngine;
  }

  public static async Task<Match> FromDto(MatchDto matchDto, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
    await Task.WhenAll(matchDto.Players.Select(p => FromDto(p, repo, ct)))
  ) { MaxPaintTurns = matchDto.MaxPaintTurns };

  public static async Task<Player> FromDto(PlayerDto playerDto, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
    new PlayerId(playerDto.PlayerId),
    playerDto.Name,
    await Task.WhenAll(playerDto.InitialCards.Select(async id => {
      try {
        return await repo.Get(id, ct);
      }
      catch (KeyNotFoundException ex) {
        throw new InvalidOperationException($"Card definition for id {id} was not found.", ex);
      }
    })),
    playerDto.InitialHealth
  );
}
