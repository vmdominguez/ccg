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
    var cardIds = Enumerable.Range(0, 10).Select(_ => Guid.NewGuid()).ToList();

    var snapshot = new MatchSnapshot(
      1,
      [new WallVector(2, 2), new WallVector(3, 3)],
      [
        new TeamSnapshot("Team 1", [new PlayerSnapshot(1, "Player 1", cardIds[..(cardIds.Count / 2)], 3)]),
        new TeamSnapshot("Team 2", [new PlayerSnapshot(2, "Player 2", cardIds[(cardIds.Count / 2)..], 3)]),
      ],
      [new TriggerSnapshot(MatchPointWinCondition.TriggerId, new MatchPointWinCondition(33).ToDictionary())],
      [
        new CommandSnapshot(StartMatchCommand.CommandId, (new StartMatchCommand() as ICommand).ToDictionary()),
        new CommandSnapshot(PlayCardCommand.CommandId, (new PlayCardCommand(1, 2, new PlayWorkCardArgs(1, new WallVector(0, 0))) as ICommand).ToDictionary()),
      ]
    );

    var match = await MatchSnapshotConverter.FromSnapshot(
      snapshot,
      new TestCardRepository(cardIds.Select(i => i.ToString())),
      TestContext.Current.CancellationToken
    );

    await Verify(match);
  }
}
