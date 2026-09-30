using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;

namespace vmd.ccg.Godot;

#pragma warning disable CA2255
/// <summary>
/// Needed to avoid https://github.com/godotengine/godot/issues/78513.
///
/// Uses private APIs, so needs to be re-evaluated when .NET version changes.
/// </summary>
internal static class SystemTextJsonUnloadCleanup {
  [ModuleInitializer]
  internal static void Register() {
    var loadContext = AssemblyLoadContext.GetLoadContext(typeof(SystemTextJsonUnloadCleanup).Assembly);
    if (loadContext?.IsCollectible != true) {
      return;
    }

    loadContext.Unloading += static _ => {
      var updateHandlerType = typeof(JsonSerializerOptions).Assembly.GetType(
        "System.Text.Json.JsonSerializerOptionsUpdateHandler"
      );
      var clearCacheMethod = updateHandlerType?.GetMethod(
        "ClearCache",
        BindingFlags.Static | BindingFlags.Public
      );
      clearCacheMethod?.Invoke(null, [null]);
    };
  }
}
#pragma warning restore CA2255
