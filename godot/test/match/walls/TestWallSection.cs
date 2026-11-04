using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Works;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match.Walls;

[TestSuite]
[RequireGodotRuntime]
public partial class TestWallSection {
  private Core.Match.Match match;
  private SubViewport viewport;
  private Control wall;
  private WallSection wallSection;
  private TestWallSceneWorkArtTextureRepository repo;


  [BeforeTest]
  public void Setup() {
    match = MatchDebug.CreateMatch();
    match.ExecuteCommand(new StartMatchCommand());
    var testMatchRoot = TestContextContainer.From(match);
    repo = new TestWallSceneWorkArtTextureRepository() { ImageSize = new Vector2I(6, 2) };
    var testWorkDataRepoContainer = new TestContextContainer.Container<IWorkDataRepository>(repo);

    wall = new Control() {
      Size = new Vector2(6, 2),
    };
    wallSection = new WallSection() {
      WallSectionIndex = 0,
      WallSectionSize = new Vector2I(6, 2),
      EnableMouseInput = false,
    };
    wall.AddChild(wallSection);

    viewport = new SubViewport() {
      Size = (Vector2I)wall.Size,
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
    };
    viewport.AddChild(wall);

    testWorkDataRepoContainer.AddChild(viewport);
    testMatchRoot.AddChild(testWorkDataRepoContainer);
    AddNode(testMatchRoot);
  }

  [TestCase]
  public async Task FocusPosition_EmitsExpectedSignals() {
    var workCardDefinition1 = TestCardRepository.GetNextTestCardDefinition(0) as WorkCardDefinition;
    var work1 = new Work();
    var workCardDefinition2 = TestCardRepository.GetNextTestCardDefinition(1) as WorkCardDefinition;
    var work2 = new Work();
    var workCardDefinition3 = new WorkCardDefinition(
      Guid.NewGuid(),
      "Work Card 3",
      1,
      new Core.WallVector(2, 1)
    );
    var work3 = new Work();
    repo.Seed(new Dictionary<CardDefinition, Work>() {
      [workCardDefinition1] = work1,
      [workCardDefinition2] = work2,
      [workCardDefinition3] = work3,
    });

    var placement1 = new Core.Match.WorkPlacement(
      match.CurrentTeam,
      match.CurrentTeam.Players.Values.First(),
      workCardDefinition1,
      new Core.WallVector(0, 0)
    );
    wallSection.SetPlacements([placement1]);
    var signalAssert = AssertSignal(wallSection).StartMonitoring();
    bool emitted = false;
    wallSection.WorkFocused += (_, _, _) => emitted = true;

    wallSection.FocusPosition(new Core.WallVector(2, 0));
    AssertThat(emitted).AppendFailureMessage($"{nameof(WallSection.WorkFocused)} should not have been emitted").IsFalse();

    wallSection.FocusPosition(new Core.WallVector(0, 0));
    signalAssert.IsCountEmitted(
      1,
      WallSection.SignalName.WorkFocused,
      0,
      work1,
      new Rect2(new Vector2(0, 0), new Vector2(2, 2))
    );

    var placement2 = new Core.Match.WorkPlacement(
      match.CurrentTeam,
      match.CurrentTeam.Players.Values.First(),
      workCardDefinition2,
      new Core.WallVector(2, 0)
    );
    var placement3 = new Core.Match.WorkPlacement(
      match.CurrentTeam,
      match.CurrentTeam.Players.Values.First(),
      workCardDefinition3,
      new Core.WallVector(1, 0)
    );
    // place a second work next to the first and a third overlapping both
    wallSection.SetPlacements([placement1, placement2, placement3]);

    wallSection.FocusPosition(new Core.WallVector(0, 0));
    signalAssert.IsCountEmitted(
      2,
      WallSection.SignalName.WorkFocused,
      0,
      work1,
      new Rect2(new Vector2(0, 0), new Vector2(2, 2))
    );

    wallSection.FocusPosition(new Core.WallVector(2, 0));
    signalAssert.IsCountEmitted(
      1,
      WallSection.SignalName.WorkFocused,
      0,
      work3,
      new Rect2(new Vector2(1, 0), new Vector2(2, 1))
    );

    wallSection.FocusPosition(new Core.WallVector(3, 0));
    signalAssert.IsCountEmitted(
      1,
      WallSection.SignalName.WorkFocused,
      0,
      work2,
      new Rect2(new Vector2(2, 0), new Vector2(2, 2))
    );

    wallSection.FocusPosition(new Core.WallVector(5, 0));
    signalAssert.IsCountEmitted(1, WallSection.SignalName.WorkUnfocused, 0);
  }

  [TestCase]
  public async Task WorkTexture_WhenOversized_MatchesSnapshot() {
    var cellSize = new Vector2(100, 100);
    wall.Size = cellSize * wallSection.WallSectionSize;
    viewport.Size = (Vector2I)wall.Size;
    wallSection.WallSectionSize = new Vector2I(6, 2);
    await wallSection.ToSignal(wallSection.GetTree(), SceneTree.SignalName.ProcessFrame);

    var definition = new WorkCardDefinition(Guid.NewGuid(), "Oversized work texture", 1, new Core.WallVector(1, 1));
    repo.SeedImageSize(definition, (Vector2I)(cellSize * new Vector2(1.5f, 1)));
    var placement = new Core.Match.WorkPlacement(
      match.CurrentTeam,
      match.CurrentTeam.Players.Values.First(),
      definition,
      new Core.WallVector(0, 0)
    );
    wallSection.SetPlacements([placement]);
    await wallSection.ToSignal(wallSection.GetTree(), SceneTree.SignalName.ProcessFrame);

    var workTexture = wallSection.GetNode("Works").GetChild<WorkTextureRect>(0);
    var placementRect = new Rect2(Vector2.Zero, cellSize);
    AssertThat(workTexture.GetRect()).IsEqual(placementRect);
    AssertThat(workTexture.Texture.GetSize()).IsEqual(new Vector2I(150, 100));

    await TestSnapshots.VerifyViewport(
      viewport,
      "match/walls",
      $"{nameof(TestWallSection)}.{nameof(WorkTexture_WhenOversized_MatchesSnapshot)}");
  }

