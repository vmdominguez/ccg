using Godot;

namespace vmd.ccg.Godot.Works;

[GlobalClass]
[Tool]
public partial class ArtistHandle : Resource {
  public enum ArtistHandleKind {
    Instagram
  }

  [Export] public string? Handle { get; set; }
  [Export] public ArtistHandleKind Kind { get; set; }
}
