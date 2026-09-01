using vmd.ccg.Core.Serialization.Json;

namespace vmd.ccg.Core.Test.Serialization.Json;

public class JsonMatchEngineSerializerFromJsonTest {
  private static JsonMatchEngineSerializer Serializer => new();

  [Theory]
  [InlineData("match-new.json")]
  [InlineData("match-started.json")]
  public async Task FromJson_MatchesSnapshot(string fixtureFileName) {
    var path = Path.Combine(FixtureGenerator.RuntimeFixturePath, fixtureFileName);
    var json = File.ReadAllText(path);
    var repo = new TestCardRepository(TestUtils.FixtureTestCardIds);

    var matchEngine = Serializer.FromJson(json, repo, TestContext.Current.CancellationToken);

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
