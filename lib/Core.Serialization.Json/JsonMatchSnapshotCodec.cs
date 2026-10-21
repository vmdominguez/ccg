namespace vmd.ccg.Core.Serialization.Json;

using System.Collections;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

public class JsonMatchSnapshotCodec(Encoding? encoding = null) : IMatchSnapshotCodec {
  public Encoding Encoding => encoding ?? Encoding.UTF8;
  private readonly JsonSerializerOptions options = new() {
    WriteIndented = true,
    Converters = { new ByteArrayConverter(encoding ?? Encoding.UTF8) }
  };

  private class ByteArrayConverter(Encoding encoding) : JsonConverter<byte[]> {
    public override byte[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
      if (reader.TokenType == JsonTokenType.String) {
        return encoding.GetBytes(reader.GetString()!);
      }

      if (reader.TokenType == JsonTokenType.Null) {
        return [];
      }

      using var document = JsonDocument.ParseValue(ref reader);
      return encoding.GetBytes(document.RootElement.GetRawText());
    }

    public override void Write(Utf8JsonWriter writer, byte[] value, JsonSerializerOptions options) {
      if (value.Length == 0) {
        writer.WriteNullValue();
        return;
      }

      using var document = JsonDocument.Parse(value);
      document.RootElement.WriteTo(writer);
    }
  }

  private static IDictionary ConvertPayload(IDictionary payload) => payload.Keys
    .Cast<object>()
    .ToDictionary(
      key => ConvertJsonValue(key)!,
      key => ConvertJsonValue(payload[key])
    );

  private static object? ConvertJsonValue(object? value) {
    if (value is not JsonElement element) {
      return value;
    }

    return element.ValueKind switch {
      JsonValueKind.Object => element.EnumerateObject()
        .ToDictionary(property => property.Name, property => ConvertJsonValue(property.Value)),
      JsonValueKind.Array => element.EnumerateArray()
        .Select(item => ConvertJsonValue(item))
        .ToList(),
      JsonValueKind.String => element.GetString()!,
      JsonValueKind.Number when element.TryGetInt32(out var integer) => integer,
      JsonValueKind.Number when element.TryGetInt64(out var longValue) => longValue,
      JsonValueKind.Number => element.GetDouble(),
      JsonValueKind.True => true,
      JsonValueKind.False => false,
      JsonValueKind.Null => null,
      _ => throw new JsonException($"Unsupported JSON value kind: {element.ValueKind}")
    };
  }

  public MatchSnapshot Deserialize(ReadOnlySpan<byte> bytes) {
    string json = Encoding.GetString(bytes);
    var snapshot = JsonSerializer.Deserialize<MatchSnapshot>(json, options)
      ?? throw new InvalidOperationException("JSON deserialized as null value");

    return snapshot with {
      CommandLog = snapshot.CommandLog.Select(command => command with { Payload = ConvertPayload(command.Payload) }),
      InitialTriggers = snapshot.InitialTriggers.Select(trigger => trigger with { Payload = ConvertPayload(trigger.Payload) })
    };
  }

  public byte[] Serialize(MatchSnapshot snapshot) {
    string json = JsonSerializer.Serialize(snapshot, options);

    return Encoding.GetBytes(json);
  }
}
