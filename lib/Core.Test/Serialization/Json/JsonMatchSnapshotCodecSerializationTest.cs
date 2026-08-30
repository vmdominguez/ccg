using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;
using vmd.ccg.Core.Serialization.Json;

namespace vmd.ccg.Core.Test.Serialization;

public class JsonMatchSnapshotCodecSerializationTest {
  private readonly JsonMatchSnapshotCodec codec = new();

  [Fact]
  public Task GivenNewMatch_WhenSerialized_MatchesSnapshot() {
    var cardId1 = Guid.NewGuid();
    var cardId2 = Guid.NewGuid();
    var cardId3 = Guid.NewGuid();

    var dto = new MatchSnapshot(
      1,
      new MatchDto(
        [
          new PlayerDto(1, "Player 1", [cardId1, cardId2, cardId1], 30, 2),
          new PlayerDto(2, "Player 2", [cardId3, cardId2, cardId1], 30, 2),
        ],
        12
      ),
      []
    );
    var bytes = codec.Serialize(dto);

    return VerifyJson(codec.Encoding.GetString(bytes));
  }

  [Fact]
  public async Task GivenMatchStarted_WhenSerialized_MatchesSnapshot() {
    var cardIds = new Guid[10];
    for (var i = 0; i < cardIds.Length; i++) {
      cardIds[i] = Guid.NewGuid();
    }

    var dto = new MatchSnapshot(
      1,
      new MatchDto(
        [
          new PlayerDto(0, "player 1", cardIds[..5], 30, 2),
          new PlayerDto(1, "player 2", cardIds[5..], 30, 2),
        ],
        12
      ),
      [new CommandDto("vmd.ccg.Core.Match.Commands.StartMatchCommand", new StartMatchCommand())]
    );

    var bytes = codec.Serialize(dto);

    await VerifyJson(codec.Encoding.GetString(bytes));
  }
}
