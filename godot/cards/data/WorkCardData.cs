using System;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Cards.Data;

[Tool]
[GlobalClass]
public partial class WorkCardData : CardData {
  [Export] public Vector2I Size { get; set; }

  public static WorkCardData From(CardInstance cardInstance) {
    if (cardInstance.Definition is not WorkCardDefinition workCard) {
      throw new ArgumentException($"{nameof(CardInstance.Definition)} must be of type {nameof(WorkCardDefinition)}", nameof(cardInstance));
    }

    return new() {
      Name = workCard.Name,
      CurrentCost = cardInstance.CurrentCost,
      Size = (Vector2I)workCard.Size.ToGodot(),
    };
  }
}
