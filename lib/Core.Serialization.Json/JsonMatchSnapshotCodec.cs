namespace vmd.ccg.Core.Serialization.Json;

using System.Text;
using System.Text.Json;

public class JsonMatchSnapshotCodec(Encoding? encoding = null) : IMatchSnapshotCodec {
  public Encoding Encoding => encoding ?? Encoding.UTF8;

  private static readonly JsonSerializerOptions options = new() { Converters = { new CommandDtoConverter() } };

  public MatchSnapshot Deserialize(ReadOnlySpan<byte> bytes) {
    string json = Encoding.GetString(bytes);
    return JsonSerializer.Deserialize<MatchSnapshot>(json, options)
      ?? throw new InvalidOperationException("JSON deserialized as null value");
  }

  public byte[] Serialize(MatchSnapshot snapshot) {
    string json = JsonSerializer.Serialize(snapshot);

    return Encoding.GetBytes(json);
  }
}
