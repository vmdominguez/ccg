using System.Collections;

namespace vmd.ccg.Core;

public delegate T FromDictionary<T>(IDictionary dictionary);

public static class DictionaryExtensions {
  public static T Get<T>(this IDictionary dictionary, object key) {
    ArgumentNullException.ThrowIfNull(dictionary);
    ArgumentNullException.ThrowIfNull(key);

    if (dictionary.Contains(key) && dictionary[key] is T t) {
      return t;
    }

    throw new ArgumentException("Dictionary did not contain the given key or value was not of the given type");
  }
}
