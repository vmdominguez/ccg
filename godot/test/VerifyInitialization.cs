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
  public static async Task VerifyViewport(
    Viewport viewport,
    string snapshotGroup,
    string snapshotName,
    double? ssimThreshold = null,
    [CallerFilePath] string sourceFile = "") {
    await viewport.ToSignal(viewport.GetTree(), SceneTree.SignalName.ProcessFrame);
    await viewport.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

    using var godotImage = viewport.GetTexture().GetImage();
    var imageBuffer = godotImage.SavePngToBuffer();
    using var image = SixLabors.ImageSharp.Image.Load(imageBuffer);

    var snapshotDirectory = Path.GetFullPath(
      Path.Combine(SnapshotRoot(), snapshotGroup));
    VerifySettings settings = null;
    if (ssimThreshold is { } threshold) {
      settings = new VerifySettings();
      settings.SsimThreshold(threshold);
    }

    using var verifier = new InnerVerifier(snapshotDirectory, snapshotName, settings);
    await verifier.Verify(image);
  }

  private static string SnapshotRoot([CallerFilePath] string sourceFile = "") =>
  Path.Combine(Path.GetDirectoryName(sourceFile), "snapshots");
}
