namespace vmd.ccg;

using Godot;
using vmd.ccg.Core;

/// <summary>
/// <see cref="Resource"/> implementation of <see cref="ICardDefinition"/>.
/// </summary>
[GlobalClass]
public partial class CardDefinition : Resource, ICardDefinition {
  [Export]
  public string Name { get; set; }
  [Export]
  public int BaseCost { get; set; }
}
