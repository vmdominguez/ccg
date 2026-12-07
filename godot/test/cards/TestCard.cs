using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using GdUnit4;
using static GdUnit4.Assertions;
using vmd.ccg.Godot.Cards;
using System.Text.RegularExpressions;
using System;

namespace vmd.ccg.Godot.Test.Cards;

[TestSuite]
[RequireGodotRuntime]
public class TestCard {
  public static readonly Vector2 BadgeOffset = new(12, 12);

  [TestCase]
  [DataPoint(nameof(TestCardData))]
  public async Task WhenRendered_MatchesSnapshot(CardViewModel cardData) {
    var root = new Node();
    AddNode(root);

    var card = Card.From(new Card.CardState(cardData, cardData.BaseCost, false), Colors.DarkSeaGreen);
    card.Position = BadgeOffset;

    var subviewport = new SubViewport() {
      Size = (Vector2I)(card.Size + 2 * BadgeOffset),
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    root.AddChild(subviewport);
    subviewport.AddChild(card);

    var snakeCaseName = Regex.Replace(cardData.Name!, @"([a-z0-9])([A-Z])", "$1_$2")
                .Replace(" ", "_")
                .ToLowerInvariant();
    snakeCaseName = snakeCaseName[..Math.Min(snakeCaseName.Length, 24)];
    await TestSnapshots.VerifyViewport(
      subviewport,
      "cards",
      $"{nameof(TestCard)}.{nameof(WhenRendered_MatchesSnapshot)}.{Path.GetFileNameWithoutExtension(snakeCaseName)}");
  }

  [TestCase]
  public static void Costs_AffectBadgeValue() {
    var cardData = new CardViewModel("some card", new PlaceholderTexture2D(), 1);
    var card = Card.From(new Card.CardState(cardData, 2, false));
    AddNode(card);

    var badge = card.CostBadge;
    AssertInt(badge.Get("value").AsInt32()).IsEqual(2);
    var positiveDiffColor = badge.Get("value_color");
    AssertObject(positiveDiffColor).IsNotEqual(Colors.White);

    card.CurrentCost = 0;

    AssertInt(badge.Get("value").AsInt32()).IsEqual(0);
    var negativeDiffColor = badge.Get("value_color");
    AssertObject(negativeDiffColor).IsNotEqual(Colors.White);
    AssertObject(negativeDiffColor).IsNotEqual(positiveDiffColor);
  }

  public static IEnumerable<object[]> TestCardData => TestCardCollection.Shared.Select(c => c.CardData)
    .Concat([
      new WorkCardViewModel("Test Added Art", TestColors.NextImage(0, new(1, 1)), 1, new(1, 1), ["Added Art"])
    ])
    .Select(o => new object[] { o });
}
