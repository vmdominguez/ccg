using MessagePack;
using MessagePack.Formatters;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class PlayerSnapshotFormatter : IMessagePackFormatter<PlayerSnapshot?> {
  public static PlayerSnapshot Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) {
    var count = reader.ReadArrayHeader();
    if (count != 4) {
      throw new InvalidOperationException($"Expected 4 elements for PlayerSnapshot but found {count}.");
    }

    var playerId = reader.ReadInt32();
    var name = reader.ReadString() ?? throw new InvalidOperationException("Player snapshot name was null.");
    var initialCards = MessagePackSerializer.Deserialize<List<Guid>>(ref reader, options)
      ?? throw new InvalidOperationException("Player initial cards were null.");
    var baseAp = reader.ReadInt32();

    return new PlayerSnapshot(playerId, name, initialCards, baseAp);
  }

  PlayerSnapshot? IMessagePackFormatter<PlayerSnapshot?>.Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) => Deserialize(ref reader, options);

  public static void Serialize(ref MessagePackWriter writer, PlayerSnapshot value, MessagePackSerializerOptions options) {
    writer.WriteArrayHeader(4);
    writer.Write(value.PlayerId);
    writer.Write(value.Name);
    MessagePackSerializer.Serialize(ref writer, value.InitialCards.ToList(), options);
    writer.Write(value.BaseAP);
  }

  void IMessagePackFormatter<PlayerSnapshot?>.Serialize(ref MessagePackWriter writer, PlayerSnapshot? value, MessagePackSerializerOptions options) {
    if (value is null) {
      writer.WriteNil();
      return;
    }

    Serialize(ref writer, value, options);
  }
}
