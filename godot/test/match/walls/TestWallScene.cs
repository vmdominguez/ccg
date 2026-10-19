using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Works;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match.Walls;

[TestSuite]
[RequireGodotRuntime]
public class TestWallScene {
  public class TestWallSceneWorkArtTextureRepository : IWorkDataRepository {
    private readonly Dictionary<Guid, Color> _colors = [];

    public Vector2I ImageSize { get; set; }

    IWorkDataRepository.WorkData IWorkDataRepository.Get(Guid id) {
      if (_colors.TryGetValue(id, out var existingColor)) {
        return From(existingColor);
      }

      var index = _colors.Count;
      // derive colors from the card index so snapshots remain deterministic
      var color = new Color(
        64 + index * 97 % 192,
        64 + index * 53 % 192,
        64 + index * 193 % 192,
        0.8f
      );
      _colors[id] = color;

      return From(color);
    }

    public IWorkDataRepository.WorkData From(Color color) {
      var useMipmaps = false;
      var format = Image.Format.Rgba8;

      using var img = Image.CreateEmpty(ImageSize.X, ImageSize.Y, useMipmaps, format);
      img.Fill(color);

      return new(new Work(), ImageTexture.CreateFromImage(img));
    }
  }

  public static IEnumerable<object[]> WallScenePaths => [
    ["braga", "braga/braga.tscn", 1],
  ];

  [TestCase]
  [DataPoint(nameof(WallScenePaths))]
  public async Task WallScene_MatchesSnapshot(string wallName, string scenePath, int numSections) {
    var repo = new TestWallSceneWorkArtTextureRepository();
    var root = new TestContextContainer.Container<IWorkDataRepository>(repo);
    AddNode(root);

    var scene = GD.Load<PackedScene>($"res://match/walls/{scenePath}");
    var wall = scene.Instantiate<Wall>();
    root.AddChild(wall);

    var sections = Enumerable.Range(0, numSections)
      .Select(_ => new Core.Match.WallSection(new Core.WallVector(1, 1)));
    wall.SetSections(sections);
    wall.EnableAnimation = false;

    // place a work in each section
    var match = MatchDebug.CreateMatch();
    for (var i = 0; i < numSections; i++) {
      repo.ImageSize = (Vector2I)wall[i].Size;
      wall[i].SetPlacements([new WorkPlacement(
        match.CurrentTeam,
        match.CurrentTeam.Players.First().Value,
        new Core.Cards.WorkCardDefinition(Guid.NewGuid(), $"Test work {i}", 0, new Core.WallVector(1, 1)),
        new Core.WallVector(0, 0)
      )]);
    }

    await TestSnapshots.VerifyViewport(
      wall.GetViewport(),
      "match/walls",
      $"{nameof(TestWallScene)}.{nameof(WallScene_MatchesSnapshot)}.{wallName}");
  }
}
