using MessagePack;
using MessagePack.Formatters;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class CommandDtoFormatter : IMessagePackFormatter<CommandSnapshot?> {
  public static CommandSnapshot Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) {
    var count = reader.ReadArrayHeader();
    if (count != 3) {
      throw new InvalidOperationException($"Expected 3 elements for CommandDto but found {count}.");
    }

    var commandId = reader.ReadString() ?? throw new InvalidOperationException("CommandDto command ID was null.");
    var version = reader.ReadInt32();
    var payload = MessagePackSerializer.Deserialize<byte[]>(ref reader, options)
      ?? throw new InvalidOperationException("Command payload was null.");

    return new CommandSnapshot(commandId, version, payload);
  }

  CommandSnapshot? IMessagePackFormatter<CommandSnapshot?>.Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) => Deserialize(ref reader, options);

  public static void Serialize(ref MessagePackWriter writer, CommandSnapshot value, MessagePackSerializerOptions options) {
    writer.WriteArrayHeader(3);
    writer.Write(value.CommandId);
    writer.Write(value.Version);
    MessagePackSerializer.Serialize(ref writer, value.Payload, options);
  }

  void IMessagePackFormatter<CommandSnapshot?>.Serialize(ref MessagePackWriter writer, CommandSnapshot? value, MessagePackSerializerOptions options) {
    if (value is null) {
      writer.WriteNil();
      return;
    }

    Serialize(ref writer, value, options);
  }
}
