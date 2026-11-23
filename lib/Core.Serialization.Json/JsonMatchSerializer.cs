using System.Text;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Serialization.Json;

public sealed class JsonMatchSerializer(Encoding? encoding = null) {
  public Encoding Encoding => encoding ?? Encoding.UTF8;
  private readonly JsonMatchSnapshotCodec codec = new(encoding);

  public string ToJson(Match.MatchEngine match) {
    var dto = MatchSnapshotConverter.ToSnapshot(match);
    var bytes = codec.Serialize(dto);
    return Encoding.GetString(bytes);
  }

  public Task<Match.MatchEngine> FromJson(string json, IReadOnlyCardRepository repo, CancellationToken ct = default) {
    var bytes = Encoding.GetBytes(json);
    var dto = codec.Deserialize(bytes);

    return MatchSnapshotConverter.FromSnapshot(dto, repo, ct);
  }

  public static string ToJson(Match.MatchEngine match, Encoding? encoding = null)
    => new JsonMatchSerializer(encoding).ToJson(match);

  public static Task<Match.MatchEngine> FromJson(string json, IReadOnlyCardRepository repo, Encoding? encoding = null, CancellationToken ct = default)
    => new JsonMatchSerializer(encoding).FromJson(json, repo, ct);
}
