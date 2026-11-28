using System.Collections;
using System.Collections.Generic;
using Godot;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestCardCollection : Resource, IReadOnlyList<TestCard> {
  [Export]
  public TestCard[] Items { get; set; } = [];

  public TestCard this[int index] => Items[index];

  public int Count => Items.Length;

  public IEnumerator<TestCard> GetEnumerator() => new List<TestCard>(Items).GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => Items.GetEnumerator();

  public static TestCardCollection Shared => GD.Load<TestCardCollection>("res://testdata/test_cards.tres");
}
