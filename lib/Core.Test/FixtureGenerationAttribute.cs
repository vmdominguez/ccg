namespace vmd.ccg.Core.Test;

public enum FixtureSerializerKind {
  Json,
  MessagePack,
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class FixtureGenerationAttribute(FixtureSerializerKind serializerKind, string fileName) : Attribute {
  public FixtureSerializerKind SerializerKind { get; } = serializerKind;
  public string FileName { get; } = fileName ?? throw new ArgumentNullException(nameof(fileName));
}
