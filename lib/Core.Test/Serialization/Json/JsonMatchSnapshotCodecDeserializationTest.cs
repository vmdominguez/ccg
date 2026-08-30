using vmd.ccg.Core.Serialization;
using vmd.ccg.Core.Serialization.Json;

namespace vmd.ccg.Core.Test.Serialization.Json;

public class TestCardRepository(IEnumerable<string> guids) :
  Dictionary<Guid, ICardDefinition>(
    guids
      .Select((guid, i) => new TestCard(Guid.Parse(guid), $"Card {i + 1}", i + 1))
      .ToDictionary(c => c.Id, c => (ICardDefinition)c)
    ),
  IReadOnlyCardRepository {
  public ValueTask<ICardDefinition> Get(Guid id, CancellationToken ct = default) => ValueTask.FromResult(this[id]);

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default) => ValueTask.FromResult(ContainsKey(id));
}

public class JsonMatchSnapshotCodecDeserializationTest {
  private readonly JsonMatchSnapshotCodec codec = new();

  [Theory]
  [InlineData(
    "match-new.json",
    new[] {
      "dcdad906-910e-4fc8-8620-23c999b599e9",
      "b8707f2e-13dd-4e6c-9b12-df3c2936a903",
      "8b28cc4d-d912-4e0b-a64d-bcc329e093e0"
    }
  )]
  [InlineData(
    "match-started.json",
    new[] {
      "b50701a1-f915-4b46-8b35-70621dd861ff",
      "e5f6711e-df0f-49cf-94b3-a9b21f1f5db7",
      "10acff67-7963-4fe3-8d17-c3b2e7be6b65",
      "b964414a-a24c-41ed-b443-d7307c354b81",
      "742410a4-077e-4fb0-a9ce-94cbb2e3b838",
      "806f7552-33d5-4957-b1e4-3833b2d90944",
      "549047df-91ed-4045-b451-4c48dd7a2337",
      "c7b57291-dbbf-4ee3-9c91-56328ed1b947",
      "fe38de10-a976-4ead-811a-e0d2e9665b06",
      "75df874c-656f-4b7a-ba3f-852ffa162f87"
    }
  )]
  public async Task WhenDeserialized_MatchesSnapshot(string fixtureFileName, string[] cardGuids) {
    var path = Path.Combine(
      AppContext.BaseDirectory,
      "Fixtures",
      fixtureFileName
    );
    var json = File.ReadAllText(path);
    var matchSnapshot = codec.Deserialize(codec.Encoding.GetBytes(json));
    var repo = new TestCardRepository(cardGuids);

    var matchEngine = await MatchSnapshotConverter.FromDto(matchSnapshot, repo, TestContext.Current.CancellationToken);

    var settings = new VerifySettings();
#pragma warning disable UseParametersAppender // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    // the default algorithm just appends the inline data to the filename,
    // which resulted in a file name that is too long;
    // instead we'll just PascalCase the fixture file name without the extension
    settings.UseParametersAppender((values, _) =>
      builder => {
        var fixtureFileNameWithoutExtension = Path.GetFileNameWithoutExtension(fixtureFileName);
        builder.Append($"_{string.Concat(
          fixtureFileNameWithoutExtension
            .Split("-", StringSplitOptions.RemoveEmptyEntries)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..])
        )}");
      }
    );
#pragma warning restore UseParametersAppender // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    await Verify(matchEngine, settings);
  }
}
