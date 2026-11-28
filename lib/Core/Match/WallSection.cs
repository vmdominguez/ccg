using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match;

public record WorkPlacement(int TeamId, int PlayerId, WorkCardDefinition Work, WallVector Position);

public class WallSection(WallVector size) {
  private readonly WorkPlacement[,] _placements = new WorkPlacement[size.X, size.Y];
  public WallVector Size => size;
  private readonly List<WorkPlacement> _works = [];
  public IReadOnlyList<WorkPlacement> Works => _works;
  public IEnumerable<WallVector> Positions
    => Enumerable.Range(0, Size.X).SelectMany(x => Enumerable.Range(0, Size.Y).Select(y => new WallVector(x, y)));

  public WorkPlacement this[WallVector position] => _placements[position.X, position.Y];

  public bool CanPlace(WorkCardDefinition work, WallVector position)
    => (position + work.Size) <= Size;

  public int CoveredValues(Team team, WorkCardDefinition work, WallVector position) {
    int coveredValues = 0;

    for (var x = 0; x < work.Size.X; x++) {
      for (var y = 0; y < work.Size.Y; y++) {
        var placementLocalPosition = new WallVector(x, y);
        var wallPosition = position + placementLocalPosition;
        var existingPlacement = _placements[wallPosition.X, wallPosition.Y];
        if (existingPlacement is not null && existingPlacement.TeamId != team.Id) {
          var existingPlacementLocalPosition = wallPosition - existingPlacement.Position;
          coveredValues += existingPlacement.Work[existingPlacementLocalPosition];
        }
      }
    }

    return coveredValues;
  }

  /// <summary>
  /// Places the work on the wall.
  /// </summary>
  /// <param name="placement"></param>
  /// <exception cref="InvalidOperationException"></exception>
  internal void Place(WorkPlacement placement) {
    if (!CanPlace(placement.Work, placement.Position)) {
      throw new InvalidOperationException($"Cannot place work of size {placement.Work.Size} at {placement.Position}");
    }

    for (var x = 0; x < placement.Work.Size.X; x++) {
      for (var y = 0; y < placement.Work.Size.Y; y++) {
        var placementLocalPosition = new WallVector(x, y);
        var wallPosition = placement.Position + placementLocalPosition;
        _placements[wallPosition.X, wallPosition.Y] = placement;
      }
    }

    _works.Add(placement);
  }

  public HashSet<WallVector> GetVisiblePositions(WorkPlacement placement) {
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
