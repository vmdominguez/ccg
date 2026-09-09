using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Core.Test.Serialization;

public class MatchSnapshotConverterTest {
  [Fact]
  public Task GivenNewMatch_ToDto_MatchesSnapshot() {
    var dto = MatchSnapshotConverter.ToSnapshot(TestUtils.CreateNewMatchFixture());

    return Verify(dto);
  }

  [Fact]
  public async Task GivenMatchStarted_ToDto_MatchesSnapshot() {
    var dto = MatchSnapshotConverter.ToSnapshot(await TestUtils.CreateMatchStartedFixture());

    await Verify(dto);
  }
}
