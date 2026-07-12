namespace vmd.ccg.Core.Test.Match;

using vmd.ccg.Core;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

using FluentAssertions;
using vmd.ccg.Core.Match.Events;

public record TestCard(string Name, int BaseCost) : ICardDefinition { }
public record TestCardInstance : ICardInstance {
  public Guid Id { get; }

  public ICardDefinition Definition { get; }

  public int CurrentCost { get; }

  public TestCardInstance(Guid id, string name, int cost) {
    Id = id;
    Definition = new TestCard(name, cost);
    CurrentCost = cost;
  }
}

public class MatchEngineTest {
  readonly Random rnd = new();

  List<TestCardInstance> GenerateTestCards(int count) {
    List<TestCardInstance> cards = [];
    for (int i = 0; i < count; i++) {
      cards.Add(new TestCardInstance(Guid.NewGuid(), $"Card {i}", rnd.Next(1, 4)));
    }
    return cards;
  }

  MatchEngine CreateMatchEngine(int cardCount = 10) {
    return new MatchEngine(
      new Match(
        new Player(new PlayerId(0), "player 1", GenerateTestCards(cardCount)),
        new Player(new PlayerId(1), "player 2", GenerateTestCards(cardCount))
      )
    );
  }

  [Fact]
  public async Task GivenNewMatch_WhenStartMatchCommandIssued_ThenEngineWorks() {
    var engine = CreateMatchEngine();
    var entry = await engine.ExecuteCommand(new StartMatchCommand());

    entry.Events.Should().HaveCount(engine.Match.Players.Count);
    foreach (var playerId in engine.Match.Players.Select(p => p.Key)) {
      entry.Events.ElementAt(playerId.Value).Should()
        .BeOfType<CardsDrawnEvent>()
        .Which.Should().Satisfy<CardsDrawnEvent>(evt => {
          evt.PlayerId.Should().Be(playerId);
          evt.CardInstanceIds.Should().HaveCount(playerId.Value == 0 ? 3 : 4);
        });
    }
  }

  [Fact]
  public async Task GivenMatchStarted_WhenStartMatchCommandIssued_ThenThrowsInvalidOperationException() {
    var engine = CreateMatchEngine();
    await engine.ExecuteCommand(new StartMatchCommand());

    await Assert.ThrowsAsync<InvalidOperationException>(() => engine.ExecuteCommand(new StartMatchCommand()));
  }
}
