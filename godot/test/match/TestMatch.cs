using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using GdUnit4.Asserts;
using Godot;
using VerifyTests;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Triggers;
using vmd.ccg.Godot.Match;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match;

[TestSuite]
[RequireGodotRuntime]
public class TestMatch {
  public static (MatchEngine MatchEngine, EntityMap EntityMap) CreateMatch(
    IEnumerable<WallVector> wallSizes,
    IEnumerable<(int Id, TestCardData Card)>? player2Cards = null,
    int player1BaseAP = 3,
    int player2BaseAP = 3,
    params InitialTrigger[] triggers
  ) {
    var propsCardDefinition = TestCardCollection.Shared
      .Index()
      .Select(pair => pair.Item.CardDefinition(pair.Index))
      .OfType<PropsCardDefinition>()
      .First();
    var cardDefinitions = Enumerable.Range(0, 10)
      .Select(i => i >= TestCardCollection.Shared.Count ?
          propsCardDefinition
          :
          TestCardCollection.Shared[i].CardDefinition(i)
        )
      .Reverse();
    var player2CardDefinitions = player2Cards?.Select(c => c.Card.CardDefinition(c.Id)) ?? cardDefinitions;

    MatchEngine matchEngine = new(
      wallSizes,
      [
        new Team(0, new Player(0, cardDefinitions, player1BaseAP)),
        new Team(1, new Player(1, player2CardDefinitions, player2BaseAP)),
      ],
      triggers
    );

    var testCards = TestCardCollection.Shared;
    var additionalCards = (player2Cards ?? []).DistinctBy(c => c.Id).ToArray();
    var player2CardData = additionalCards.ToDictionary(c => c.Id, c => c.Card.CardData);
    var player2Works = additionalCards
      .SelectMany(c => c.Card.MatchWork is { } work
        ? [(c.Id, Work: work)]
        : Enumerable.Empty<(int Id, WorkViewModel Work)>())
      .ToDictionary(pair => pair.Id, pair => pair.Work);

    return (
      matchEngine,
      new EntityMap(
        testCards.Cards
          .Concat(player2CardData)
          .DistinctBy(pair => pair.Key)
          .ToDictionary(pair => pair.Key, pair => pair.Value),
        matchEngine.Players.ToDictionary(pair => pair.Key, pair => new PlayerViewModel($"player {pair.Key + 1}")),
        matchEngine.Teams.ToDictionary(t => t.Id, t => new TeamViewModel(t.Id == 0 ? "Charolastras" : "GG's", TestColors.Next(t.Id))),
        testCards.Works
          .Concat(player2Works)
          .DistinctBy(pair => pair.Key)
          .ToDictionary(pair => pair.Key, pair => pair.Value)
      )
    );
  }

  public static readonly IReadOnlyList<WallVector> WallSizes = [new WallVector(2, 2), new WallVector(4, 2)];
  private MatchContext _context = null!;
  private Godot.Match.Match _match = null!;
  private Viewport _viewport = null!;

  private void Setup(MatchEngine matchEngine, EntityMap entityMap, bool connectCommandSubmitted = true, bool enableAI = true) {
    _context = new MatchContext(
      matchEngine.Teams[0].Players.First().Key,
      GD.Load<PackedScene>("res://test/match/test_match_wall.tscn"),
      entityMap
    );

    var scene = GD.Load<PackedScene>("res://match/match.tscn");
    _match = scene.Instantiate<Godot.Match.Match>();
    _match.Hand.EnableMouseInput = false;
    _match.EnableAI = enableAI;
    _match.Context = _context;
    _match.SetMatchState(matchEngine);
    matchEngine.CommandExecuted += _match.OnCommandExecuted;
    if (connectCommandSubmitted) {
      _match.CommandSubmitted += (_, submission) => matchEngine.ExecuteCommand(submission.Command);
    }
    var runner = ISceneRunner.Load(_match);
    runner.SetTimeFactor(2);
    _viewport = _match.GetViewport();
  }