  [TestCase]
  public async Task Overlay_MatchesSnapshot() {
    // enlarge the wall section so the placements are distinguishable in the snapshots
    var cellSize = new Vector2(100, 100);
    var wallSectionSize = new Vector2I(8, 4);
    // pad the viewport so the outer grid lines, which are centered on the wall section's edges, are fully visible
    var padding = new Vector2(4, 4);
    wall.Size = cellSize * wallSectionSize;
    wall.Position = padding;
    viewport.Size = (Vector2I)(wall.Size + padding * 2);
    wallSection.WallSectionSize = wallSectionSize;
    await wallSection.ToSignal(wallSection.GetTree(), SceneTree.SignalName.ProcessFrame);
    AssertThat(wallSection.CellSize).IsEqual(cellSize);

    // A: 3x3 at (0,0), partially covered by B and C
    // B: 2x2 at (2,1), partially covered by C
    // C: 4x1 at (1,2), covering parts of A and B; fully visible
    // D: 1x2 at (6,0), not overlapping anything
    //
    //   0 1 2 3 4 5 6 7
    // 0 A A A . . . D .
    // 1 A A B B . . D .
    // 2 A C C C C . . .
    // 3 . . . . . . . .
    var placements = new (string Name, Core.WallVector Size, Core.WallVector Position)[] {
      ("A", new(3, 3), new(0, 0)),
      ("B", new(2, 2), new(2, 1)),
      ("C", new(4, 1), new(1, 2)),
      ("D", new(1, 2), new(6, 0)),
    }.Select((p, i) => {
      var values = new int[p.Size.X, p.Size.Y];
      for (var x = 0; x < p.Size.X; x++) {
        for (var y = 0; y < p.Size.Y; y++) {
          values[x, y] = i + 1;
        }
      }
      var definition = new WorkCardDefinition(Guid.NewGuid(), $"Work {p.Name}", 1, p.Size, values);
      repo.SeedImageSize(definition, (Vector2I)(cellSize * p.Size.ToGodot()));
      var team = match.Teams[i % match.Teams.Count];
      return new Core.Match.WorkPlacement(
        team,
        team.Players.Values.First(),
        definition,
        p.Position
      );
    }).ToList();
    wallSection.SetPlacements(placements);

    async Task Verify(string name) => await TestSnapshots.VerifyViewport(
      viewport,
      "match/walls",
      $"{nameof(TestWallSection)}.{nameof(Overlay_MatchesSnapshot)}.{name}");

    // overlay is hidden until a position is focused
    await Verify("unfocused");

    // focusing an empty cell shows the grid without dimming any cells
    wallSection.FocusPosition(new Core.WallVector(7, 3));
    await Verify("empty_cell");

    // A is brought to the front, but only its uncovered cells are highlighted
    wallSection.FocusPosition(new Core.WallVector(0, 0));
    await Verify("partially_covered_work_a");

    // A's values are shown
    wallSection.ShowFocusedWorkValues();
    wallSection.FocusPosition(new Core.WallVector(0, 0));
    await Verify("partially_covered_work_a_values_shown");

    // A's values are hidden
    wallSection.HideFocusedWorkValues();
    await Verify("partially_covered_work_a_values_hidden");

    // B is brought to the front and A returns to its original order
    wallSection.FocusPosition(new Core.WallVector(3, 1));
    await Verify("partially_covered_work_b");

    // focusing any cell of C highlights all of its cells, since it is not covered
    wallSection.FocusPosition(new Core.WallVector(4, 2));
    await Verify("overlapping_work_c");

    // D does not overlap any other works
    wallSection.FocusPosition(new Core.WallVector(6, 1));
    await Verify("isolated_work_d");

    // removing focus hides the overlay and restores the original work order
    wallSection.RemoveFocus();
    await Verify("focus_removed");
  }

  [TestCase]
  public void CanDropData_ReturnsExpectedResult() {
    // card 0 has current cost 1
    var dropDataCard0 = new global::Godot.Collections.Dictionary() {
      ["card_index"] = 0,
    };
    // card 2 has current cost 99
    var dropDataCard2 = new global::Godot.Collections.Dictionary() {
      ["card_index"] = 2,
    };

    AssertThat(wallSection._CanDropData(new Vector2(6, 2), dropDataCard0)).IsFalse();
    AssertThat(wallSection._CanDropData(new Vector2(0, 0), dropDataCard0)).IsTrue();
    AssertThat(wallSection._CanDropData(new Vector2(0, 0), dropDataCard2)).IsFalse();
  }

  [TestCase]
  public void DropData_ExecutesExpectedCommand() {
    wallSection._DropData(
      new Vector2(1, 0),
      new global::Godot.Collections.Dictionary() {
        ["card_index"] = 1,
      }
    );

    var entry = match.Log[^1];
    AssertObject(entry.Command).IsInstanceOf<PlayCardCommand>();
    var playCardCommand = entry.Command as PlayCardCommand;
    AssertThat(playCardCommand.CardIndex).IsEqual(1);
    AssertThat(playCardCommand.PlayerId).IsEqual(0);
    AssertObject(playCardCommand.Args).IsInstanceOf<PlayWorkCardArgs>();
    AssertObject(playCardCommand.Args).IsEqual(new PlayWorkCardArgs(0, new Core.WallVector(1, 0)));
  }
}
