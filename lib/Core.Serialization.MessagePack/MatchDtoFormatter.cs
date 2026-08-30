using MessagePack;
using MessagePack.Formatters;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class MatchDtoFormatter : IMessagePackFormatter<MatchDto?> {
  public static MatchDto Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) {
    var count = reader.ReadArrayHeader();
    if (count != 2) {
      throw new InvalidOperationException($"Expected 2 elements for MatchDto but found {count}.");
    }

    var players = MessagePackSerializer.Deserialize<List<PlayerDto>>(ref reader, options)
      ?? throw new InvalidOperationException("Match players were null.");
    var maxPaintTurns = reader.ReadInt32();

    return new MatchDto(players, maxPaintTurns);
  }

  MatchDto? IMessagePackFormatter<MatchDto?>.Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) => Deserialize(ref reader, options);

  public static void Serialize(ref MessagePackWriter writer, MatchDto value, MessagePackSerializerOptions options) {
    writer.WriteArrayHeader(2);
    MessagePackSerializer.Serialize(ref writer, value.Players.ToList(), options);
    writer.Write(value.MaxPaintTurns);
  }

  void IMessagePackFormatter<MatchDto?>.Serialize(ref MessagePackWriter writer, MatchDto? value, MessagePackSerializerOptions options) {
    if (value is null) {
      writer.WriteNil();
      return;
    }

    Serialize(ref writer, value, options);
  }
}
