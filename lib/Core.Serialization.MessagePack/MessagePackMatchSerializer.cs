using MessagePack;
using MessagePack.Resolvers;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class MessagePackMatchSerializer : IMatchSnapshotCodec {
  private static readonly MessagePackSerializerOptions options = MessagePackSerializerOptions.Standard
    .WithResolver(
      CompositeResolver.Create(
        [
          new CommandDtoFormatter(),
          new PlayerSnapshotFormatter(),
          new TeamSnapshotFormatter(),
          new MatchSnapshotFormatter(),
        ],
        [
          StandardResolver.Instance,
        ]
      )
    );

  public static byte[] Serialize(Match.Match match) {
    var dto = MatchSnapshotConverter.ToSnapshot(match);
    return ToMessagePack(dto);
  }

  public static Task<Match.Match> Deserialize(
    byte[] bytes,
    IReadOnlyCardRepository repo,
    CancellationToken ct = default
  ) {
    var dto = FromMessagePack(bytes, ct);
    return MatchSnapshotConverter.FromSnapshot(dto, repo, ct);
  }

  public static byte[] ToMessagePack(MatchSnapshot snapshot)
    => MessagePackSerializer.Serialize(snapshot, options);
  public static MatchSnapshot FromMessagePack(
    byte[] bytes,
    CancellationToken ct = default
  ) => MessagePackSerializer.Deserialize<MatchSnapshot>(bytes, options, ct);

  public byte[] Serialize(MatchSnapshot snapshot) => ToMessagePack(snapshot);

  public MatchSnapshot Deserialize(ReadOnlySpan<byte> bytes) =>
    FromMessagePack(bytes.ToArray());
}
