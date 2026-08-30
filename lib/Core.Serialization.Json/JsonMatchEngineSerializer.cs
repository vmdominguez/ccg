using System.Text;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Json.Commands;

namespace vmd.ccg.Core.Serialization.Json;

public sealed class JsonMatchEngineSerializer(Encoding? encoding = null) {
  public Encoding Encoding => encoding ?? Encoding.UTF8;
  private readonly JsonCommandConverter converter = new(encoding);
  private readonly JsonMatchSnapshotCodec codec = new(encoding);

  public string ToJson(MatchEngine matchEngine) {
    var dto = MatchSnapshotConverter.ToDto(matchEngine, converter);
    var bytes = codec.Serialize(dto);
    return Encoding.GetString(bytes);
  }

  public Task<MatchEngine> FromJson(string json, IReadOnlyCardRepository repo, CancellationToken ct = default) {
    var bytes = Encoding.GetBytes(json);
    var dto = codec.Deserialize(bytes);

    return MatchSnapshotConverter.FromDto(dto, repo, converter, ct);
  }
}
