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
  string CommandId,
  int Version,
  byte[] Payload
);

public record MatchSnapshot(
  int Version,
  MatchDto Match,
  IEnumerable<CommandDto> CommandLog
);
