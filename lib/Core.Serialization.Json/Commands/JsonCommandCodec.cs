using System.Reflection;
using System.Text;
using System.Text.Json;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization.Commands;

namespace vmd.ccg.Core.Serialization.Json.Commands;

internal class JsonCommandCodec(Encoding encoding, string commandId, int version) : ICommandCodec {
  public record JsonCommandPayload(string Type, JsonElement Data);

  private static readonly Assembly CoreAssembly = typeof(ICommand).Assembly;

  private static Type ResolveCommandType(string typeName) {
    var type = CoreAssembly.GetType(typeName, throwOnError: false);
    if (type is not null) {
      return type;
    }

    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies()) {
      type = assembly.GetType(typeName, throwOnError: false);
      if (type is not null) {
        return type;
      }
    }

    throw new JsonException($"Could not find command Type {typeName} in the Core assembly");
  }

  private readonly Encoding _encoding = encoding;
  public string CommandId => commandId;

  public int Version => version;

  public ICommand Deserialize(byte[] payloadBytes) {
    string json = _encoding.GetString(payloadBytes);
    var payload = JsonSerializer.Deserialize<JsonCommandPayload>(json)
      ?? throw new JsonException("Could not deserialize command payload");

    Type commandType = ResolveCommandType(payload.Type);
    var command = JsonSerializer.Deserialize(payload.Data.GetRawText(), commandType)
      ?? throw new InvalidOperationException("JSON deserialized as null value");

    return (ICommand)command;
  }

  public byte[] Serialize(ICommand command) {
    var payload = new JsonCommandPayload(
      command.GetType().FullName ?? command.GetType().Name,
      JsonSerializer.SerializeToElement(command)
    );
    var json = JsonSerializer.Serialize(payload);
    return _encoding.GetBytes(json);
  }
}
