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

public class SimulatedMatchBuilder : MatchBuilder<SimulatedMatchBuilder> {
  private static readonly string[] AugmentedCardDefinitionKeywords = ["Added Art"];

  public new SimulatedMatch Build() {
    Dictionary<int, CardViewModel> cards = [];
    Dictionary<int, WorkViewModel> works = [];
    Dictionary<int, TeamViewModel> matchTeams = [];
    Dictionary<int, PlayerViewModel> matchPlayers = [];

    var matchEngine = base.Build();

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
      var art = CardArtPlaceholder.Next(cardDefinition.Id);
      cards[cardDefinition.Id] = cardDefinition switch {
        WorkCardDefinition workCardDefinition => new WorkCardViewModel($"Card {cardDefinition.Id}", art, cardDefinition.BaseCost, workCardDefinition.Size.ToGodotI(), workCardDefinition is AugmentWorkCardDefinition ? AugmentedCardDefinitionKeywords : null),
        _ => new CardViewModel($"Card {cardDefinition.Id}", art, cardDefinition.BaseCost),
      };
      if (cardDefinition is WorkCardDefinition) {
        works[cardDefinition.Id] = new WorkViewModel($"Card {cardDefinition.Id}", art);
      }
    }
    // make sure all works have MatchWorks mapped
    foreach (var placement in matchEngine.Wall.SelectMany(section => section.Works)) {
      if (!works.ContainsKey(placement.Work.Id)) {
        works[placement.Work.Id] = new WorkViewModel($"Placed Work ${placement.Work.Id}", TestColors.NextImage(placement.Work.Id, new(1, 1)));
      }
    }

    return new(
      matchEngine,
      matchEngine.Teams[0].Players.Keys.First(),
      new(cards, matchPlayers, matchTeams, works)
    );
  }
}
