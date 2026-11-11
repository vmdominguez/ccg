using Godot;

namespace vmd.ccg.Godot.Match.Walls;

[Tool]
[GlobalClass]
public partial class WallAnimationSetting : Resource {
  [Export] public bool Visibility { get; set; }
  [Export] public global::Godot.Collections.Dictionary<string, Variant>? ShaderParameters { get; set; }
}
