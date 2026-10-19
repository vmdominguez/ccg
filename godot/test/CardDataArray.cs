using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class CardDataArray : Resource {
  [Export] public global::Godot.Collections.Array<CardData> Items { get; set; }
}
