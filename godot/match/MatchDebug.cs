using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Core;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Json;
using System.Collections.Generic;

namespace vmd.ccg.Godot.Match;

public static class MatchDebug {
  private static readonly TestCardRepository repo = new(new Dictionary<int, int>() {
    [4] = 1,
  });

  public static Core.Match.Match CreateMatch(int cardCount = 10, bool randomCards = false)
    => new(
      new WallVector(6, 2),
      new Team(
        "Team 1",
        new Player(0, "player 1", TestCardRepository.GenerateTestCardDefinitions(cardCount, reverse: true, random: randomCards))
      ),
      new Team(
        "Team 2",
        new Player(1, "player 2", TestCardRepository.GenerateTestCardDefinitions(cardCount, reverse: true, random: randomCards))
      )
    );

  public static Task<Core.Match.Match> LoadPreviewMatch(CancellationToken token = default) {
    var json = FileAccess.GetFileAsString("res://testdata/match-started.json");
    return JsonMatchSerializer.FromJson(json, repo, ct: token);
  }

  public static PackedScene LoadDebugWallScene() =>
    GD.Load<PackedScene>("res://match/walls/braga/braga.tscn");

  public static Match.MatchSceneContext DebugContext(Core.Match.Match match)
    => new(match, match.Teams[0].Players.Keys.First(), LoadDebugWallScene(), repo);
}
