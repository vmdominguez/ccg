using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using GdUnit4.Asserts;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Godot.Match;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match;

[TestSuite]
[RequireGodotRuntime]
public class TestMatch {
  [TestCase]
  public static async Task ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot() {
    var repo = new TestCardRepository();
    var coreMatch = MatchDebug.CreateMatch(wallSizes: [new WallVector(2, 2), new WallVector(4, 2)]);
    var context = new Godot.Match.Match.MatchSceneContext(
      coreMatch,
      TestContextContainer.TeamColors(coreMatch),
      GD.Load<PackedScene>("res://test/match/test_match_wall.tscn"),
      repo,
      repo
    );

    var runner = ISceneRunner.Load("res://match/match.tscn");
    runner.SetTimeFactor(2);
    var match = runner.Scene() as Godot.Match.Match;
    match.Context = context;
    AddNode(match);

    // match should start on its own
    await match.ToSignal(match, Godot.Match.Match.SignalName.TurnStarted);
    AssertThat(coreMatch.Started).IsTrue();
    AssertObject(coreMatch.CurrentTeam).IsSame(coreMatch.Teams[0]);
    AssertThat(coreMatch.Players.Values.All(player => player.AP == player.StartAP)).IsTrue();

    // hover a card
    match.Hand.HoverCard(0);
    await match.ToSignal(match.Hand, Hand.SignalName.CardsArranged);
    await TestSnapshots.VerifyViewport(
      match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot)}.card_hovered");

    match.Hand.DragCard(0);
    AssertThat(match.TooltipLayer.Tooltip.Visible).IsFalse();
    match.Hand.StopDraggingCard();

    // play a card
    coreMatch.ExecuteCommand(new PlayCardCommand(context.PerspectivePlayerId, 0, new PlayWorkCardArgs(0, new WallVector(0, 0))));
    await match.ToSignal(match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    AssertObject(coreMatch.CurrentTeam).IsSame(coreMatch.Teams[0]);
    AssertThat(coreMatch.Players[context.PerspectivePlayerId].AP).Equals(2);

    // play another card on another wall section
    var signalMonitor = AssertSignal(match).StartMonitoring();
    coreMatch.ExecuteCommand(new PlayCardCommand(context.PerspectivePlayerId, 0, new PlayWorkCardArgs(1, new WallVector(0, 0))));
    await match.ToSignal(match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    AssertObject(coreMatch.CurrentTeam).IsSame(coreMatch.Teams[0]);
    AssertThat(coreMatch.Players[context.PerspectivePlayerId].AP).Equals(0);

    await signalMonitor.IsEmitted(Godot.Match.Match.SignalName.WorkPlacementCompleted, 1)
      .WithTimeout(500);
    await TestSnapshots.VerifyViewport(
      match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot)}.final");
  }
}
