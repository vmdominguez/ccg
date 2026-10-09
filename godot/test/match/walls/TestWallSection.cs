using System.Linq;
using GdUnit4;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Match.Walls;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match.Walls;

[TestSuite]
[RequireGodotRuntime]
public partial class TestWallSection {
  public partial class TestMatchRoot : Node, IContextContainer<MatchContext> {
    public MatchContext Context { get; set; }
  }

  private Core.Match.Match match;
  private WallSection wallSection;


  [BeforeTest]
  public void Setup() {
    match = MatchDebug.CreateMatch();
    match.ExecuteCommand(new StartMatchCommand());
    var testMatchRoot = new TestMatchRoot {
      Context = new(match, match.Players.First().Key),
    };
    var wall = new Control() {
      Size = new Vector2(6, 2),
    };
    wallSection = new WallSection() {
      WallSectionIndex = 0,
      WallSectionSize = new Vector2(6, 2),
    };
    wall.AddChild(wallSection);
    testMatchRoot.AddChild(wall);
    AddNode(testMatchRoot);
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
