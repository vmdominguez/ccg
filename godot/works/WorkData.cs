using Godot;

namespace vmd.ccg.Godot.Works;

[GlobalClass]
[Tool]
public partial class WorkData : Resource {
  [Export] public Artist[]? Artists { get; set; }
  [Export] public int Year { get; set; }
  [Export] public string? Location { get; set; }
  [Export] public string[] Links { get; set; } = [];
}
