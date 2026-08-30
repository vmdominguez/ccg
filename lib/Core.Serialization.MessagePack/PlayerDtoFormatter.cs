using MessagePack;
using MessagePack.Formatters;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class PlayerDtoFormatter : IMessagePackFormatter<PlayerDto?> {
  public static PlayerDto Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) {
    var count = reader.ReadArrayHeader();
    if (count != 5) {
      throw new InvalidOperationException($"Expected 5 elements for PlayerDto but found {count}.");
    }

    var playerId = reader.ReadInt32();
    var name = reader.ReadString() ?? throw new InvalidOperationException("Player name was null.");
    var initialCards = MessagePackSerializer.Deserialize<List<Guid>>(ref reader, options)
      ?? throw new InvalidOperationException("Player initial cards were null.");
    var initialHealth = reader.ReadInt32();
    var numWalls = reader.ReadInt32();

    return new PlayerDto(playerId, name, initialCards, initialHealth, numWalls);
  }

  PlayerDto? IMessagePackFormatter<PlayerDto?>.Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) => Deserialize(ref reader, options);

  public static void Serialize(ref MessagePackWriter writer, PlayerDto value, MessagePackSerializerOptions options) {
    writer.WriteArrayHeader(5);
    writer.Write(value.PlayerId);
    writer.Write(value.Name);
    MessagePackSerializer.Serialize(ref writer, value.InitialCards.ToList(), options);
    writer.Write(value.InitialHealth);
    writer.Write(value.NumWalls);
  }

  void IMessagePackFormatter<PlayerDto?>.Serialize(ref MessagePackWriter writer, PlayerDto? value, MessagePackSerializerOptions options) {
    if (value is null) {
      writer.WriteNil();
      return;
    }

    Serialize(ref writer, value, options);
  }
}
