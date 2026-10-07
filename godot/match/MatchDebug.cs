using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Json;

namespace vmd.ccg.Godot.Match;

public static class MatchDebug {
  public static List<WorkCardDefinition> GenerateTestCardDefinitions(int count, bool random = false) {
    List<WorkCardDefinition> cards = [];
    for (int i = 0; i < count; i++) {
      if (random) {
        cards.Add(new WorkCardDefinition(Guid.NewGuid(), $"Card {i}", Random.Shared.Next(1, 4), new WallVector(2, 2)));
      }
      else {
        var cardData = TestCardRepository.GetNextTestCard(i);
        cards.Add(new WorkCardDefinition(Guid.NewGuid(), cardData.Name, cardData.CurrentCost, new WallVector(2, 2)));
      }
    }

    if (!random) {
      cards.Reverse();
    }

    return cards;
  }

  public static IEnumerable<CardInstance> GenerateTestCardInstances(int count, bool random = false)
    => GenerateTestCardDefinitions(count).Select(definition => new CardInstance(definition));

  public static Core.Match.Match CreateMatch(int cardCount = 10, bool randomCards = false)
    => new(
      new WallVector(6, 2),
      new Team(
        "Team 1",
        new Player(0, "player 1", GenerateTestCardDefinitions(cardCount, random: randomCards))
      ),
      new Team(
        "Team 2",
        new Player(1, "player 2", GenerateTestCardDefinitions(cardCount, random: randomCards))
      )
    );

  public static Task<Core.Match.Match> LoadPreviewMatch(CancellationToken token = default) {
    var json = FileAccess.GetFileAsString("res://testdata/match-started.json");
    return JsonMatchSerializer.FromJson(json, new TestCardRepository(), ct: token);
  }

  public static PackedScene LoadDebugWallScene() =>
    GD.Load<PackedScene>("res://match/walls/braga/braga.tscn");
}
