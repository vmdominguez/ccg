using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match;

public record WorkPlacement(Team Team, Player Player, WorkCardDefinition Work, WallVector Position);

public class WallSection(WallVector size) {
  private readonly WorkPlacement[,] _placements = new WorkPlacement[size.X, size.Y];
  public WallVector Size => size;
  private readonly List<WorkPlacement> _works = [];
  public IReadOnlyList<WorkPlacement> Works => _works;

  public bool CanPlace(WorkCardDefinition work, WallVector position)
    => (position + work.Size) <= Size;

  /// <summary>
  /// Places the work on the wall.
  /// </summary>
  /// <param name="placement"></param>
  /// <returns>
  /// A <see cref="HashSet" /> that indicates which <see cref="WorkPlacement"/>s were completely hidden by
  /// <paramref name="placement"/>, if any.
  /// </returns>
  /// <exception cref="InvalidOperationException"></exception>
  internal HashSet<WorkPlacement> Place(WorkPlacement placement) {
    if (!CanPlace(placement.Work, placement.Position)) {
      throw new InvalidOperationException($"Cannot place work of size {placement.Work.Size} at {placement.Position}");
    }

    HashSet<WorkPlacement> coveredPlacements = [];
    for (var x = 0; x < placement.Work.Size.X; x++) {
      for (var y = 0; y < placement.Work.Size.Y; y++) {
        var placementLocalPosition = new WallVector(x, y);
        var wallPosition = placement.Position + placementLocalPosition;
        // subtract points for works that are being painted over
        var existingPlacement = _placements[wallPosition.X, wallPosition.Y];
        if (existingPlacement is not null) {
          coveredPlacements.Add(existingPlacement);
        }

        _placements[wallPosition.X, wallPosition.Y] = placement;
      }
    }

    _works.Add(placement);

    return [.. coveredPlacements.Where(p => GetVisiblePositions(p).Count == 0)];
  }

  internal HashSet<WallVector> GetVisiblePositions(WorkPlacement placement) {
    if (!Works.Contains(placement)) {
      throw new ArgumentOutOfRangeException(nameof(placement), $"{nameof(placement)} is not a placement in this {nameof(WallSection)}");
    }

    HashSet<WallVector> visibleCells = [];
    var placementEndPosition = placement.Position + placement.Work.Size;
    for (var x = 0; x < placement.Work.Size.X; x++) {
      for (var y = 0; y < placement.Work.Size.Y; y++) {
        var workLocalPosition = new WallVector(x, y);
        var wallSectionPosition = placement.Position + workLocalPosition;

        if (_placements[wallSectionPosition.X, wallSectionPosition.Y] == placement) {
          visibleCells.Add(workLocalPosition);
        }
      }
    }

    return visibleCells;
  }
}
