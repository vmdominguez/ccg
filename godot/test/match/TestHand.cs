using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using static GdUnit4.Assertions;
using Godot;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Test.Match;

[TestSuite]
[RequireGodotRuntime]
public class TestHand {
  ISceneRunner runner = null!;
  private Node scene = null!;
  private Viewport viewport = null!;
  private Hand hand = null!;

  [BeforeTest]
  public async Task Setup() {
    runner = ISceneRunner.Load("res://test/match/test_hand.tscn");
    scene = runner.Scene()!;
    viewport = scene.GetViewport();
    hand = (Hand)runner.FindChild("Hand");
    hand.TeamColor = Colors.Aquamarine;
    hand.EnableMouseInput = false;

    await scene.ToSignal(scene.GetTree(), SceneTree.SignalName.ProcessFrame);
  }

  public static IEnumerable<object[]> CardCounts => [[0], [1], [3]];

  private static Card.CardState From(CardData cardData) => new(cardData, cardData.BaseCost, false);

  [TestCase]
  [DataPoint(nameof(CardCounts))]
  public async Task Layout_MatchesSnapshot(int cardCount) {
    for (int i = 0; i < cardCount; i++) {
      await hand.AddCards([From(TestCardRepository.GetNextTestCardData(i))]);
    }

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(Layout_MatchesSnapshot)}.{cardCount}_card{(cardCount == 1 ? "" : "s")}");
  }

  [TestCase]
  public async Task Hover_MatchesSnapshot() {
    hand.SetCards(Enumerable.Range(0, 3).Select(i => From(TestCardRepository.GetNextTestCardData(i))));

    hand.HoverCard(1);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(Hover_MatchesSnapshot)}.hovered");

    hand.UnhoverCard(1);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(Hover_MatchesSnapshot)}.unhovered");
  }

  [TestCase]
  public async Task TargetArrow_MatchesSnapshot() {
    hand.SetCards(Enumerable.Range(0, 3).Select(i => From(TestCardRepository.GetNextTestCardData(i))));

    hand.DragCard(0);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);
    hand.SetDragPosition(hand.Size / 2 + new Vector2(-200, -400));

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(TargetArrow_MatchesSnapshot)}.drag_start",
      ssimThreshold: 0.96);

    var target = (Control)runner.FindChild("DragTarget");
    hand.SetDragPosition(target.GlobalPosition + target.Size / 2 - hand.GlobalPosition);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(TargetArrow_MatchesSnapshot)}.drag_to_target",
      ssimThreshold: 0.96);
  }

  [TestCase]
  public async Task DragUntargetedCard_InCancelZone_ReturnsCard() {
    hand.SetCards(Enumerable.Range(0, 3).Select(i => From(TestCardRepository.GetNextTestCardData(i))));
    var originalPosition = hand.GetCards().ElementAt(2).Position;

    hand.DragCard(2);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);
    hand.SetDragPosition(new Vector2(0, 10));

    hand.StopDraggingCard();

    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);
    var newCardPosition = hand.GetCards().ElementAt(2).Position;
    AssertThat(newCardPosition).IsEqual(originalPosition);
  }

  [TestCase]
  public async Task DragUntargetedCard_ToPlacementZone_PlacesCard() {
    hand.SetCards(Enumerable.Range(0, 3).Select(i => From(TestCardRepository.GetNextTestCardData(i))));

    hand.DragCard(2);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);
    hand.SetDragPosition(new Vector2(-100, -400));

    var cardPosition = hand.GetCards().ElementAt(2).Position;
    hand.StopDraggingCard();

    var newCardPosition = hand.GetCards().ElementAt(2).Position;
    AssertThat(newCardPosition).IsEqual(cardPosition);
  }

  public static IEnumerable<object[]> PlayerAP => [
    [0, System.Array.Empty<int>()],
    [1, new int[] { 0 }],
    [98, new int[] { 0, 1 }],
  ];
}
