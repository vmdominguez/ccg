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
    var converted = ModelDb.Cards
      .ToDictionary(
        pair => pair.Key,
        pair => new { DefinitionType = pair.Value.Definition.GetType(), Card = pair.Value }
      );

    await TestSnapshots.VerifyObject(
      converted,
      "model-db",
      $"{nameof(TestModelDb)}.{nameof(MatchesSnapshot)}");
  }

  private static IEnumerable<object[]> Cards => ModelDb.Cards.Select(c => new object[] { c.Value });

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
