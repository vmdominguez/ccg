using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Simulation;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Simulation;

public record SimulatedMatchPlayer(Player Player, PlayerViewModel MatchPlayer);

public class MatchPlayerBuilder {
  private readonly PlayerBuilder _playerBuilder = new();

  public MatchPlayerBuilder WithId(int id) {
    _playerBuilder.WithId(id);
    return this;
  }

  public MatchPlayerBuilder WithHand(params CardDefinition[] cards) {
    _playerBuilder.WithHand(cards);
    return this;
  }

  public SimulatedMatchPlayer Build() {
    var player = _playerBuilder.Build();
    return new(player, new("Simulated Player"));
  }
}
