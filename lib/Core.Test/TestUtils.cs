namespace vmd.ccg.Core.Test;

using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;

public static class TestUtils {
  public static IEnumerable<WorkCardDefinition> GenerateTestCards(IEnumerable<int> ids)
    => ids.Select((id, index) => new WorkCardDefinition(id, index + 1, new WallVector(2, 2)));

  public static IEnumerable<WorkCardDefinition> GenerateTestCards(int count = 5)
    => GenerateTestCards(Enumerable.Range(1, count));

  [FixtureGeneration(FixtureSerializerKind.Json, "match-new.json")]
  public static MatchEngine CreateNewMatchFixture() =>
    new(
      new WallVector(5, 5),
      [
        new Team(
          1,
          new Player(0, GenerateTestCards([0, 1, 0]), 4)
        ),
        new Team(
          2,
          new Player(1, GenerateTestCards([0, 1, 2]))
        ),
      ],
      new MatchPointWinCondition(5)
    );

  [FixtureGeneration(FixtureSerializerKind.Json, "match-started.json")]
  public static MatchEngine CreateMatchStartedFixture()
    => CreateMatch(5,
        new StartMatchCommand(),
        new PlayCardCommand(99, 2, new PlayWorkCardArgs(0, new WallVector(1, 1)))
      );

  public static MatchEngine CreateMatch(int matchPoint, params ICommand[] commands) {
    var matchEngine = new MatchEngine(
      [new WallVector(5, 5), new WallVector(2, 2)],
      [
        new Team(
          1,
          new Player(99, GenerateTestCards(Enumerable.Range(0, 5)))
        ),
        new Team(
          2,
          new Player(34, GenerateTestCards(Enumerable.Range(5, 5)), 5)
        ),
      ],
      new MatchPointWinCondition(matchPoint)
    );

    foreach (var command in commands) {
      matchEngine.ExecuteCommand(command);
    }

    return matchEngine;
  }
}

public class TestCardRepository(IEnumerable<int> ids) :
  Dictionary<int, CardDefinition>(
    ids
      .Select((id, i) => new WorkCardDefinition(id, i + 1, new WallVector(2, 2)))
      .ToDictionary(c => c.Id, c => (CardDefinition)c)
    ),
  IReadOnlyCardRepository {
  public ValueTask<CardDefinition> Get(int id, CancellationToken ct = default) => ValueTask.FromResult(this[id]);

  public ValueTask<bool> Has(int id, CancellationToken ct = default) => ValueTask.FromResult(ContainsKey(id));
}

internal class TestResolutionContext(MatchEngine matchEngine) : IResolutionContext {
  public List<IAction> EnqueuedActions { get; } = [];
  public List<IEvent> PublishedEvents { get; } = [];
  public MatchEngine MatchEngine => matchEngine;

  public void PublishEvent(IEvent evt) {
    PublishedEvents.Add(evt);
  }

  void IResolutionContext.EnqueueAction(IAction action) {
    EnqueuedActions.Add(action);
  }
}
