using System.Collections;

namespace vmd.ccg.Core.Serialization;

public record PlayerSnapshot(
  int PlayerId,
  string Name,
  IEnumerable<Guid> InitialCards,
  int BaseAP
);

public record TeamSnapshot(
  string Name,
  IEnumerable<PlayerSnapshot> Players
);

public record CommandSnapshot(
  string CommandId,
  IDictionary Payload
);

public record MatchSnapshot(
  int Version,
  IEnumerable<WallVector> WallSectionSizes,
  IEnumerable<TeamSnapshot> Teams,
  IEnumerable<CommandSnapshot> CommandLog
);
