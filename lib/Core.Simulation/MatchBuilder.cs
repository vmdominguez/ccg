using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Simulation;

public record SimulatedWork(int Id, WallVector Size) : IWork {
  public int this[WallVector position] => 1;
}
public record SimulatedWorkPlacement(int PlayerId, WallVector Size, WallVector Position, int WallSectionIndex = 0) {
  public SimulatedWork AsWork(int id) => new(id, Size);
}

public class MatchBuilder<TBuilder> where TBuilder : MatchBuilder<TBuilder> {
  protected TBuilder Self => (TBuilder)this;
  private List<WallVector> _wallSizes = [(1, 1)];
  private bool _started;
  private readonly List<PlayerBuilder> _players = [];
  private List<SimulatedWorkPlacement> _placements = [];

  public TBuilder WithWallSizes(params WallVector[] sizes) {
    _wallSizes = [.. sizes];
    return Self;
  }

  public TBuilder Started() {
    _started = true;
    return Self;
  }

  public TBuilder WithPlayer(Action<PlayerBuilder> buildPlayer) {
    var playerBuilder = new PlayerBuilder();
    _players.Add(playerBuilder);
    buildPlayer(playerBuilder);
    return Self;
  }

  public TBuilder WithPlacements(params SimulatedWorkPlacement[] placements) {
    _placements = [.. placements];
    return Self;
  }

  private IEnumerable<Team> BuildTeams() => Enumerable.Range(0, Math.Max(2, _players.Count))
    .Select(i => new Team(i, i < _players.Count ?
      _players[i].Build()
      :
      new PlayerBuilder().WithId(i).Build())
    );

  public MatchEngine Build() {
    var matchEngine = new MatchEngine(
      _wallSizes,
      BuildTeams()
    );

    foreach (var (index, simPlacement) in _placements.Index()) {
      var player = matchEngine.Players[simPlacement.PlayerId];
      var team = matchEngine.PlayerTeams[player];
      var placement = new WorkPlacement(team.Id, simPlacement.PlayerId, simPlacement.AsWork(index), simPlacement.Position);
      matchEngine.Wall[simPlacement.WallSectionIndex].Place(placement);
      matchEngine.Triggers.Add(new WorkPlacementTrigger(simPlacement.WallSectionIndex, placement));
    }

    if (_started) {
      foreach (var (_, player) in matchEngine.CurrentTeam.Players) {
        player.Active = true;
      }
      matchEngine.Started = true;
    }

    return matchEngine;
  }
}

public class MatchBuilder : MatchBuilder<MatchBuilder> { }
