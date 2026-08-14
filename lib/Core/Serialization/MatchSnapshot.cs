using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Serialization;

public record PlayerDto(
  int PlayerId,
  string Name,
  IEnumerable<Guid> InitialCards,
  int InitialHealth,
  int NumWalls
);

public record MatchDto(
  IEnumerable<PlayerDto> Players,
  int MaxPaintTurns
);

public record CommandDto(
  string Type,
  ICommand Data
);

public record MatchSnapshot(
  int Version,
  MatchDto Match,
  IEnumerable<CommandDto> CommandLog
);
