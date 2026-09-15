using MessagePack;
using MessagePack.Formatters;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class MatchSnapshotFormatter : IMessagePackFormatter<MatchSnapshot?> {
  public static MatchSnapshot Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) {
    var count = reader.ReadArrayHeader();
    if (count != 4) {
      throw new InvalidOperationException($"Expected 4 elements for MatchSnapshot but found {count}.");
    }

    var version = reader.ReadInt32();
    var wallSectionCount = reader.ReadArrayHeader();
    var wallSectionSizes = new List<WallVector>(wallSectionCount);
    for (var i = 0; i < wallSectionCount; i++) {
      var wallSizeCount = reader.ReadArrayHeader();
      if (wallSizeCount != 2) {
        throw new InvalidOperationException($"Expected 2 elements for WallVector but found {wallSizeCount}.");
      }

      wallSectionSizes.Add(new WallVector(reader.ReadInt32(), reader.ReadInt32()));
    }
    var teams = MessagePackSerializer.Deserialize<List<TeamSnapshot>>(ref reader, options)
      ?? throw new InvalidOperationException("Match snapshot teams were null.");
    var commandLog = MessagePackSerializer.Deserialize<List<CommandSnapshot>>(ref reader, options)
      ?? throw new InvalidOperationException("Match snapshot command log was null.");

    return new MatchSnapshot(version, wallSectionSizes, teams, commandLog);
  }

  MatchSnapshot? IMessagePackFormatter<MatchSnapshot?>.Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) => Deserialize(ref reader, options);

  public static void Serialize(ref MessagePackWriter writer, MatchSnapshot value, MessagePackSerializerOptions options) {
    writer.WriteArrayHeader(4);
    writer.Write(value.Version);
    var wallSectionSizes = value.WallSectionSizes.ToList();
    writer.WriteArrayHeader(wallSectionSizes.Count);
    foreach (var wallSectionSize in wallSectionSizes) {
      writer.WriteArrayHeader(2);
      writer.Write(wallSectionSize.X);
      writer.Write(wallSectionSize.Y);
    }
    MessagePackSerializer.Serialize(ref writer, value.Teams.ToList(), options);
    MessagePackSerializer.Serialize(ref writer, value.CommandLog.ToList(), options);
  }

  void IMessagePackFormatter<MatchSnapshot?>.Serialize(ref MessagePackWriter writer, MatchSnapshot? value, MessagePackSerializerOptions options) {
    if (value is null) {
      writer.WriteNil();
      return;
    }

    Serialize(ref writer, value, options);
  }
}
