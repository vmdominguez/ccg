namespace vmd.ccg.Cards;

using Godot;
using vmd.ccg.Core;

/// <summary>
/// <see cref="Resource"/> for rendering cards.
/// </summary>
[GlobalClass]
public partial class CardData : Resource {
  [Export] public string Name { get; set; }
  [Export] public int BaseCost { get; set; }
  public int CurrentCost => BaseCost;

  public static CardData From(ICardDefinition definition) {
    return new CardData() {
      Name = definition.Name,
      BaseCost = definition.BaseCost,
    };
  }
}
