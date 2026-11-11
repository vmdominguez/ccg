using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestCard : Resource {
  [Export] public CardData? CardData { get; set; }
}
