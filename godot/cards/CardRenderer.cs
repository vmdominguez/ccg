using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Cards;

[Tool]
[GlobalClass]
public partial class CardRenderer : Resource {
  [Export] public NodePath Face { get; set; }
  [Export] public BadgeBinding[] BadgeBindings { get; set; }

  public virtual void UpdateCardControls(Node card, CardData cardData) {
    if (cardData is null) {
      return;
    }

    var face = card.GetNodeOrNull<Control>(Face);
    face?.Set("card_data", cardData);

    if (BadgeBindings is not null) {
      foreach (var binding in BadgeBindings) {
        var badge = card.GetNode(binding.Badge);
        badge.Set("value", cardData.Get(binding.CardDataProperty));
      }
    }
  }
}
