using System.Diagnostics.CodeAnalysis;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Serialization.Commands;

/// <summary>
/// Interface for serializing/deserializing <see cref="ICommand"/> into/from arbitrary format.
/// </summary>
public interface ICommandCodec {
  /// <summary>
  /// Id of the command this codec is responsible for serializing.
  /// </summary>
  string CommandId { get; }
  int Version { get; }
  byte[] Serialize(ICommand command);
  ICommand Deserialize(byte[] payload);
}

public interface ICommandCodecRegistry {
  /// <param name="commandId"></param>
  /// <param name="value"></param>
  /// <returns>The <see cref="ICommandCodec"/> supporting the latest version available for <paramref name="commandId"/>.</returns>
  bool TryGetValue(string commandId, [MaybeNullWhen(false)] out ICommandCodec value);
  bool TryGetValue(string commandId, int version, [MaybeNullWhen(false)] out ICommandCodec value);
}
