using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using GdUnit4.Asserts;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Works;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Match;

[TestSuite]
[RequireGodotRuntime]
public class TestMatch {
  public static Core.Match.Match CreateMatch(
    IEnumerable<WallVector> wallSizes,
    IEnumerable<CardDefinition>? player2Cards = null,
    int player1BaseAP = 3,
    int player2BaseAP = 3
  ) {
    var cardDefinitions = Enumerable.Range(0, 10)
      .Select(i => i >= TestCardCollection.Shared.Count ?
          TestCardCollection.Shared.Select(t => t.CardDefinition).OfType<PropsCardDefinition>().First()
          :
          TestCardCollection.Shared[i].CardDefinition
        )
      .Reverse();
    player2Cards ??= cardDefinitions;

    return new(
      wallSizes,
      [
        new Team("Charolastras", new Player(0, "player 1", cardDefinitions, player1BaseAP)),
        new Team("GG's", new Player(1, "player 2", player2Cards, player2BaseAP)),
      ]
    );
  }

  public class TestResourceRepository : IResourceRepository {
    public static IResourceRepository Shared => new TestResourceRepository();
    public readonly HashSet<TestCard> _addedCards = [];

    public TestCard FindByDefinition(CardDefinition definition)
      => _addedCards.FirstOrDefault(t => t.CardDefinitionId == definition.Id) ?? TestCardCollection.Shared.First(t => t.CardDefinitionId == definition.Id);

    public Texture2D GetCardArt(CardDefinition definition) => FindByDefinition(definition).Art
      ?? throw new InvalidOperationException($"Could not find art for {nameof(WorkCardDefinition)} {definition.Name}");

    public Texture2D GetWorkArt(WorkCardDefinition definition) => GetCardArt(definition);

    public WorkData? GetWorkData(WorkCardDefinition definition) => FindByDefinition(definition).GetResource<WorkData>("work");

    public void AddCard(TestCard testCard) => _addedCards.Add(testCard);
  }

  public static readonly IReadOnlyList<WallVector> WallSizes = [new WallVector(2, 2), new WallVector(4, 2)];
  private MatchContext _context = null!;
  private Godot.Match.Match _match = null!;
  private Viewport _viewport = null!;

  private void Setup(Core.Match.Match coreMatch, IResourceRepository repo) {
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
    var runner = ISceneRunner.Load(_match);
    runner.SetTimeFactor(2);
    _viewport = _match.GetViewport();
  }

  [TestCase]
  public async Task ExecutingCommands_UpdatesCoreStateAndMatchesSnapshot() {
    var coreMatch = CreateMatch(WallSizes);
    Setup(coreMatch, TestResourceRepository.Shared);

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
    var p2WorkCard = (TestCard)TestCardCollection.Shared[3].Duplicate();
    p2WorkCard.CardDefinitionId = Guid.NewGuid();
    p2WorkCard.BaseCost = 0;
    var repo = new TestResourceRepository();
    repo.AddCard(p2WorkCard);
    var coreMatch = CreateMatch(
      WallSizes,
      player1BaseAP: 5,
      player2Cards: [.. Enumerable.Range(0, 9).Select(_ => TestCardCollection.Shared.Select(t => t.CardDefinition).OfType<PropsCardDefinition>().First()), p2WorkCard.CardDefinition]
    );
    var player1 = coreMatch.Teams[0].Players.Values.First();
    var player2 = coreMatch.Teams[1].Players.Values.First();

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

  private class TestMatchController : IMatchController {
    public event Action<ICommand>? CommandSubmitted;

    public void OnMatchStateChanged(IMatchState match, MatchLogEntry? latestEntry) { }

    public void SubmitCommand(ICommand command) => CommandSubmitted?.Invoke(command);
  }

  [TestCase]
  public async Task CommandsSubmittedByControllers_UpdateMatchState() {
    var controller = new TestMatchController();
    var coreMatch = CreateMatch(WallSizes);
    Setup(coreMatch, TestResourceRepository.Shared);
    _match.AddController(controller);

    await _match.ToSignal(_match, Godot.Match.Match.SignalName.TurnStarted);
    // end the first player's turn
    coreMatch.ExecuteCommand(new EndTurnCommand(_context.PerspectivePlayerId));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.TurnStarted);
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);
    // now play a props card
    controller.SubmitCommand(new PlayCardCommand(coreMatch.CurrentTeam.Players.Keys.First(), 2));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.CardPlayed);
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.MatchLogEntryProcessed);

    AssertThat(coreMatch.CurrentTeam.Score).IsEqual(1);
    AssertThat(_match.GetTeamScore(coreMatch.CurrentTeam).Score).IsEqual(1);

    // now play a work card
    var signalMonitor = AssertSignal(_match).StartMonitoring();
    controller.SubmitCommand(new PlayCardCommand(coreMatch.CurrentTeam.Players.Keys.First(), 0, new PlayWorkCardArgs(0, new WallVector(0, 0))));
    await _match.ToSignal(_match, Godot.Match.Match.SignalName.CardPlayed);
    await signalMonitor.IsEmitted(Godot.Match.Match.SignalName.WorkPlacementCompleted, 0)
      .WithTimeout(500);
  }
}
