using Godot;

namespace vmd.ccg.Godot.Match;

public static class NodeExtensions {
  public static Match.MatchContext GetMatchContext(this Node node) {
    Node current = node.GetParent();
    while (current is not null) {
      if (current is Match match) {
        return match.Context;
      }
      current = current.GetParent();
    }
    return null;
  }
}
