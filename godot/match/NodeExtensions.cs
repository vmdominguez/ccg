using System;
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

  public static T EnsureNode<T>(this Node parent, string name, Action<T> initialize = null, bool fullRect = true) where T : Control, new() {
    var node = parent.GetNodeOrNull<T>(name);
    if (node is null) {
      node = new T() {
        Owner = null,
        Name = name.ToString(),
        MouseFilter = Control.MouseFilterEnum.Ignore,
      };
      if (fullRect) {
        node.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
      }
      parent.AddChild(node);
      initialize?.Invoke(node);
    }
    return node;
  }
}
