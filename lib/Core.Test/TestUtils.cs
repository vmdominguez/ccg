namespace vmd.ccg.Core.Test;

using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;

public static class TestUtils {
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
  public static IReadOnlyList<string> FixtureTestCardIds => _fixtureTestCardIds;

  public static IEnumerable<WorkCardDefinition> GenerateTestCards(IEnumerable<Guid> ids)
    => ids.Select((id, index) => new WorkCardDefinition(id, $"Card {index + 1}", index + 1, new WallVector(2, 2)));

  public static IEnumerable<WorkCardDefinition> GenerateTestCards(IEnumerable<string> ids)
    => GenerateTestCards(ids.Select(Guid.Parse));

  public static IEnumerable<WorkCardDefinition> GenerateTestCards(int count = 5)
    => GenerateTestCards(Enumerable.Range(1, count).Select(_ => Guid.NewGuid()));

  [FixtureGeneration(FixtureSerializerKind.Json, "match-new.json")]
  public static MatchEngine CreateNewMatchFixture() =>
    new(
      new WallVector(5, 5),
      [
        new Team(
          "Team 1",
          new Player(0, "Player 1", GenerateTestCards([_fixtureTestCardIds[0], _fixtureTestCardIds[1], _fixtureTestCardIds[0]]), 4)
        ),
        new Team(
          "Team 2",
          new Player(1, "Player 2", GenerateTestCards([_fixtureTestCardIds[0], _fixtureTestCardIds[1], _fixtureTestCardIds[2]]))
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
          "Team 1",
          new Player(99, "player 1", GenerateTestCards(_fixtureTestCardIds[..(_fixtureTestCardIds.Length / 2)]))
        ),
        new Team(
          "Team 2",
          new Player(34, "player 2", GenerateTestCards(_fixtureTestCardIds[(_fixtureTestCardIds.Length / 2)..]), 5)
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

public class TestCardRepository(IEnumerable<string> guids) :
  Dictionary<Guid, CardDefinition>(
    guids
      .Select((guid, i) => new WorkCardDefinition(Guid.Parse(guid), $"Card {i + 1}", i + 1, new WallVector(2, 2)))
      .ToDictionary(c => c.Id, c => (CardDefinition)c)
    ),
  IReadOnlyCardRepository {
  public ValueTask<CardDefinition> Get(Guid id, CancellationToken ct = default) => ValueTask.FromResult(this[id]);

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default) => ValueTask.FromResult(ContainsKey(id));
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
