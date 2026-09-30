using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Collections.Generic;
using GdUnit4;
using Godot;
using VerifyTests;
using vmd.ccg.Godot.Cards;
using static GdUnit4.Assertions;

namespace vmd.ccg.Godot.Test.Cards;

[TestSuite]
[RequireGodotRuntime]
public class TestCard {
  public static readonly Vector2 BadgeOffset = new(12, 12);

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Performance",
    "CA1822:Mark members as static",
    Justification = "GdUnit test cases are instance methods.")]
  [TestCase]
  [DataPoint(nameof(CardDataPaths))]
  public async Task Card_WhenRendered_MatchesSnapshot(string cardDataPath) {
    var root = new Node();
    AddNode(root);

    var cardScene = GD.Load<PackedScene>("res://cards/card.tscn");
    var card = cardScene.Instantiate<Card>();
    card.Position = BadgeOffset;
    card.CardData = GD.Load<CardData>(cardDataPath);

    var subviewport = new SubViewport() {
      Size = (Vector2I)(card.Size + 2 * BadgeOffset),
      RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
      TransparentBg = true,
    };

    root.AddChild(subviewport);
    subviewport.AddChild(card);

    await root.ToSignal(root.GetTree(), SceneTree.SignalName.ProcessFrame);
    await root.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

    using var godotImage = subviewport.GetTexture().GetImage();
    var imageBuffer = godotImage.SavePngToBuffer();
    using var image = SixLabors.ImageSharp.Image.Load(imageBuffer);

    using var verifier = CreateVerifier(cardDataPath);
    await verifier.Verify(image);
  }

  public static IEnumerable<object[]> CardDataPaths => [
    ["res://testdata/i_flowers.tres"],
    ["res://testdata/long_name_card.tres"],
    ["res://testdata/samurai_no_bushi.tres"],
  ];

  private static InnerVerifier CreateVerifier(
    string cardDataPath,
    [CallerFilePath] string sourceFile = "",
    [CallerMemberName] string testName = "") =>
    new(
      Path.GetFullPath(Path.Combine(Path.GetDirectoryName(sourceFile)!, "../snapshots/cards")),
      $"{nameof(TestCard)}.{testName}.{Path.GetFileNameWithoutExtension(cardDataPath)}");
}
