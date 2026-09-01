using System.Runtime.CompilerServices;

namespace vmd.ccg.Core.Test;

public static class ModuleInitializer {
  [ModuleInitializer]
  public static void Init() {
    VerifierSettings.IgnoreTrailingNewline();
    FixtureGenerator.MaybeRegenerate();
  }
}
