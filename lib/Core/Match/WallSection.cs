using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Match;

public record WorkPlacement(Team Team, Player Player, WorkCardDefinition Work, WallVector Position);

public interface IReadOnlyWallSection {
  public WallVector Size { get; }
  public IReadOnlyList<WorkPlacement> Works { get; }
  public bool CanPlace(WorkCardDefinition work, WallVector position);
}

public class WallSection(WallVector size) : IReadOnlyWallSection {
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
  /// A dictionary which is a map from <see cref="Team"/> to the score delta for that team
  /// as a result of this placement.
  /// </returns>
  /// <exception cref="InvalidOperationException"></exception>
  public Dictionary<Team, int> Place(WorkPlacement placement) {
    if (!CanPlace(placement.Work, placement.Position)) {
      throw new InvalidOperationException($"Cannot place work of size {placement.Work.Size} at {placement.Position}");
    }

    Dictionary<Team, int> scoreChanges = [];
    for (var x = 0; x < placement.Work.Size.X; x++) {
      for (var y = 0; y < placement.Work.Size.Y; y++) {
        var placementLocalPosition = new WallVector(x, y);
        var wallPosition = placement.Position + placementLocalPosition;
        // subtract points for works that are being painted over
        var existingPlacement = _placements[wallPosition.X, wallPosition.Y];
        if (existingPlacement is not null) {
          var existingPlacementLocalPosition = wallPosition - existingPlacement.Position;
          var existingPlacementValue = existingPlacement.Work[existingPlacementLocalPosition];
          if (scoreChanges.TryGetValue(placement.Team, out var existingTeamDelta)) {
            scoreChanges[existingPlacement.Team] = existingTeamDelta - existingPlacementValue;
          }
          else {
            scoreChanges[existingPlacement.Team] = -existingPlacementValue;
          }
        }

        _placements[wallPosition.X, wallPosition.Y] = placement;

        // add points for the new work
        var placementValue = placement.Work[placementLocalPosition];
        if (scoreChanges.TryGetValue(placement.Team, out var delta)) {
          scoreChanges[placement.Team] = delta + placementValue;
        }
        else {
          scoreChanges[placement.Team] = placementValue;
        }
      }
    }

    _works.Add(placement);
    return scoreChanges;
  }
}
