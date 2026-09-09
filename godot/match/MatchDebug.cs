using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Cards;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.MessagePack;

namespace vmd.ccg.Match;

public static class MatchDebug {
  static readonly Random rnd = new();

  public static List<CardDefinition> GenerateTestCardDefinitions(int count) {
    List<CardDefinition> cards = [];
    for (int i = 0; i < count; i++) {
      cards.Add(new CardDefinition(Guid.NewGuid(), $"Card {i}", rnd.Next(1, 4)));
    }
    return cards;
  }

  public static IEnumerable<CardInstance> GenerateTestCardInstances(int count)
    => GenerateTestCardDefinitions(count).Select(definition => new CardInstance(definition));

  public static Core.Match.Match CreateMatchEngine(int cardCount = 10)
    => new(
      new Team(
        "Team 1",
        new Core.Match.Player(0, "player 1", GenerateTestCardDefinitions(cardCount))
      ),
      new Team(
        "Team 2",
        new Core.Match.Player(1, "player 2", GenerateTestCardDefinitions(cardCount))
      )
    );

  public static Task<Core.Match.Match> LoadPreviewMatch(CancellationToken token = default) {
    var bytes = FileAccess.GetFileAsBytes("res://testdata/match-started.msgpack");
    return MessagePackMatchSerializer.Deserialize(bytes, new TestCardRepository(), token);
  }
}
