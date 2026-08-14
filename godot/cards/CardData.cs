namespace vmd.ccg.Cards;

using Godot;

/// <summary>
/// <see cref="Resource"/> for rendering cards.
/// </summary>
[GlobalClass]
public partial class CardData : Resource {
  [Export]
  public string Name { get; set; }
  [Export]
  public int BaseCost { get; set; }
}
