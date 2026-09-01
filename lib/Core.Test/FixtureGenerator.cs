using System.Reflection;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization.Json;
using vmd.ccg.Core.Serialization.MessagePack;

namespace vmd.ccg.Core.Test;

public static class FixtureGenerator {
  private static readonly string[] enablingValues = [
    "1",
    "true",
    "yes",
  ];

  public static string FixturePath => Path.Combine(
    Environment.GetEnvironmentVariable("FIXTURE_OUTPUT_DIR") ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..")),
    "Fixtures"
  );

  public static string RuntimeFixturePath => Path.Combine(
    AppContext.BaseDirectory,
    "Fixtures"
  );

  public static void MaybeRegenerate() {
    var shouldRegenerate = Environment.GetEnvironmentVariable("REGENERATE_FIXTURES");
    if (!enablingValues.Any(v => string.Equals(shouldRegenerate, v, StringComparison.OrdinalIgnoreCase)))
      return;

    var sourcePathRoot = Path.GetFullPath(FixturePath);
    var runtimePath = Path.GetFullPath(RuntimeFixturePath);
    Directory.CreateDirectory(sourcePathRoot);
    Directory.CreateDirectory(runtimePath);

    foreach (var generation in DiscoverFixtureGenerators()) {
      var matchEngine = generation.Method.Invoke(null, null) switch {
        MatchEngine e => e,
        Task<MatchEngine> task => task.GetAwaiter().GetResult(),
        ValueTask<MatchEngine> valueTask => valueTask.GetAwaiter().GetResult(),
        _ => throw new InvalidOperationException($"Fixture generator '{generation.Method.Name}' must return Task<MatchEngine> or ValueTask<MatchEngine>."),
      };

      var sourcePath = Path.Combine(sourcePathRoot, generation.Attribute.FileName);
      var runtimeTargetPath = Path.Combine(runtimePath, generation.Attribute.FileName);

      switch (generation.Attribute.SerializerKind) {
        case FixtureSerializerKind.Json:
          var json = new JsonMatchEngineSerializer().ToJson(matchEngine);
          File.WriteAllText(sourcePath, json);
          File.WriteAllText(runtimeTargetPath, json);
          break;
        case FixtureSerializerKind.MessagePack:
          var bytes = MessagePackMatchEngineSerializer.Serialize(matchEngine);
          File.WriteAllBytes(sourcePath, bytes);
          File.WriteAllBytes(runtimeTargetPath, bytes);
          break;
        default:
          throw new NotSupportedException($"Unsupported fixture serializer kind: {generation.Attribute.SerializerKind}");
      }
    }
  }

  private static IEnumerable<(MethodInfo Method, FixtureGenerationAttribute Attribute)> DiscoverFixtureGenerators() {
    return AppDomain.CurrentDomain
      .GetAssemblies()
      .SelectMany(static assembly => assembly.GetTypes())
      .SelectMany(static type => type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance))
      .SelectMany(static method => method.GetCustomAttributes<FixtureGenerationAttribute>()
        .Select(attribute => (Method: method, Attribute: attribute))
      );
  }
}
