using System.Collections.Generic;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match;

public record MatchPlayer(string Name);
public record MatchTeam(string Name, Color Color);
public record MatchWork(string Name, Texture2D Art, WorkData? WorkData = null);

public record EntityMap(
  IReadOnlyDictionary<int, CardData> Cards,
  IReadOnlyDictionary<int, MatchPlayer> Players,
  IReadOnlyDictionary<int, MatchTeam> Teams,
  IReadOnlyDictionary<int, MatchWork> Works
);
