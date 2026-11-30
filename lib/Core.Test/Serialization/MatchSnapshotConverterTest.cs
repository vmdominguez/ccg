using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Triggers;
using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Core.Test.Serialization;

public class MatchSnapshotConverterTest {
  [Fact]
  public Task GivenNewMatch_ToDto_MatchesSnapshot() {
    var dto = MatchSnapshotConverter.ToSnapshot(TestUtils.CreateNewMatchFixture());

    return Verify(dto);
  }

  [Fact]
  public Task GivenMatchStarted_ToDto_MatchesSnapshot() {
    var dto = MatchSnapshotConverter.ToSnapshot(TestUtils.CreateMatchStartedFixture());

    return Verify(dto);
  }

  [Fact]
  public async Task GivenMatchStartedSnapshot_FromDto_MatchesSnapshot() {
    var cardIds = Enumerable.Range(0, 10).ToList();

    var snapshot = new MatchSnapshot(
      1,
      [new WallVector(2, 2), new WallVector(3, 3)],
      [
        new TeamSnapshot(1, [new PlayerSnapshot(1, cardIds[..(cardIds.Count / 2)], 3)]),
        new TeamSnapshot(2, [new PlayerSnapshot(2, cardIds[(cardIds.Count / 2)..], 3)]),
      ],
      [new TriggerSnapshot(MatchPointWinCondition.TriggerId, new Dictionary<string, object>() { ["matchPoint"] = 33 })],
      [
        new CommandSnapshot(StartMatchCommand.CommandId, new Dictionary<string, object>()),
        new CommandSnapshot(PlayCardCommand.CommandId, new Dictionary<string, object>() {
          ["playerId"] = 1,
          ["cardIndex"] = 2,
          ["argsId"] = PlayWorkCardArgs.ArgsId,
          ["args"] = new Dictionary<string, object>() {
            ["wallSectionIndex"] = 1,
            ["position"] = new Dictionary<string, object>() { ["x"] = 0, ["y"] = 0, },
          },
        }),
      ]
    );

    var match = await MatchSnapshotConverter.FromSnapshot(
      snapshot,
      new TestCardRepository(cardIds),
      TestContext.Current.CancellationToken
    );

    await Verify(match);
  }
}
