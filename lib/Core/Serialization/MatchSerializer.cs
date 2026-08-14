using System.Text.Json;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Serialization;

public static class MatchSerializer {
  public static MatchSnapshot ToDto(MatchEngine matchEngine) => new(
    1,
    ToDto(matchEngine.Match),
    [.. matchEngine.Log.Select(ToDto)]
  );

  public static string ToJson(MatchEngine matchEngine) {
    var dto = ToDto(matchEngine);
    return JsonSerializer.Serialize(dto);
  }

  public static MatchDto ToDto(Match.Match match) => new(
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

  public static CommandDto ToDto(MatchLogEntry entry) => new(
    entry.Command.GetType().FullName ?? entry.Command.GetType().Name,
    entry.Command
  );
}
