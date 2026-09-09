using System.Text;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Serialization.Json.Commands;

namespace vmd.ccg.Core.Serialization.Json;

public sealed class JsonMatchSerializer(Encoding? encoding = null) {
  public Encoding Encoding => encoding ?? Encoding.UTF8;
  private readonly JsonCommandConverter converter = new(encoding);
  private readonly JsonMatchSnapshotCodec codec = new(encoding);

  public string ToJson(Match.Match match) {
    var dto = MatchSnapshotConverter.ToSnapshot(match, converter);
    var bytes = codec.Serialize(dto);
    return Encoding.GetString(bytes);
  }

  public Task<Match.Match> FromJson(string json, IReadOnlyCardRepository repo, CancellationToken ct = default) {
    var bytes = Encoding.GetBytes(json);
    var dto = codec.Deserialize(bytes);

    return MatchSnapshotConverter.FromSnapshot(dto, repo, converter, ct);
  }
}
