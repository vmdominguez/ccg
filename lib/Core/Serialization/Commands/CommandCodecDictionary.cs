using System.Diagnostics.CodeAnalysis;

namespace vmd.ccg.Core.Serialization.Commands;

public class CommandCodecDictionary(IEnumerable<ICommandCodec> codecs) :
  Dictionary<Tuple<string, int>, ICommandCodec>(
  codecs.ToDictionary(codec => Tuple.Create(codec.CommandId, codec.Version))
  ),
  ICommandCodecRegistry {
  public bool TryGetValue(string commandId, [MaybeNullWhen(false)] out ICommandCodec value) {
    var latestVersionKey = Keys
      .Where(k => k.Item1 == commandId)
      .OrderBy(k => k.Item2)
      .LastOrDefault();

    if (latestVersionKey is null) {
      value = null;
      return false;
    }

    value = this[latestVersionKey];
    return true;
  }

  public bool TryGetValue(string commandId, int version, [MaybeNullWhen(false)] out ICommandCodec value) {
    return TryGetValue(Tuple.Create(commandId, version), out value);
  }
}

public class DictionaryCommandConverter(IEnumerable<ICommandCodec> codecs)
  : CommandConverter(new CommandCodecDictionary(codecs)) { }
