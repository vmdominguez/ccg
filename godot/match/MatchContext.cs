using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Match;


public record MatchContext(Core.Match.Match Match, int PerspectivePlayerId) {
  public Player PerspectivePlayer = Match.Players[PerspectivePlayerId];
}
