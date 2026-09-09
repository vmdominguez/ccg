using MessagePack;
using MessagePack.Resolvers;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Serialization.Commands;
using vmd.ccg.Core.Serialization.MessagePack.Commands;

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
  private static readonly CommandConverter commandConverter = new DictionaryCommandConverter([
    new StartMatchCommandCodec(),
  ]);

  public static byte[] Serialize(Match.Match match) {
    var dto = MatchSnapshotConverter.ToSnapshot(match, commandConverter);
    return ToMessagePack(dto);
  }

  public static Task<Match.Match> Deserialize(
    byte[] bytes,
    IReadOnlyCardRepository repo,
    CancellationToken ct = default
  ) {
    var dto = FromMessagePack(bytes, ct);
    return MatchSnapshotConverter.FromSnapshot(dto, repo, commandConverter, ct);
  }

  private static byte[] ToMessagePack(MatchSnapshot snapshot)
    => MessagePackSerializer.Serialize(snapshot, options);
  private static MatchSnapshot FromMessagePack(
    byte[] bytes,
    CancellationToken ct = default
  ) => MessagePackSerializer.Deserialize<MatchSnapshot>(bytes, options, ct);

  byte[] IMatchSnapshotCodec.Serialize(MatchSnapshot snapshot) => ToMessagePack(snapshot);

  MatchSnapshot IMatchSnapshotCodec.Deserialize(ReadOnlySpan<byte> bytes) =>
    FromMessagePack(bytes.ToArray());
}
