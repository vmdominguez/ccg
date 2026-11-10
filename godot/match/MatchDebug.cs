using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Json;
using System.Collections.Generic;
using System.Linq;

namespace vmd.ccg.Godot.Match;

public static class MatchDebug {
  private static readonly TestCardRepository repo = new(
    cardBaseCosts: new Dictionary<int, int>() {
      [4] = 1,
    }
  );

  public static Core.Match.Match CreateMatch(
    int cardCount = 10,
    IEnumerable<WallVector> wallSizes = null
  ) => new(
      wallSizes ?? [new WallVector(6, 2)],
      [
        new Team(
          "Charolastras",
          new Player(0, "player 1", Enumerable.Range(0, 10).Select(TestCardRepository.GetNextTestCardDefinition).Reverse())
        ),
        new Team(
          "GG's",
          new Player(1, "player 2", Enumerable.Range(10, 10).Select(TestCardRepository.GetNextTestCardDefinition).Reverse())
        ),
      ]
    );

  public static Task<Core.Match.Match> LoadPreviewMatch(CancellationToken token = default) {
    var json = FileAccess.GetFileAsString("res://testdata/match-started.json");
    return JsonMatchSerializer.FromJson(json, repo, ct: token);
  }

  public static PackedScene LoadDebugWallScene() =>
    GD.Load<PackedScene>("res://match/walls/braga/braga.tscn");

  public static MatchContext DebugContext(Core.Match.Match match)
    => new(
        match,
        match.Teams[0].Players.First().Key,
        match.Teams.ToDictionary(
          team => team,
          team => new Color(TestColors.Next(match.Teams.Index().First(t => t.Item == team).Index), 1f)
        ),
        LoadDebugWallScene(),
        repo
      );
}
