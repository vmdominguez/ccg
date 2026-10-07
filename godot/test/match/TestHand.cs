using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using static GdUnit4.Assertions;
using Godot;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Cards;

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

    await scene.ToSignal(scene.GetTree(), SceneTree.SignalName.ProcessFrame);
  }

  public static IEnumerable<object[]> CardCounts => [[0], [1], [3]];

  [TestCase]
  [DataPoint(nameof(CardCounts))]
  public async Task Layout_MatchesSnapshot(int cardCount) {
    for (int i = 0; i < cardCount; i++) {
      scene.Call("_add_card");
      await hand.ToSignal(hand, Hand.SignalName.CardsAdded);
    }

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(Layout_MatchesSnapshot)}.{cardCount}_card{(cardCount == 1 ? "" : "s")}");
  }

  [TestCase]
  public async Task Hover_MatchesSnapshot() {
    hand.SetCards(TestCardRepository.TestCards);

    var middleCard = hand.GetCards().ElementAt(1);
    runner.SetMousePos(middleCard.GlobalPosition + middleCard.Size / 2);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(Hover_MatchesSnapshot)}.hovered");

    runner.SetMousePos(Vector2.Zero);
    await hand.ToSignal(hand, Hand.SignalName.CardsArranged);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(Hover_MatchesSnapshot)}.unhovered");
  }

  [TestCase]
  public async Task TargetArrow_MatchesSnapshot() {
    hand.SetCards(TestCardRepository.TestCards);

    var firstCard = hand.GetCards().ElementAt(0);
    runner.SetMousePos(firstCard.GlobalPosition + firstCard.Size / 2);
    runner.SimulateMouseButtonPress(MouseButton.Left);
    await runner.SimulateMouseMoveRelative(new Vector2(-50, -400), 0.1);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(TargetArrow_MatchesSnapshot)}.drag_start",
      ssimThreshold: 0.96);

    var target = runner.FindChild("DragTarget") as Control;
    runner.SimulateMouseMove(target.GlobalPosition + target.Size / 2);

    await TestSnapshots.VerifyViewport(
      viewport,
      "match",
      $"{nameof(TestHand)}.{nameof(TargetArrow_MatchesSnapshot)}.drag_to_target",
      ssimThreshold: 0.96);
  }

  [TestCase]
  public async Task CardDrag_SetsDragData() {
    hand.SetCards(TestCardRepository.TestCards);

    // drag first card
    var firstCard = hand.GetCards().ElementAt(0);
    runner.SetMousePos(firstCard.GlobalPosition + firstCard.Size / 2);
    runner.SimulateMouseButtonPress(MouseButton.Left);
    await runner.SimulateMouseMoveRelative(new Vector2(-50, -400), 0.1);

    var dragData = viewport.GuiGetDragData();
    AssertObject(dragData).IsNotNull();
    AssertObject(dragData.VariantType).IsEqual(Variant.Type.Dictionary);
    var dragDataDict = dragData.AsGodotDictionary();
    AssertThat(dragDataDict).ContainsKeyValue("card_index", 0);

    // release and drag last card
    runner.SimulateMouseButtonRelease(MouseButton.Left);
    var lastCard = hand.GetCards().ElementAt(2);
    runner.SetMousePos(lastCard.GlobalPosition + lastCard.Size / 2);
    runner.SimulateMouseButtonPress(MouseButton.Left);
    await runner.SimulateMouseMoveRelative(new Vector2(-50, -400), 0.1);

    dragData = viewport.GuiGetDragData();
    AssertObject(dragData).IsNotNull();
    AssertObject(dragData.VariantType).IsEqual(Variant.Type.Dictionary);
    dragDataDict = dragData.AsGodotDictionary();
    AssertThat(dragDataDict).ContainsKeyValue("card_index", 2);

    // wait for one frame to avoid orphaned nodes
    await viewport.ToSignal(viewport.GetTree(), SceneTree.SignalName.ProcessFrame);
  }

  public static IEnumerable<object[]> PlayerAP => [
    [0, System.Array.Empty<int>()],
    [1, new int[] { 0 }],
    [98, new int[] { 0, 1 }],
  ];

  [TestCase]
  [DataPoint(nameof(PlayerAP))]
  public async Task PlayerAP_AffectsGlowState(int playerAp, int[] expectedGlowCardIndices) {
    hand.SetCards(TestCardRepository.TestCards);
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
