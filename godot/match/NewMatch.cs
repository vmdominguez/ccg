using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Triggers;
using vmd.ccg.Godot.Test;

namespace vmd.ccg.Godot.Match;

// this logic will live in multiple other places once decks, players, etc are customizable...
public static class NewMatch {
  private record CardCount(CardModel Card, int Count) {
    public static implicit operator CardCount((CardModel Card, int Count) tuple) => new(tuple.Card, tuple.Count);
  }

  private static readonly IReadOnlyList<CardCount> _player1Cards = [
    (ModelDb.Cards.Props, 3),
    (ModelDb.Cards.EssexSamurai, 1),
  ];
  private static readonly IReadOnlyList<CardCount> _player2Cards = [
    (ModelDb.Cards.Props, 3),
    (ModelDb.Cards.EssexWildflowers, 1),
  ];
  private static readonly IReadOnlyList<IEnumerable<CardCount>> _allCards = [
    _player1Cards,
    _player2Cards,
  ];

  public static Match Create() {
    var matchEngine = new MatchEngine(
      (6, 2),
      _allCards.Select((c, i) => new Team(i, new Player(i + 1, GetDefinitions(c)))),
      new MatchPointWinCondition(20)
    );

    var allCardModels = _allCards
      .SelectMany(cards => cards.Select(c => c.Card))
      .DistinctBy(c => c.Definition.Id);
    var entityMap = new EntityMap(
      allCardModels.ToDictionary(c => c.Definition.Id, ModelDb.GetCardViewModel),
      matchEngine.Teams.SelectMany(t => t.Players.Values).ToDictionary(p => p.Id, p => new PlayerViewModel($"Player {p.Id}")),
      matchEngine.Teams.ToDictionary(t => t.Id, t => new TeamViewModel($"Team {t.Id}", TestColors.Next(t.Id))),
      allCardModels.Where(c => c.Definition is WorkCardDefinition).ToDictionary(c => c.Definition.Id, ModelDb.GetWorkViewModel)
    );

    var wallScene = GD.Load<PackedScene>("res://match/walls/braga/braga.tscn");

    var matchScene = GD.Load<PackedScene>("res://match/match.tscn");
    var match = matchScene.Instantiate<Match>();
    match.Debug = false;
    match.Context = new(matchEngine.Teams[0].Players.First().Key, wallScene, entityMap);
    match.ConnectMatchEngine(matchEngine);

    return match;
  }


  private static IEnumerable<CardDefinition> GetDefinitions(IEnumerable<CardCount> cards)
    => cards.SelectMany(c => Enumerable.Repeat(c.Card.Definition, c.Count));
}