  [TestCase]
  public async Task ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot() {
    var testMatch = CreateMatch(WallSizes);
    var matchEngine = testMatch.MatchEngine;
    Setup(matchEngine, testMatch.EntityMap);

    // match should start
    matchEngine.ExecuteCommand(new StartMatchCommand());
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    AssertThat(matchEngine.Started).IsTrue();
    AssertObject(matchEngine.CurrentTeam).IsSame(matchEngine.Teams[0]);
    AssertThat(matchEngine.Players.Values.All(player => player.AP == player.StartAP)).IsTrue();

    // hover a card
    _match.Hand.HoverCard(0);
    await _match.ToSignal(_match.Hand, Hand.SignalName.CardsArranged);
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot)}.card_hovered");

    _match.Hand.DragCard(0);
    AssertThat(_match.TooltipLayer.GetNodeOrNull("Tooltip")?.IsQueuedForDeletion() ?? false).IsTrue();
    _match.Hand.StopDraggingCard();

    // play a card
    matchEngine.ExecuteCommand(new PlayCardCommand(_context.PerspectivePlayerId, 0, new PlayWorkCardArgs(0, new WallVector(0, 0))));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    AssertObject(matchEngine.CurrentTeam).IsSame(matchEngine.Teams[0]);
    AssertThat(matchEngine.Players[_context.PerspectivePlayerId].AP).Equals(2);

    // play another card on another wall section
    var signalMonitor = AssertSignal(_match).StartMonitoring();
    matchEngine.ExecuteCommand(new PlayCardCommand(_context.PerspectivePlayerId, 0, new PlayWorkCardArgs(1, new WallVector(0, 0))));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    AssertObject(matchEngine.CurrentTeam).IsSame(matchEngine.Teams[0]);
    AssertThat(matchEngine.Players[_context.PerspectivePlayerId].AP).Equals(0);

    await signalMonitor.IsEmitted(Godot.Match.Match.SignalName.WorkPlacementCompleted, 1)
      .WithTimeout(500);
    await TestSnapshots.VerifyViewport(
      _match.GetViewport(),
      "match",
      $"{nameof(TestMatch)}.{nameof(ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot)}.final");
  }

  private MatchEngine SetupWithPlacements(IEnumerable<Func<MatchEngine, ICommand>>? commands = null) {
    var p2WorkCard = (TestCardData)TestCardCollection.Shared[3].Duplicate();
    p2WorkCard.BaseCost = 0;
    var propsCard = TestCardCollection.Shared
      .Index()
      .First(p => p.Item.CardDefinition(p.Index) is PropsCardDefinition);
    var testMatch = CreateMatch(
      WallSizes,
      player1BaseAP: 4,
      player2Cards: [..
        Enumerable.Range(0, 9).Select(_ => propsCard),
        (9, p2WorkCard)
      ]
    );
    var matchEngine = testMatch.MatchEngine;
    var player1 = matchEngine.Teams[0].Players.Values.First();
    var player2 = matchEngine.Teams[1].Players.Values.First();

    // set up a match with a couple of work placements
    matchEngine.ExecuteCommand(new StartMatchCommand());
    matchEngine.ExecuteCommand(new PlayCardCommand(player1.Id, 0, new PlayWorkCardArgs(0, new WallVector(0, 0))));
    matchEngine.ExecuteCommand(new EndTurnCommand(player1.Id));
    matchEngine.ExecuteCommand(new PlayCardCommand(player2.Id, 0, new PlayWorkCardArgs(1, new WallVector(0, 0))));
    matchEngine.ExecuteCommand(new EndTurnCommand(player2.Id));
    if (commands is not null) {
      foreach (var command in commands) {
        matchEngine.ExecuteCommand(command(matchEngine));
      }
    }

    Setup(matchEngine, testMatch.EntityMap);

    return matchEngine;
  }

  [TestCase]
  public async Task FocusingWallSectionPositions_MatchesSnapshot() {
    var matchEngine = SetupWithPlacements([m => new PlayCardCommand(m.Players.Keys.First(), 0, new PlayWorkCardArgs(1, new WallVector(1, 0)))]);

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
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(6);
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
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(2);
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
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(4);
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
    AssertThat(card.GetNode("CostBadge").Get("value").AsInt32()).IsEqual(2);
    AssertThat(card.Glow).IsTrue();
    AssertThat(_match.Hand.Arrow.IsValidTarget).IsTrue();
    AssertThat(_match.Wall[1].TargetRect.Visible).IsTrue();
  }

  [TestCase]
  public async Task CommandsSubmittedByNonPerspectivePlayer_UpdateMatchState() {
    var testMatch = CreateMatch(WallSizes);
    var matchEngine = testMatch.MatchEngine;
    Setup(matchEngine, testMatch.EntityMap, enableAI: false);
    matchEngine.ExecuteCommand(new StartMatchCommand());
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    // end the first player's turn
    matchEngine.ExecuteCommand(new EndTurnCommand(_context.PerspectivePlayerId));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    // now play a props card
    matchEngine.ExecuteCommand(new PlayCardCommand(matchEngine.CurrentTeam.Players.Keys.First(), 2));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.CardPlayed);
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);

    AssertThat(matchEngine.CurrentTeam.Score).IsEqual(1);
    AssertThat(_match.GetTeamScore(matchEngine, matchEngine.CurrentTeam.Id).Score).IsEqual(1);

    // now play a work card
    var signalMonitor = AssertSignal(_match).StartMonitoring();
    matchEngine.ExecuteCommand(new PlayCardCommand(matchEngine.CurrentTeam.Players.Keys.First(), 0, new PlayWorkCardArgs(0, new WallVector(0, 0))));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.CardPlayed);
    await signalMonitor.IsEmitted(Godot.Match.Match.SignalName.WorkPlacementCompleted, 0)
      .WithTimeout(1000);
  }

  [TestCase]
  public async Task RejectedCommands_AreHandled() {
    var testMatch = CreateMatch(WallSizes);
    var matchEngine = testMatch.MatchEngine;
    Setup(matchEngine, testMatch.EntityMap, false);
    List<CommandSubmission> submissions = [];
    _match.CommandSubmitted += (sender, submission) => {
      submissions.Add(submission);
      sender.OnCommandResponse(new CommandSubmissionResponse(submission.Id, CommandResult.Rejected, "rejecting for test"));
    };
    matchEngine.ExecuteCommand(new StartMatchCommand());
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);

    _match.EndTurn();
    AssertThat(submissions.Count).IsEqual(1);

    // target (0, 0)
    var originalCardSlotTransforms = _match.Hand.GetCardSlots().Select(c => c.GetTransform()).ToArray();
    _match.Hand.DragCard(0);
    await _match.ToSignal(_match.Hand, Hand.SignalName.CardsArranged);
    var card = _match.Hand.GetCard(0);
    _match.Hand.SetDragPosition(_match.Wall[1].GlobalPosition + new Vector2(1, 1) - _match.Hand.GlobalPosition);
    var signalMonitor = AssertSignal(_match.Hand).StartMonitoring();
    _match.Hand.StopDraggingCard();
    await signalMonitor.IsEmitted(Hand.SignalName.CardsArranged).WithTimeout(500);

    AssertThat(submissions.Count).IsEqual(2);
    // all 3 cards should still be in the hand original positions
    // (compared approximately since the return tween can introduce floating point noise)
    var cardSlotTransforms = _match.Hand.GetCardSlots().Select(c => c.GetTransform()).ToArray();
    AssertThat(cardSlotTransforms.Length).IsEqual(originalCardSlotTransforms.Length);
    var tolerance = Vector2.One * 0.001f;
    foreach (var (actual, expected) in cardSlotTransforms.Zip(originalCardSlotTransforms)) {
      AssertVector(actual.X).IsEqualApprox(expected.X, tolerance);
      AssertVector(actual.Y).IsEqualApprox(expected.Y, tolerance);
      AssertVector(actual.Origin).IsEqualApprox(expected.Origin, tolerance);
    }
    AssertArray(_match.Hand.GetCards().Select(c => c.Position)).ContainsExactly(Enumerable.Range(0, 3).Select(_ => Vector2.Zero));
  }

  [TestCase]
  public async Task HandlesMatchCompletion() {
    var testMatch = CreateMatch(WallSizes, triggers: [new MatchPointWinCondition(1)]);
    var matchEngine = testMatch.MatchEngine;
    Setup(matchEngine, testMatch.EntityMap);
    matchEngine.ExecuteCommand(new StartMatchCommand());
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    var signalMonitor = AssertSignal(_match).StartMonitoring();
    // play props
    matchEngine.ExecuteCommand(new PlayCardCommand(matchEngine.CurrentTeam.Players.Keys.First(), 2));

    await signalMonitor.IsEmitted(Godot.Match.Match.SignalName.MatchCompleted).WithTimeout(500);
  }
}
