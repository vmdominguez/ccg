using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestCardCollection : Resource, IReadOnlyList<TestCard> {
  [Export]
  public TestCard[] Items {
    get;
    set {
      if (value.Select(c => c.Id).Distinct().Count() != value.Length) {
        GD.PushWarning($"${nameof(TestCard)}s in {nameof(TestCardCollection)}.{nameof(Items)} must have unique Ids.");
        return;
      }

      field = value;
    }
  } = [];

  public TestCard this[int index] => Items[index];

  public int Count => Items.Length;

  public IEnumerator<TestCard> GetEnumerator() => new List<TestCard>(Items).GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => Items.GetEnumerator();

  public static TestCardCollection Shared => GD.Load<TestCardCollection>("res://testdata/test_cards.tres");
}
