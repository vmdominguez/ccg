using Godot;

namespace vmd.ccg.Godot;

[Tool]
[GlobalClass]
public partial class BadgeBinding : Resource {
  [Export] public NodePath Badge { get; set; }
  [Export] public string CardDataProperty { get; set; }
  [Export] public string CardDataBaseProperty { get; set; }
  [Export] public bool PreferNegativeDifference { get; set; }
}
