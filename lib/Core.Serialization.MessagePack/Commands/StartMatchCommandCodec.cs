using MessagePack;
using MessagePack.Formatters;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization.Commands;

namespace vmd.ccg.Core.Serialization.MessagePack.Commands;

public class StartMatchCommandCodec : ICommandCodec, IMessagePackFormatter<StartMatchCommand?> {
  public string CommandId => StartMatchCommand.CommandId;

  public int Version => 1;

  public StartMatchCommand? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) {
    return Deserialize([]) as StartMatchCommand;
  }

  public ICommand Deserialize(byte[] payload) {
    return new StartMatchCommand();
  }

  public void Serialize(ref MessagePackWriter writer, StartMatchCommand? value, MessagePackSerializerOptions options) {
    if (value is null) {
      writer.WriteNil();
      return;
    }

    MessagePackSerializer.Serialize(ref writer, Serialize(value), options);
  }

  public byte[] Serialize(ICommand command) {
    return [];
  }
}
