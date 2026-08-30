using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;
using vmd.ccg.Core.Serialization.Commands;

namespace vmd.ccg.Core.Test.Serialization;

public class MatchSnapshotConverterTest {
  private class TestCommandCodecRegistry : ICommandCodecRegistry {
    private class TestCommandCodec(string commandId, int version) : ICommandCodec {
      public string CommandId => commandId;

      public int Version => version;

      public ICommand Deserialize(byte[] payload) {
        return new StartMatchCommand();
      }

      public byte[] Serialize(ICommand command) {
        return [];
      }
    }

    public bool TryGetValue(string commandId, out ICommandCodec value) {
      return TryGetValue(commandId, 1, out value);
    }

    public bool TryGetValue(string commandId, int version, out ICommandCodec value) {
      value = new TestCommandCodec(commandId, version);
      return true;
    }
  }

  private static readonly CommandConverter CommandConverter = new(new TestCommandCodecRegistry());

  [Fact]
  public Task GivenNewMatch_ToDto_MatchesSnapshot() {
    var card1 = new TestCard(Guid.NewGuid(), "Card 1", 1);
    var card2 = new TestCard(Guid.NewGuid(), "Card 2", 2);
    var card3 = new TestCard(Guid.NewGuid(), "Card 3", 3);

    var dto = MatchSnapshotConverter.ToDto(
      new MatchEngine(
        new Core.Match.Match(
          new Player(new PlayerId(1), "Player 1", [card1, card2, card1]),
          new Player(new PlayerId(2), "Player 2", [card3, card2, card1])
        )
      ),
      CommandConverter
    );

    return Verify(dto);
  }

  [Fact]
  public async Task GivenMatchStarted_ToDto_MatchesSnapshot() {
    var matchEngine = TestMatch.CreateMatchEngine(5);
    await matchEngine.ExecuteCommand(new StartMatchCommand());

    var dto = MatchSnapshotConverter.ToDto(matchEngine, CommandConverter);

    await Verify(dto);
  }
}
