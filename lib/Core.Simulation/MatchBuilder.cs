using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Simulation;

public class MatchBuilder {
  private WallVector _wallSize = (1, 1);
  private bool _started;
  private List<PlayerBuilder> _players = [];

  public MatchBuilder WithWallSize(WallVector size) {
    _wallSize = size;
    return this;
  }

  public MatchBuilder Started() {
    _started = true;
    return this;
  }

  public MatchBuilder WithPlayer(Action<PlayerBuilder> buildPlayer) {
    var playerBuilder = new PlayerBuilder();
    _players.Add(playerBuilder);
    buildPlayer(playerBuilder);
    return this;
  }

  private IEnumerable<Team> BuildTeams() => Enumerable.Range(0, Math.Max(2, _players.Count))
    .Select(i => new Team(i, i < _players.Count ?
      _players[i].Build()
      :
      new PlayerBuilder().WithId(i).Build())
    );

  public MatchEngine Build() {
    var matchEngine = new MatchEngine(
      _wallSize,
      BuildTeams()
    );

    if (_started) {
      foreach (var (_, player) in matchEngine.CurrentTeam.Players) {
        player.Active = true;
      }
      matchEngine.Started = true;
    }

    return matchEngine;
  }
}
