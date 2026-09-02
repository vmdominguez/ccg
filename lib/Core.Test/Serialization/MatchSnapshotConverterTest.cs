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
    var dto = MatchSnapshotConverter.ToSnapshot(
      TestUtils.CreateNewMatchFixture(),
      CommandConverter
    );

    return Verify(dto);
  }

  [Fact]
  public async Task GivenMatchStarted_ToDto_MatchesSnapshot() {
    var dto = MatchSnapshotConverter.ToSnapshot(
      await TestUtils.CreateMatchStartedFixture(),
      CommandConverter
    );

    await Verify(dto);
  }
}
