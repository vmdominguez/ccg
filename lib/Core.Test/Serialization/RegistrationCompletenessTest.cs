using System.Reflection;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Core.Test.Serialization;

public class RegistrationCompletenessTest {
  [Fact]
  public void AllCommands_AreRegistered() {
    AssertRegistryComplete(MatchSnapshotConverter.CommandRegistry, "CommandId");
  }

  [Fact]
  public void AllInitialTriggers_AreRegistered() {
    AssertRegistryComplete(MatchSnapshotConverter.InitialTriggerRegistry, "TriggerId");
  }

  [Fact]
  public void AllPlayCardArgs_AreRegistered() {
    AssertRegistryComplete(PlayCardCommand.ArgsRegistry, "ArgsId");
  }

  private static void AssertRegistryComplete<T>(
    IReadOnlyDictionary<string, FromDictionary<T>> registry,
    string idFieldName
  ) {
    var implementations = typeof(T).Assembly.GetTypes()
      .Where(type => !type.IsAbstract && !type.IsInterface && typeof(T).IsAssignableFrom(type))
      .OrderBy(type => type.FullName)
      .ToArray();

    Assert.NotEmpty(implementations);

    var ids = new Dictionary<string, Type>(StringComparer.Ordinal);
    foreach (var type in implementations) {
      var field = type.GetField(idFieldName, BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
      Assert.NotNull(field);
      Assert.True(
        field.IsLiteral && !field.IsInitOnly && field.FieldType == typeof(string),
        $"{type.FullName}.{idFieldName} must be a public const string."
      );

      var id = Assert.IsType<string>(field.GetRawConstantValue());
      Assert.False(string.IsNullOrWhiteSpace(id), $"{type.FullName}.{idFieldName} must not be empty.");
      Assert.True(ids.TryAdd(id, type), $"Duplicate {idFieldName} '{id}' on {type.FullName}.");
    }

    Assert.Equal(
      ids.Keys.OrderBy(id => id, StringComparer.Ordinal),
      registry.Keys.OrderBy(id => id, StringComparer.Ordinal)
    );
  }
}
