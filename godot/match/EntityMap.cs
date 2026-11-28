using System.Collections.Generic;
using Godot;

namespace vmd.ccg.Godot.Match;

public record MatchPlayer(string Name);
public record MatchTeam(string Name, Color Color);

public record EntityMap(
  IReadOnlyDictionary<int, MatchPlayer> Players,
  IReadOnlyDictionary<int, MatchTeam> Teams
);
