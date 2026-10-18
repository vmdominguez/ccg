using Godot;

namespace vmd.ccg.Godot.Cards.Data;

[Tool]
[GlobalClass]
public partial class WorkCardData : CardData {
  [Export] public Vector2I Size { get; set; }
}
