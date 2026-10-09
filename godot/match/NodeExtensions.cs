using System;
using Godot;

namespace vmd.ccg.Godot.Match;

public static class NodeExtensions {
  public static TContext GetContext<TContext>(this Node node) {
    Node current = node.GetParent();
    while (current is not null) {
      if (current is IContextContainer<TContext> container) {
        return container.Context;
      }
      current = current.GetParent();
    }
    return default;
  }

  public static T EnsureNode<T>(this Node parent, string name, Func<T> factory, Action<T> initialize = null) where T : Node {
    var node = parent.GetNodeOrNull<T>(name);
    if (node is null) {
      node = factory();
      node.Owner = null;
      node.Name = name;
      parent.AddChild(node);
      initialize?.Invoke(node);
    }
    return node;
  }

  public static T EnsureControlNode<T>(this Node parent, string name, Func<T> factory, Action<T> initialize = null) where T : Control
    => EnsureNode(parent, name, () => {
      var node = factory();
      node.MouseFilter = Control.MouseFilterEnum.Ignore;
      return node;
    }, initialize);

  public static T EnsureControlNode<T>(this Node parent, string name, Action<T> initialize = null, bool fullRect = true) where T : Control, new()
  => EnsureControlNode(parent, name, () => {
    var node = new T();
    if (fullRect) {
      node.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }
    return node;
  }, initialize);
}
