namespace vmd.ccg.Core.Test;

using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

public record TestCard(Guid Id, string Name, int BaseCost) : ICardDefinition { }

public static class TestUtils {
  static readonly Random rnd = new();

  // static test ids to use for fixture generation/validation
  private static readonly string[] _fixtureTestCardIds = [
    "b50701a1-f915-4b46-8b35-70621dd861ff",
    "e5f6711e-df0f-49cf-94b3-a9b21f1f5db7",
    "10acff67-7963-4fe3-8d17-c3b2e7be6b65",
    "b964414a-a24c-41ed-b443-d7307c354b81",
    "742410a4-077e-4fb0-a9ce-94cbb2e3b838",
    "806f7552-33d5-4957-b1e4-3833b2d90944",
    "549047df-91ed-4045-b451-4c48dd7a2337",
    "c7b57291-dbbf-4ee3-9c91-56328ed1b947",
    "fe38de10-a976-4ead-811a-e0d2e9665b06",
    "75df874c-656f-4b7a-ba3f-852ffa162f87",
  ];
  public static IReadOnlyCollection<string> FixtureTestCardIds => _fixtureTestCardIds;

  public static List<TestCard> GenerateTestCards(int count) {
    List<TestCard> cards = [];
    for (int i = 0; i < count; i++) {
      cards.Add(new TestCard(Guid.NewGuid(), $"Card {i}", rnd.Next(1, 4)));
    }
    return cards;
  }

  public static IEnumerable<TestCard> GenerateTestCards(IEnumerable<string> ids)
    => ids.Select((id, index) => new TestCard(Guid.Parse(id), $"Card {index + 1}", index + 1));

  public static MatchEngine CreateMatchEngine(int cardCount = 10) {
    return new MatchEngine(
      new Core.Match.Match(
        new Player(new PlayerId(0), "player 1", GenerateTestCards(cardCount)),
        new Player(new PlayerId(1), "player 2", GenerateTestCards(cardCount))
      )
    );
  }

  [FixtureGeneration(FixtureSerializerKind.Json, "match-new.json")]
  public static MatchEngine CreateNewMatchFixture() =>
    new(
      new Core.Match.Match(
        new Player(
          new PlayerId(1),
          "Player 1",
          GenerateTestCards([_fixtureTestCardIds[0], _fixtureTestCardIds[1], _fixtureTestCardIds[0]]),
          28
        ),
        new Player(
          new PlayerId(2),
          "Player 2",
          GenerateTestCards([_fixtureTestCardIds[0], _fixtureTestCardIds[1], _fixtureTestCardIds[2]]),
          10
        )
      ) {
        MaxPaintTurns = 11,
      }
    );

  [FixtureGeneration(FixtureSerializerKind.Json, "match-started.json")]
  [FixtureGeneration(FixtureSerializerKind.MessagePack, "match-started.msgpack")]
  public static async Task<MatchEngine> CreateMatchStartedFixture() {
    var matchEngine = new MatchEngine(
      new Core.Match.Match(
        new Player(
          new PlayerId(0),
          "player 1",
          GenerateTestCards(_fixtureTestCardIds[..(_fixtureTestCardIds.Length / 2)])
        ),
        new Player(
          new PlayerId(1),
          "player 2",
          GenerateTestCards(_fixtureTestCardIds[(_fixtureTestCardIds.Length / 2)..])
        )
      )
    );

    await matchEngine.ExecuteCommand(new StartMatchCommand());
    return matchEngine;
  }
}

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
