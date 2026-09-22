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

  public static T EnsureNode<T>(this Node parent, string name, Func<T> factory, Action<T> initialize = null) where T : Control {
    var node = parent.GetNodeOrNull<T>(name);
    if (node is null) {
      node = factory();
      node.Owner = null;
      node.Name = name;
      node.MouseFilter = Control.MouseFilterEnum.Ignore;
      parent.AddChild(node);
      initialize?.Invoke(node);
    }
    return node;

  }

  public static T EnsureNode<T>(this Node parent, string name, Action<T> initialize = null, bool fullRect = true) where T : Control, new()
  => EnsureNode<T>(parent, name, () => {
    var node = new T();
    if (fullRect) {
      node.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }
    return node;
  }, initialize);
}
