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
        var @value = cardData.Get(binding.CardDataProperty);
        badge.Set("value", @value);

        if (!string.IsNullOrEmpty(binding.CardDataBaseProperty)) {
          var baseValue = cardData.Get(binding.CardDataBaseProperty);
          if ((@value.VariantType == Variant.Type.Int || @value.VariantType == Variant.Type.Float)
            && (baseValue.VariantType == Variant.Type.Int || baseValue.VariantType == Variant.Type.Float)) {
            var diff = @value.AsDouble() - baseValue.AsDouble();
            if (diff < 0) {
              badge.Set("value_color", binding.PreferNegativeDifference ? Palette.Positive : Palette.Negative);
            }
            else if (diff > 0) {
              badge.Set("value_color", binding.PreferNegativeDifference ? Palette.Negative : Palette.Positive);
            }
          }
          else {
            GD.PushWarning($"Cannot compare non-numeric variant types");
          }
        }
      }
    }
  }
}
