using MessagePack;
using MessagePack.Resolvers;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Commands;
using vmd.ccg.Core.Serialization.MessagePack.Commands;

namespace vmd.ccg.Core.Serialization.MessagePack;

public sealed class MessagePackMatchEngineSerializer : IMatchSnapshotCodec {
  private static readonly MessagePackSerializerOptions options = MessagePackSerializerOptions.Standard
    .WithResolver(
      CompositeResolver.Create(
        [
          new CommandDtoFormatter(),
          new PlayerDtoFormatter(),
          new MatchDtoFormatter(),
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

  public static byte[] Serialize(MatchEngine matchEngine) {
    var dto = MatchSnapshotConverter.ToDto(matchEngine, commandConverter);
    return ToMessagePack(dto);
  }

  public static Task<MatchEngine> Deserialize(
    byte[] bytes,
    IReadOnlyCardRepository repo,
    CancellationToken ct = default
  ) {
    var dto = FromMessagePack(bytes, ct);
    return MatchSnapshotConverter.FromDto(dto, repo, commandConverter, ct);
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
