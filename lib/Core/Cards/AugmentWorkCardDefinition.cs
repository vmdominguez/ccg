using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Cards;

public record AugmentedWork(AugmentWorkCardDefinition Definition, IWork Original, WallVector Offset) : IWork {
  public int Id => Definition.Id;
  public WallVector Size => Definition.Size;
  public int this[WallVector position] => Original[Offset + position] + 1;
}

/// <summary>
/// A <see cref="CardDefinition"/> that places a work "on top of" an existing work in order to enhance its value.
/// </summary>
public record AugmentWorkCardDefinition(int Id, int BaseCost, WallVector Size) : WorkCardDefinition(Id, BaseCost, Size) {
  public override bool CanPlay(IMatchState matchState, Player player, PlayWorkCardArgs args) {
    var wallSection = matchState.Wall[args.WallSectionIndex];
    if (!wallSection.CanPlace(Size, args.Position)) {
      // doesn't fit
      return false;
    }

    var team = matchState.PlayerTeams[player];
    var originalPlacement = wallSection[args.Position];
    if (originalPlacement is null || originalPlacement.TeamId != team.Id) {
      // no existing placement belonging to the same team at that position
      return false;
    }

    // make sure that the new work will cover only this work
    for (var x = 0; x < Size.X; x++) {
      for (var y = 0; y < Size.Y; y++) {
        if (wallSection[(x, y)] != originalPlacement) {
          return false;
        }
      }
    }

    return true;
  }

  internal override IWork WorkForPlay(IMatchState matchState, PlayWorkCardArgs args) {
    var originalPlacement = matchState.Wall[args.WallSectionIndex][args.Position]
      ?? throw new InvalidOperationException($"Cannot place {nameof(AugmentedWork)} at ({args.WallSectionIndex}, {args.Position}) as no existing work was found there");
    return new AugmentedWork(this, originalPlacement.Work, args.Position - originalPlacement.Position);
  }
}
