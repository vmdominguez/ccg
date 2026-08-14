using System.Text.Json;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Serialization;

public static class MatchDeserializer {
  private static readonly JsonSerializerOptions options = new() { Converters = { new CommandDtoConverter() } };


  /// <exception cref="InvalidOperationException">
  /// Thrown when <paramref name="json"/> represents a null JSON value.
  /// </exception>
  public static Task<MatchEngine> FromJson(string json, IReadOnlyCardRepository repo, CancellationToken ct = default) {
    var snapshot = JsonSerializer.Deserialize<MatchSnapshot>(json, options)
      ?? throw new InvalidOperationException("JSON deserialized as null value");
    return FromDto(snapshot, repo, ct);
  }

  public static async Task<MatchEngine> FromDto(MatchSnapshot matchSnapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) {
    var match = await FromDto(matchSnapshot.Match, repo, ct);

    var matchEngine = new MatchEngine(match);

    foreach (var command in matchSnapshot.CommandLog) {
      await matchEngine.ExecuteCommand(command.Data);
    }

    return matchEngine;
  }

  public static async Task<Match.Match> FromDto(MatchDto matchDto, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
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
