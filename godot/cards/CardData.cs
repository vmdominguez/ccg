namespace vmd.ccg.Cards;

using Godot;
using vmd.ccg.Core.Match;

/// <summary>
/// <see cref="Resource"/> for rendering cards.
/// </summary>
[Tool]
[GlobalClass]
public partial class CardData : Resource {
  [Export] public string Name { get; set; }
  [Export] public int CurrentCost { get; set; }

  public static CardData From(CardInstance cardInstance) {
    return new CardData() {
      Name = cardInstance.Definition.Name,
      CurrentCost = cardInstance.CurrentCost,
    };
  }
}
