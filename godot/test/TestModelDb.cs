using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GdUnit4;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Godot.Test;

[TestSuite]
public class TestModelDb {
  [TestCase]
  public async Task MatchesSnapshot() {
    var converted = ModelDb.Cards.All.ToDictionary(
      card => card.Name,
      card => new { DefinitionType = card.Definition.GetType(), Card = card }
    );

    await TestSnapshots.VerifyObject(
      converted,
      "model-db",
      $"{nameof(TestModelDb)}.{nameof(MatchesSnapshot)}");
  }

  private static IEnumerable<object[]> Cards => ModelDb.Cards.All.Select(card => new object[] { card });

  [TestCase]
  public static void GeneratedPropertiesReferenceRegisteredCards() {
    Assertions.AssertThat(ReferenceEquals(
      ModelDb.Cards.Props,
      ModelDb.Cards.All.Single(card => card.Name == "Props")
    )).IsTrue();
    Assertions.AssertThat(ReferenceEquals(
      ModelDb.Cards.EssexSamurai,
      ModelDb.Cards.All.Single(card => card.Name == "Essex Samurai")
    )).IsTrue();
  }

  [TestCase]
  [RequireGodotRuntime]
  [DataPoint(nameof(Cards))]
  public static void CardAssetsWiredCorrectly(CardModel card) {
    ModelDb.GetCardViewModel(card);
    if (card.Definition is WorkCardDefinition) {
      ModelDb.GetWorkViewModel(card);
    }
  }
}
