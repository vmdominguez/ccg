using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.MessagePack;

namespace vmd.ccg.Match;

public static class MatchDebug {
  static readonly Random rnd = new();

  public static List<TestCardDefinition> GenerateTestCards(int count) {
    List<TestCardDefinition> cards = [];
    for (int i = 0; i < count; i++) {
      cards.Add(new TestCardDefinition(Guid.NewGuid(), $"Card {i}", rnd.Next(1, 4)));
    }
    return cards;
  }

  public static MatchEngine CreateMatchEngine(int cardCount = 10) {
    return new MatchEngine(
      new Core.Match.Match(
        new Core.Match.Player(new PlayerId(0), "player 1", GenerateTestCards(cardCount)),
        new Core.Match.Player(new PlayerId(1), "player 2", GenerateTestCards(cardCount))
      )
    );
  }

  public static Task<MatchEngine> LoadPreviewMatch(CancellationToken token = default) {
    var bytes = FileAccess.GetFileAsBytes("res://testdata/match-started.msgpack");
    return MessagePackMatchEngineSerializer.Deserialize(bytes, new TestCardRepository(), token);
  }
}
