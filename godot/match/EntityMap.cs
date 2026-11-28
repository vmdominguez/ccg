using System.Collections.Generic;

namespace vmd.ccg.Godot.Match;

public record MatchPlayer(string Name);

public record EntityMap(
  IReadOnlyDictionary<int, MatchPlayer> Players
);
