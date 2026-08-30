using System.Text;
using vmd.ccg.Core.Serialization.Commands;

namespace vmd.ccg.Core.Serialization.Json.Commands;

internal sealed class JsonCommandConverter(Encoding? encoding = null) : CommandConverter(new JsonCodecRegistry(encoding)) {
  private class JsonCodecRegistry(Encoding? _encoding = null) : ICommandCodecRegistry {
    public bool TryGetValue(string key, out ICommandCodec value) {
      return TryGetValue(key, 1, out value);
    }
    public bool TryGetValue(string key, int version, out ICommandCodec value) {
      value = new JsonCommandCodec(_encoding ?? Encoding.UTF8, key, version);
      return true;
    }
  }
}
