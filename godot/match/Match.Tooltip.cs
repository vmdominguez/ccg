using System.Collections.Generic;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match.Tooltip;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  public TooltipLayer TooltipLayer => GetNode<TooltipLayer>("TooltipLayer");
  public static readonly Vector2 TooltipOffset = new(16, 0);

  private void OnCardHovered(Card card) {
    if (card.HandIndex >= 0 && PerspectivePlayer is not null
      && PerspectivePlayer.Hand[card.HandIndex].Definition is WorkCardDefinition workCardDefinition) {
      List<Control> content = [];

      if (Context?.EntityMap.Works[workCardDefinition.Id].WorkData is { } workData) {
        content.Add(new WorkArtistsTooltipContent(workData));
      }

      foreach (var keyword in card.Keywords) {
        content.Add(new CardsKeywordTooltipContent(keyword));
      }

      if (content.Count != 0) {
        TooltipLayer.ShowTooltip(card.GetGlobalRect(), content, TooltipOffset);
      }
    }
  }

  private void OnWorkFocused(int wallSectionIndex, Vector2I wallPosition, Rect2 placementRect) {
    if (Hand.IsTargeting || _lastObservedMatchState is null) {
      return;
    }

    var placement = _lastObservedMatchState.Wall[wallSectionIndex][wallPosition.ToWallVector()];
    if (placement is null) {
      GD.PushWarning($"Couldn't find {nameof(WorkPlacement)} on wall at position {wallPosition}");
      return;
    }
    var workData = Context?.EntityMap.Works[placement.Work.Id].WorkData;
    if (workData is null) {
      TooltipLayer.HideTooltip();
      return;
    }

    var wallSectionGlobalPosition = Wall[wallSectionIndex].GlobalPosition;
    TooltipLayer.ShowTooltip(
      new Rect2(wallSectionGlobalPosition + placementRect.Position, placementRect.Size),
      [new WorkArtistsTooltipContent(workData)],
      TooltipOffset
    );
  }

  private void OnWorkUnfocused(int _) => TooltipLayer.HideTooltip();

  private void OnCardUnhovered(Card _) => TooltipLayer.HideTooltip();
}
