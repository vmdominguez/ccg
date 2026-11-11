using Godot;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestCardArray : Resource {
  [Export] public global::Godot.Collections.Array<TestCard>? Items { get; set; }
}
