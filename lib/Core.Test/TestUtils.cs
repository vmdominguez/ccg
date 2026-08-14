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
