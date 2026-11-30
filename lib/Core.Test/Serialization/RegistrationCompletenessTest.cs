using System.Collections;
using System.Reflection;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Core.Test.Serialization;

public class RegistrationCompletenessTest {
  [Fact]
  public void AllCommands_AreRegistered() {
    var (_, Keys) = GetInternalRegistry(typeof(MatchSnapshotConverter), "CommandRegistry");
    AssertRegistryComplete(typeof(ICommand), Keys, "CommandId");
  }

  [Fact]
  public void AllInitialTriggers_AreRegistered() {
    var (RegisteredType, Keys) = GetInternalRegistry(typeof(MatchSnapshotConverter), "InitialTriggerRegistry");
    AssertRegistryComplete(RegisteredType, Keys, "TriggerId");
  }

  [Fact]
  public void AllPlayCardArgs_AreRegistered() {
    var (RegisteredType, Keys) = GetInternalRegistry(typeof(PlayCardCommand), "ArgsRegistry");
    AssertRegistryComplete(RegisteredType, Keys, "ArgsId");
  }

  private static (Type RegisteredType, IEnumerable<string> Keys) GetInternalRegistry(
    Type declaringType,
    string propertyName
  ) {
    var property = declaringType.GetProperty(propertyName, BindingFlags.Static | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException($"Non-public property '{declaringType.FullName}.{propertyName}' was not found.");
    var registry = property.GetValue(null)
      ?? throw new InvalidOperationException($"Non-public property '{declaringType.FullName}.{propertyName}' returned null.");
    var registryTypeArguments = property.PropertyType.GetGenericArguments();
    if (registryTypeArguments.Length != 2 || !registryTypeArguments[1].IsGenericType) {
      throw new InvalidOperationException($"Non-public property '{declaringType.FullName}.{propertyName}' was not a supported registry.");
    }

    var registeredType = registryTypeArguments[1].GetGenericArguments().Single();
    var keys = property.PropertyType.GetProperty("Keys")?.GetValue(registry) as IEnumerable
      ?? throw new InvalidOperationException($"Non-public property '{declaringType.FullName}.{propertyName}' did not expose registry keys.");

    return (registeredType, keys.Cast<object>().Select(key => key as string
      ?? throw new InvalidOperationException($"Registry '{declaringType.FullName}.{propertyName}' contained a non-string key.")).ToArray());
  }

  private static void AssertRegistryComplete(
    Type registeredType,
    IEnumerable<string> registryKeys,
    string idFieldName
  ) {
    var implementations = registeredType.Assembly.GetTypes()
      .Where(type => !type.IsAbstract && !type.IsInterface && registeredType.IsAssignableFrom(type))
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
      registryKeys.OrderBy(id => id, StringComparer.Ordinal)
    );
  }
}
