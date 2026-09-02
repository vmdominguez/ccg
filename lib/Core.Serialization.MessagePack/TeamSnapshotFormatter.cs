using MessagePack;
using MessagePack.Formatters;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class TeamSnapshotFormatter : IMessagePackFormatter<TeamSnapshot?> {
  public static TeamSnapshot Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) {
    var count = reader.ReadArrayHeader();
    if (count != 2) {
      throw new InvalidOperationException($"Expected 2 elements for TeamSnapshot but found {count}.");
    }

    var name = reader.ReadString() ?? throw new InvalidOperationException("Team snapshot name was null.");
    var players = MessagePackSerializer.Deserialize<List<PlayerSnapshot>>(ref reader, options)
      ?? throw new InvalidOperationException("Team snapshot players were null.");

    return new TeamSnapshot(name, players);
  }

  TeamSnapshot? IMessagePackFormatter<TeamSnapshot?>.Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) => Deserialize(ref reader, options);

  public static void Serialize(ref MessagePackWriter writer, TeamSnapshot value, MessagePackSerializerOptions options) {
    writer.WriteArrayHeader(2);
    writer.Write(value.Name);
    MessagePackSerializer.Serialize(ref writer, value.Players.ToList(), options);
  }

  void IMessagePackFormatter<TeamSnapshot?>.Serialize(ref MessagePackWriter writer, TeamSnapshot? value, MessagePackSerializerOptions options) {
    if (value is null) {
      writer.WriteNil();
      return;
    }

    Serialize(ref writer, value, options);
  }
}
