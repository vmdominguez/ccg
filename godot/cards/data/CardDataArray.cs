using Godot;

namespace vmd.ccg.Godot.Cards.Data;

[GlobalClass]
[Tool]
public partial class CardDataArray : Resource {
  [Export] public global::Godot.Collections.Array<CardData> Items { get; set; }
}
