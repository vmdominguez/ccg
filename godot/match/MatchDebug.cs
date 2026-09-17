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
using vmd.ccg.Core.Serialization.MessagePack;

namespace vmd.ccg.Godot.Match;

public static class MatchDebug {
  public static List<WorkCardDefinition> GenerateTestCardDefinitions(int count) {
    List<WorkCardDefinition> cards = [];
    for (int i = 0; i < count; i++) {
      cards.Add(new WorkCardDefinition(Guid.NewGuid(), $"Card {i}", Random.Shared.Next(1, 4), new WallVector(1, 1)));
    }
    return cards;
  }

  public static IEnumerable<CardInstance> GenerateTestCardInstances(int count)
    => GenerateTestCardDefinitions(count).Select(definition => new CardInstance(definition));

  public static Core.Match.Match CreateMatch(int cardCount = 10)
    => new(
      new WallVector(5, 5),
      new Team(
        "Team 1",
        new Player(0, "player 1", GenerateTestCardDefinitions(cardCount))
      ),
      new Team(
        "Team 2",
        new Player(1, "player 2", GenerateTestCardDefinitions(cardCount))
      )
    );

  public static Task<Core.Match.Match> LoadPreviewMatch(CancellationToken token = default) {
    var bytes = FileAccess.GetFileAsBytes("res://testdata/match-started.msgpack");
    return MessagePackMatchSerializer.Deserialize(bytes, new TestCardRepository(), token);
  }

  public static PackedScene LoadDebugWallScene() =>
    GD.Load<PackedScene>("res://match/walls/braga/braga.tscn");
}
