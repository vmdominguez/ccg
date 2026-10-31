using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using GdUnit4;
using Godot;
using vmd.ccg.Godot.Cards;
using static GdUnit4.Assertions;
using System.Linq;
using vmd.ccg.Godot.Cards.Data;
using System.Text.RegularExpressions;
using System;

namespace vmd.ccg.Godot.Test.Cards;

[TestSuite]
[RequireGodotRuntime]
public class TestCard {
  public static readonly Vector2 BadgeOffset = new(12, 12);

  [TestCase]
  [DataPoint(nameof(TestCardData))]
  public async Task WhenRendered_MatchesSnapshot(CardData cardData) {
    var root = new Node();
    AddNode(root);

    var card = Card.From(cardData, Colors.DarkSeaGreen);
    card.Position = BadgeOffset;

    var subviewport = new SubViewport() {
      Size = (Vector2I)(card.Size + 2 * BadgeOffset),
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    root.AddChild(subviewport);
    subviewport.AddChild(card);

    var snakeCaseName = Regex.Replace(cardData.Name, @"([a-z0-9])([A-Z])", "$1_$2")
                .Replace(" ", "_")
                .ToLowerInvariant();
    snakeCaseName = snakeCaseName[..Math.Min(snakeCaseName.Length, 24)];
    await TestSnapshots.VerifyViewport(
      subviewport,
      "cards",
      $"{nameof(TestCard)}.{nameof(WhenRendered_MatchesSnapshot)}.{Path.GetFileNameWithoutExtension(snakeCaseName)}");
  }

  public static IEnumerable<object[]> TestCardData => TestCardRepository.TestCards.Select(p => new object[] { p });
}
