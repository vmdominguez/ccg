using Godot;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestWorkCard : TestCard {
  [Export] public WorkData? WorkData { get; set; }
  public WorkCardData? WorkCardData => CardData as WorkCardData;
}
