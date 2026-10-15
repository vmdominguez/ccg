using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using GdUnit4;
using Godot;
using vmd.ccg.Godot.Cards;
using static GdUnit4.Assertions;
using System.Linq;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Test.Cards;

[TestSuite]
[RequireGodotRuntime]
public class TestCard {
  public static readonly Vector2 BadgeOffset = new(12, 12);

  [TestCase]
  [DataPoint(nameof(CardDataPaths))]
  public async Task WhenRendered_MatchesSnapshot(string cardDataPath) {
    var root = new Node();
    AddNode(root);

    var cardData = GD.Load<CardData>(cardDataPath);
    var card = Card.From(cardData);
    card.Position = BadgeOffset;

    var subviewport = new SubViewport() {
      Size = (Vector2I)(card.Size + 2 * BadgeOffset),
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    root.AddChild(subviewport);
    subviewport.AddChild(card);

    await TestSnapshots.VerifyViewport(
      subviewport,
      "cards",
      $"{nameof(TestCard)}.{nameof(WhenRendered_MatchesSnapshot)}.{Path.GetFileNameWithoutExtension(cardDataPath)}");
  }

  public static IEnumerable<object[]> CardDataPaths => TestCardRepository.TestCardPaths.Select(p => new object[] { p });
}
