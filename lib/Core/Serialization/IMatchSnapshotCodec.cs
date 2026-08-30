namespace vmd.ccg.Core.Serialization;

/// <summary>
/// A codec for serializing/deserializing <see cref="MatchSnapshot"/> into/from an arbitrary format.
/// </summary>
public interface IMatchSnapshotCodec {
  byte[] Serialize(MatchSnapshot snapshot);
  MatchSnapshot Deserialize(ReadOnlySpan<byte> bytes);
}
