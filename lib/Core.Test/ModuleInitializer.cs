using System.Runtime.CompilerServices;
using DiffEngine;

namespace vmd.ccg.Core.Test;

public static class ModuleInitializer {
  [ModuleInitializer]
  public static void Init() {
    DiffTools.UseOrder(DiffTool.DiffEngineViewer);
    VerifierSettings.IgnoreTrailingNewline();
    VerifierSettings.DontIgnoreEmptyCollections();
    VerifierSettings.AddExtraSettings(_ =>
      _.DefaultValueHandling = Argon.DefaultValueHandling.Include
    );
    VerifierSettings.RegisterFileConverter<Core.Match.MatchEngine>(MatchConverter.Convert);
    VerifyImageSharp.Initialize();
    FixtureGenerator.MaybeRegenerate();
  }
}
