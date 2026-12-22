using System;
using System.Collections;
using System.Linq;
using Godot;

namespace vmd.ccg.Godot;

public static class CollectionsExtensions {
  public static global::Godot.Collections.Dictionary ToGodot(this IDictionary source) {
    var result = new global::Godot.Collections.Dictionary();

    foreach (DictionaryEntry entry in source) {
      result[ToVariant(entry.Key)] = ToVariant(entry.Value);
    }

    return result;
  }

  private static Variant ToVariant(object? value) => value switch {
    null => default,
    string text => Variant.From(text),
    int number => Variant.From(number),
    IDictionary dictionary => Variant.From(dictionary.ToGodot()),
    _ => throw new ArgumentException($"Unsupported dictionary value type: {value.GetType().FullName}"),
  };

  public static IDictionary ToSystem(this global::Godot.Collections.Dictionary source) => source.ToDictionary(
    pair => pair.Key.Obj ?? throw new ArgumentException("Dictionary keys cannot be null"),
    pair => pair.Value.VariantType switch {
      Variant.Type.Dictionary => pair.Value.AsGodotDictionary().ToSystem(),
      // Godot stores integers as Int64; command snapshots use Int32.
      Variant.Type.Int when pair.Value.AsInt64() is >= int.MinValue and <= int.MaxValue => (object)pair.Value.AsInt32(),
      _ => pair.Value.Obj,
    }
  );
}
