using System.Runtime.CompilerServices;
using DiffEngine;

namespace vmd.ccg.Core.Test;

public static class ModuleInitializer {
  [ModuleInitializer]
  public static void Init() {
    DiffTools.UseOrder(DiffTool.DiffEngineViewer);
    VerifierSettings.IgnoreTrailingNewline();
    VerifyImageSharp.Initialize();
    FixtureGenerator.MaybeRegenerate();
  }
}
