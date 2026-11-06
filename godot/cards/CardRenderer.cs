using Godot;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Cards;

[Tool]
[GlobalClass]
public partial class CardRenderer : Resource {
  // use the palette's first and second colors for valid/invalid
  // TODO: can i do this with a theme?
  private static readonly ColorPalette palette = GD.Load<ColorPalette>("res://palette.tres");
  private static readonly Color PositiveColor = palette.Colors.Length >= 1 ? palette.Colors[0] : Colors.Green;
  private static readonly Color NegativeColor = palette.Colors.Length >= 2 ? palette.Colors[1] : Colors.Red;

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
              badge.Set("value_color", binding.PreferNegativeDifference ? PositiveColor : NegativeColor);
            }
            else if (diff > 0) {
              badge.Set("value_color", binding.PreferNegativeDifference ? NegativeColor : PositiveColor);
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
