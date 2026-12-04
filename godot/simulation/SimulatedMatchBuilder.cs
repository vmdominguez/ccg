using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Simulation;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Test;

namespace vmd.ccg.Godot.Simulation;

public record SimulatedMatch(MatchEngine MatchEngine, int PerspectivePlayerId, EntityMap EntityMap) {
  public MatchContext AsMatchContext(PackedScene wallScene) => new(PerspectivePlayerId, wallScene, EntityMap);
}

public class SimulatedMatchBuilder {
  private readonly MatchBuilder _matchBuilder = new();

  public SimulatedMatchBuilder Started() {
    _matchBuilder.Started();
    return this;
  }

  public SimulatedMatchBuilder WithPlayer(Action<PlayerBuilder> build) {
    _matchBuilder.WithPlayer(build);
    return this;
  }

  public SimulatedMatch Build() {
    Dictionary<int, CardData> cards = [];
    Dictionary<int, MatchWork> works = [];
    Dictionary<int, MatchTeam> matchTeams = [];
    Dictionary<int, MatchPlayer> matchPlayers = [];

    var matchEngine = _matchBuilder.Build();

    foreach (var team in matchEngine.Teams) {
      matchTeams[team.Id] = new($"Team {team.Id}", TestColors.Next(team.Id));
      foreach (var player in team.Players.Values) {
        matchPlayers[player.Id] = new($"Player {player.Id}");
      }
    }

    var allCardDefinitions = matchEngine.Teams
      .SelectMany(team => team.Players.Values.SelectMany(p => p.Hand))
      .Select(instance => instance.Definition)
      .DistinctBy(def => def.Id);
    foreach (var cardDefinition in allCardDefinitions) {
      var art = GD.Load<Texture2D>("res://art/img/card-art-placeholder-01.png");
      cards[cardDefinition.Id] = new CardData($"Card {cardDefinition.Id}", art, cardDefinition.BaseCost);
      if (cardDefinition is WorkCardDefinition workCardDefinition) {
        works[cardDefinition.Id] = new MatchWork($"Card {cardDefinition.Id}", art);
      }
    }

    return new(
      matchEngine,
      matchEngine.Teams[0].Players.Keys.First(),
      new(cards, matchPlayers, matchTeams, works)
    );
  }
}
