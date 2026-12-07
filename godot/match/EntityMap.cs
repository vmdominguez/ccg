using System.Collections.Generic;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match;

public record PlayerViewModel(string Name);
public record TeamViewModel(string Name, Color Color);
public record WorkViewModel(string Name, Texture2D Art, WorkData? WorkData = null);

/// <summary>
/// Data structure for mapping between domain entities and their view models, based on id.
/// </summary>
public record EntityMap(
  IReadOnlyDictionary<int, CardViewModel> Cards,
  IReadOnlyDictionary<int, PlayerViewModel> Players,
  IReadOnlyDictionary<int, TeamViewModel> Teams,
  IReadOnlyDictionary<int, WorkViewModel> Works
);
