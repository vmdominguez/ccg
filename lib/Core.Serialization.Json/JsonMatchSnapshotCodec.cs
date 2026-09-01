namespace vmd.ccg.Core.Serialization.Json;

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

  public MatchSnapshot Deserialize(ReadOnlySpan<byte> bytes) {
    string json = Encoding.GetString(bytes);
    return JsonSerializer.Deserialize<MatchSnapshot>(json, options)
      ?? throw new InvalidOperationException("JSON deserialized as null value");
  }

  public byte[] Serialize(MatchSnapshot snapshot) {
    string json = JsonSerializer.Serialize(snapshot, options);

    return Encoding.GetBytes(json);
  }
}
