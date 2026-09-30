using System.Runtime.CompilerServices;
using DiffEngine;
using VerifyTests;

namespace vmd.ccg.Godot.Test;

public static class VerifyInitialization {
  [ModuleInitializer]
  public static void Init() {
    DiffTools.UseOrder(DiffTool.DiffEngineViewer);
    VerifyImageSharp.Initialize();
  }
}
