using System.Collections.Generic;
using Godot;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Match;


public record MatchContext(Core.Match.Match Match, int PerspectivePlayerId, IReadOnlyDictionary<Team, Color> TeamColors) {
  public Player PerspectivePlayer => Match.Players[PerspectivePlayerId];
}
