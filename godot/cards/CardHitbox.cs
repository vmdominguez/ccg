using Godot;
using Godot.Collections;

namespace vmd.ccg.Godot.Cards;

[Tool]
public partial class CardHitbox : Control {
  private Card Card => GetParentOrNull<Card>();

  public override Variant _GetDragData(Vector2 atPosition) {
    if (Card is null) {
      GD.PushWarning($"No {nameof(Card)} in _GetDragData");
      return default;
    }

    Card.EmitSignal(Card.SignalName.DragStarted, Card);

    return new Dictionary() {
      {"card_index", Card.HandIndex},
    };
  }
}
