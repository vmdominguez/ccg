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
  private WallSection wallSection;
  private TestWallSceneWorkArtTextureRepository repo;


  [BeforeTest]
  public void Setup() {
    match = MatchDebug.CreateMatch();
    match.ExecuteCommand(new StartMatchCommand());
    var testMatchRoot = TestContextContainer.From(match);
    repo = new TestWallSceneWorkArtTextureRepository() { ImageSize = new Vector2I(6, 2) };
    var testWorkDataRepoContainer = new TestContextContainer.Container<IWorkDataRepository>(repo);

    var wall = new Control() {
      Size = new Vector2(6, 2),
    };
    wallSection = new WallSection() {
      WallSectionIndex = 0,
      WallSectionSize = new Vector2I(6, 2),
      EnableMouseInput = false,
    };
    wall.AddChild(wallSection);

    testWorkDataRepoContainer.AddChild(wall);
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
