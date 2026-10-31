using System.Collections.Generic;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Match.Tooltip;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  public TooltipLayer TooltipLayer => GetNode<TooltipLayer>("TooltipLayer");
  public static readonly Vector2 TooltipOffset = new(16, 0);

  private void OnCardHovered(Card card) {
    if (card.CardData is WorkCardData workCardData && workCardData.Work != default) {
      List<Control> content = [new WorkArtistsTooltipContent(workCardData.Work)];
      if (card.HandIndex >= 0
        && Context.PerspectivePlayer.Hand[card.HandIndex].Definition is WorkCardDefinition workCardDefinition) {
        content.Add(WorkValuesTooltipContent.From(workCardDefinition));
      }

      TooltipLayer.ShowTooltip(card.GetGlobalRect(), content, TooltipOffset);
    }
  }

  private void OnWorkFocused(int wallSectionIndex, Work work, Rect2 placementRect) {
    if (work == default || Hand.IsTargeting) {
      return;
    }

    var wallSectionGlobalPosition = Wall[wallSectionIndex].GlobalPosition;
    TooltipLayer.ShowTooltip(
      new Rect2(wallSectionGlobalPosition + placementRect.Position, placementRect.Size),
      [new WorkArtistsTooltipContent(work)],
      TooltipOffset
    );
  }

  private void OnWorkUnfocused(int _) => TooltipLayer.HideTooltip();

  private void OnCardUnhovered(Card _) => TooltipLayer.HideTooltip();
}
