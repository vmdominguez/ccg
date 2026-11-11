using Godot;

namespace vmd.ccg.Godot.Works;

[GlobalClass]
[Tool]
public partial class Artist : Resource {
  [Export] public string? Name { get; set; }
  [Export] public ArtistHandle[]? Handles { get; set; }
}
