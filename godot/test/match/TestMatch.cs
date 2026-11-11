using System;
using System.Collections.Generic;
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
  public static readonly IReadOnlyList<WallVector> WallSizes = [new WallVector(2, 2), new WallVector(4, 2)];
  private MatchContext _context = null!;
  private Godot.Match.Match _match = null!;
  private Viewport _viewport = null!;

  private void Setup(Core.Match.Match coreMatch, TestCardRepository repo) {
    _context = new MatchContext(
      coreMatch,
      coreMatch.Teams[0].Players.First().Key,
      coreMatch.Teams.Index().ToDictionary(
        pair => pair.Item,
        pair => TestColors.Next(pair.Index)
      ),
      GD.Load<PackedScene>("res://test/match/test_match_wall.tscn"),
      repo
    );

    var scene = GD.Load<PackedScene>("res://match/match.tscn");
    _match = scene.Instantiate<Godot.Match.Match>();
    _match.Hand.EnableMouseInput = false;
    _match.Context = _context;
    // _runner = ISceneRunner.Load("res://match/match.tscn");
    var runner = ISceneRunner.Load(_match);
    runner.SetTimeFactor(2);
    _viewport = _match.GetViewport();
  }

  [TestCase]
  public async Task ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot() {
    var coreMatch = MatchDebug.CreateMatch(wallSizes: WallSizes);
    Setup(coreMatch, new TestCardRepository());

    // match should start on its own
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.TurnStarted);
    AssertThat(coreMatch.Started).IsTrue();
    AssertObject(coreMatch.CurrentTeam).IsSame(coreMatch.Teams[0]);
    AssertThat(coreMatch.Players.Values.All(player => player.AP == player.StartAP)).IsTrue();

    // hover a card
    _match.Hand.HoverCard(0);
    await _match.ToSignal(_match.Hand, Hand.SignalName.CardsArranged);
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot)}.card_hovered");

    _match.Hand.DragCard(0);
    AssertThat(_match.TooltipLayer.Tooltip.Visible).IsFalse();
    _match.Hand.StopDraggingCard();

    // play a card
    coreMatch.ExecuteCommand(new PlayCardCommand(_context.PerspectivePlayerId, 0, new PlayWorkCardArgs(0, new WallVector(0, 0))));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    AssertObject(coreMatch.CurrentTeam).IsSame(coreMatch.Teams[0]);
    AssertThat(coreMatch.Players[_context.PerspectivePlayerId].AP).Equals(2);

    // play another card on another wall section
    var signalMonitor = AssertSignal(_match).StartMonitoring();
    coreMatch.ExecuteCommand(new PlayCardCommand(_context.PerspectivePlayerId, 0, new PlayWorkCardArgs(1, new WallVector(0, 0))));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    AssertObject(coreMatch.CurrentTeam).IsSame(coreMatch.Teams[0]);
    AssertThat(coreMatch.Players[_context.PerspectivePlayerId].AP).Equals(0);

    await signalMonitor.IsEmitted(Godot.Match.Match.SignalName.WorkPlacementCompleted, 1)
      .WithTimeout(500);
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot)}.final");
  }

  private Core.Match.Match SetupWithPlacements(IEnumerable<Func<Core.Match.Match, ICommand>>? commands = null) {
    // a car repo where all cards have 0 cost
    var repo = new TestCardRepository(Enumerable.Range(0, 20).ToDictionary(i => i, _ => 0));
    var testCards = Enumerable.Range(0, 20).Select(repo.SeedNextTestCardDefinition);

    var player1 = new Core.Match.Player(0, "player 1", testCards.Take(3).Concat(testCards.Skip(4).Take(7)).Reverse());
    var player2 = new Core.Match.Player(1, "player 2", testCards.Skip(3).Take(1).Concat(testCards.Skip(11).Take(9)).Reverse());
    var coreMatch = new Core.Match.Match(
      WallSizes,
      [new Core.Match.Team("Team 1", player1), new Core.Match.Team("Team 2", player2)]
    );

    // set up a match with a couple of work placements
    coreMatch.ExecuteCommand(new StartMatchCommand());
    coreMatch.ExecuteCommand(new PlayCardCommand(player1.Id, 0, new PlayWorkCardArgs(0, new WallVector(0, 0))));
    coreMatch.ExecuteCommand(new EndTurnCommand(player1.Id));
    coreMatch.ExecuteCommand(new PlayCardCommand(player2.Id, 0, new PlayWorkCardArgs(1, new WallVector(0, 0))));
    coreMatch.ExecuteCommand(new EndTurnCommand(player2.Id));
    if (commands is not null) {
      foreach (var command in commands) {
        coreMatch.ExecuteCommand(command(coreMatch));
      }
    }

    Setup(coreMatch, repo);

    return coreMatch;
  }

  [TestCase]
  public async Task FocusingWallSectionPositions_MatchesSnapshot() {
    var coreMatch = SetupWithPlacements([m => new PlayCardCommand(m.Players.Keys.First(), 0, new PlayWorkCardArgs(1, new WallVector(1, 0)))]);

    _match.Wall[0].FocusPosition(new WallVector(0, 0));
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(FocusingWallSectionPositions_MatchesSnapshot)}.0_0-0");

    _match.Wall[0].RemoveFocus();
    _match.Wall[1].FocusPosition(new WallVector(0, 0));
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(FocusingWallSectionPositions_MatchesSnapshot)}.1_0-0");

    _match.Wall[1].RemoveFocus();
    _match.Wall[1].FocusPosition(new WallVector(1, 0));
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(FocusingWallSectionPositions_MatchesSnapshot)}.1_1-0");

    _match.Wall.ShowFocusedWorkValues();
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(FocusingWallSectionPositions_MatchesSnapshot)}.1_1-0.focused");
  }

  [TestCase]
  public async Task PlayCost_AffectsCardWhileTargeting() {
    SetupWithPlacements();
    await _viewport.ToSignal(_viewport.GetTree(), SceneTree.SignalName.ProcessFrame);

    _match.Hand.DragCard(0);
    await _match.ToSignal(_match.Hand, Hand.SignalName.CardsArranged);
    var card = _match.Hand.GetCard(0);

    // target (0, 0)
    _match.Hand.SetDragPosition(_match.Wall[1].GlobalPosition + new Vector2(1, 1) - _match.Hand.GlobalPosition);
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(4);
    AssertThat(card.Glow).IsFalse();
    AssertThat(_match.Hand.Arrow.IsValidTarget).IsFalse();
    AssertThat(_match.Wall[1].TargetRect.Visible).IsTrue();

    // target (0, 1)
    _match.Hand.SetDragPosition(
      _match.Wall[1].GlobalPosition
      + (_match.Wall[1].CellSize * new Vector2(0, 1))
      + new Vector2(1, 1)
      - _match.Hand.GlobalPosition
    );
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(0);
    AssertThat(card.Glow).IsTrue();
    AssertThat(_match.Hand.Arrow.IsValidTarget).IsFalse();
    AssertThat(_match.Wall[1].TargetRect.Visible).IsFalse();

    // target (1, 0)
    _match.Hand.SetDragPosition(
      _match.Wall[1].GlobalPosition
      + (_match.Wall[1].CellSize * new Vector2(1, 0))
      + new Vector2(1, 1)
      - _match.Hand.GlobalPosition
    );
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(2);
    AssertThat(card.Glow).IsTrue();
    AssertThat(_match.Hand.Arrow.IsValidTarget).IsTrue();
    AssertThat(_match.Wall[1].TargetRect.Visible).IsTrue();

    // target (2, 0)
    _match.Hand.SetDragPosition(
      _match.Wall[1].GlobalPosition
      + (_match.Wall[1].CellSize * new Vector2(2, 0))
      + new Vector2(1, 1)
      - _match.Hand.GlobalPosition
    );
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(0);
    AssertThat(card.Glow).IsTrue();
    AssertThat(_match.Hand.Arrow.IsValidTarget).IsTrue();
    AssertThat(_match.Wall[1].TargetRect.Visible).IsTrue();
  }
}
