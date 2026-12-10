using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DiffEngine;
using Godot;
using VerifyTests;

namespace vmd.ccg.Godot.Test;

public static class VerifyInitialization {
  [ModuleInitializer]
  public static void Init() {
    DiffTools.UseOrder(DiffTool.DiffEngineViewer);
    VerifyImageSharp.Initialize(ssimThreshold: 0.999);
  }
}

public static class TestSnapshots {
  public static async Task VerifyObject(
    object value,
    string snapshotGroup,
    string snapshotName,
    [CallerFilePath] string sourceFile = "") {
    var snapshotDirectory = Path.GetFullPath(
      Path.Combine(Path.GetDirectoryName(sourceFile) ?? "", "snapshots", snapshotGroup));
    using var verifier = new InnerVerifier(snapshotDirectory, snapshotName);
    await verifier.Verify(value);
  }

  public static async Task VerifyViewport(
    Viewport viewport,
    string snapshotGroup,
    string snapshotName,
    double? ssimThreshold = null,
    // lets multiple test cases (e.g. of a parameterized test) verify against the same snapshot file
    bool allowSharedSnapshot = false,
    [CallerFilePath] string sourceFile = "") {
    await viewport.ToSignal(viewport.GetTree(), SceneTree.SignalName.ProcessFrame);
    if (DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Minimized) {
      // Claude:
      // ProcessFrame continuations run before the frame's deferred-call flush, so queued
      // CanvasItem redraws may not have reached the RenderingServer yet; wait one more frame.
      await viewport.ToSignal(viewport.GetTree(), SceneTree.SignalName.ProcessFrame);
      RenderingServer.ForceDraw(swapBuffers: false);
    }
    else {
      await viewport.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
    }

    using var godotImage = viewport.GetTexture().GetImage();
    var imageBuffer = godotImage.SavePngToBuffer();
    using var image = SixLabors.ImageSharp.Image.Load(imageBuffer);

    var snapshotDirectory = Path.GetFullPath(
      Path.Combine(SnapshotRoot(), snapshotGroup));
    VerifySettings? settings = null;
    if (ssimThreshold is { } threshold) {
      settings ??= new VerifySettings();
      settings.SsimThreshold(threshold);
    }
    if (allowSharedSnapshot) {
      settings ??= new VerifySettings();
      settings.DisableRequireUniquePrefix();
    }

    using var verifier = new InnerVerifier(snapshotDirectory, snapshotName, settings);
    await verifier.Verify(image);
  }

  private static string SnapshotRoot([CallerFilePath] string sourceFile = "")
    => Path.Combine(Path.GetDirectoryName(sourceFile) ?? "", "snapshots");
}
