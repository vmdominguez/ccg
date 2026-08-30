namespace vmd.ccg.Core.Test;

using vmd.ccg.Core.Match;

public record TestCard(Guid Id, string Name, int BaseCost) : ICardDefinition { }

public static class TestMatch {
  static readonly Random rnd = new();

  public static List<TestCard> GenerateTestCards(int count) {
    List<TestCard> cards = [];
    for (int i = 0; i < count; i++) {
      cards.Add(new TestCard(Guid.NewGuid(), $"Card {i}", rnd.Next(1, 4)));
    }
    return cards;
  }

  public static MatchEngine CreateMatchEngine(int cardCount = 10) {
    return new MatchEngine(
      new Core.Match.Match(
        new Player(new PlayerId(0), "player 1", GenerateTestCards(cardCount)),
        new Player(new PlayerId(1), "player 2", GenerateTestCards(cardCount))
      )
    );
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
