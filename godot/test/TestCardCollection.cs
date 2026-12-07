using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestCardCollection : Resource, IReadOnlyList<TestCardData> {
  [Export]
  public TestCardData[] Items { get; set; } = [];

  public TestCardData this[int index] => Items[index];

  public int Count => Items.Length;

  public IEnumerator<TestCardData> GetEnumerator() => new List<TestCardData>(Items).GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => Items.GetEnumerator();

  public static TestCardCollection Shared => GD.Load<TestCardCollection>("res://testdata/test_cards.tres");

  public IReadOnlyDictionary<int, CardViewModel> Cards => Items.Index().ToDictionary(
    pair => pair.Index,
    pair => pair.Item.CardData
  );

  public IReadOnlyDictionary<int, WorkViewModel> Works => Items.Index()
    .SelectMany(pair => pair.Item.MatchWork is { } work
      ? [(pair.Index, Work: work)]
      : Enumerable.Empty<(int Index, WorkViewModel Work)>())
    .ToDictionary(pair => pair.Index, pair => pair.Work);
}
