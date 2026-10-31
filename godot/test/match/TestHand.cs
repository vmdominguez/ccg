using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using static GdUnit4.Assertions;
using Godot;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Test.Match;

[TestSuite]
[RequireGodotRuntime]
public class TestHand {
  ISceneRunner runner;
  private Node scene;
  private Viewport viewport;
  private Hand hand;

  [BeforeTest]
  public async Task Setup() {
    runner = ISceneRunner.Load("res://test/match/test_hand.tscn");
    scene = runner.Scene();
    viewport = scene.GetViewport();
    hand = runner.FindChild("Hand") as Hand;
    hand.TeamColor = Colors.Aquamarine;
    hand.EnableMouseInput = false;

    await scene.ToSignal(scene.GetTree(), SceneTree.SignalName.ProcessFrame);
  }

  public static IEnumerable<object[]> CardCounts => [[0], [1], [3]];

  [TestCase]
  [DataPoint(nameof(CardCounts))]
  public async Task Layout_MatchesSnapshot(int cardCount) {
    for (int i = 0; i < cardCount; i++) {
      await hand.AddCards([TestCardRepository.GetNextTestCardInstance(i)]);
    }

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(Layout_MatchesSnapshot)}.{cardCount}_card{(cardCount == 1 ? "" : "s")}");
  }

  [TestCase]
  public async Task Hover_MatchesSnapshot() {
    hand.SetCards(TestCardRepository.GenerateTestCardInstances(3));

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
    hand.SetCards(TestCardRepository.GenerateTestCardInstances(3));

    hand.DragCard(0);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);
    hand.SetDragPosition(hand.Size / 2 + new Vector2(-200, -400));

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(TargetArrow_MatchesSnapshot)}.drag_start",
      ssimThreshold: 0.96);

    var target = runner.FindChild("DragTarget") as Control;
    hand.SetDragPosition(target.GlobalPosition + target.Size / 2 - hand.GlobalPosition);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(TargetArrow_MatchesSnapshot)}.drag_to_target",
      ssimThreshold: 0.96);
  }

  [TestCase]
  public async Task DragUntargetedCard_InCancelZone_ReturnsCard() {
    hand.SetCards(TestCardRepository.GenerateTestCardInstances(3));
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
    hand.SetCards(TestCardRepository.GenerateTestCardInstances(3));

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

  [TestCase]
  [DataPoint(nameof(PlayerAP))]
  public async Task PlayerAP_AffectsGlowState(int playerAp, int[] expectedGlowCardIndices) {
    hand.SetCards(
      TestCardRepository.TestCards.Index()
        .Where(pair => pair.Index != 2)
        .Select(pair => new Core.Match.CardInstance(TestCardRepository.GetTestCardDefinition(pair.Item)))
    );
    hand.PlayerAP = playerAp;

    var i = 0;
    foreach (var card in hand.GetCards()) {
      if (expectedGlowCardIndices.Contains(i)) {
        AssertThat(card.Glow)
          .OverrideFailureMessage($"Card at index {i} should be glowing")
          .IsTrue();
      }
      else {
        AssertThat(card.Glow)
          .OverrideFailureMessage($"Card at index {i} should not be glowing")
          .IsFalse();
      }
      i++;
    }
  }
}
