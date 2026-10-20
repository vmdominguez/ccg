using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Match.Tooltip;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  public TooltipLayer TooltipLayer => GetNode<TooltipLayer>("TooltipLayer");
  public const float TooltipOffset = 16f;

  private void OnCardHovered(Card card) {
    if (card.CardData is WorkCardData workCardData && workCardData.Work != default) {
      var tooltipPosition = card.GlobalPosition + new global::Godot.Vector2(card.GetGlobalRect().Size.X + TooltipOffset, 0);
      TooltipLayer.ShowTooltip(tooltipPosition, [new WorkTooltipContent(workCardData.Work)]);
    }
  }

  private void OnCardUnhovered(Card _) => TooltipLayer.HideTooltip();
}
