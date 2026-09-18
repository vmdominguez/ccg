using Godot;
using Godot.Collections;

namespace vmd.ccg.Godot.Cards;

[Tool]
public partial class CardHitbox : Control {
  [Export] private Card Card { get; set; }

  public override Variant _GetDragData(Vector2 atPosition) {
    if (Card is null) {
      GD.PushWarning($"No {nameof(Card)} in _GetDragData");
      return default;
    }

    var p = new ColorRect() {
      Color = Colors.Aquamarine,
      Size = new Vector2(20, 20),
    };
    SetDragPreview(p);

    Card.EmitSignal(Card.SignalName.DragStarted, Card);

    return new Dictionary() {
      {"card_index", Card.HandIndex},
    };
  }
}
