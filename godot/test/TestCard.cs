using System;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestCard : Resource {
  public enum CardDefinitionKind {
    Work,
    Props,
    ReduceWorkCost,
  }

  [Export] public string Name { get; set; } = "Test Card";
  [Export] public CardDefinitionKind Kind { get; set; }
  [Export] public int BaseCost { get; set; }
  [Export] public Texture2D Art { get; set; } = GD.Load<Texture2D>("res://art/img/card-art-placeholder.png");
  [Export] public string? Description { get; set; }
  [Export] public global::Godot.Collections.Dictionary<string, Variant>? Args { get; set; }
  [Export] public global::Godot.Collections.Dictionary<string, Resource>? Resources { get; set; }

  public T GetArg<[MustBeVariant] T>(string key)
    => Args is not null && Args.TryGetValue(key, out var variantValue) ? variantValue.As<T>()
      : throw new InvalidOperationException($"Cannot find arg with key {key} of type {typeof(T)}");
  public T? GetResource<T>(string key) where T : Resource
    => Resources is not null && Resources.TryGetValue(key, out var resource) && resource is T tResource ? tResource : null;

  public CardData CardData => field ??= Kind switch {
    CardDefinitionKind.Work => new WorkCardData(Name, Art, BaseCost, GetArg<Vector2I>("size")),
    _ => new CardData(Name, Art, BaseCost, Description),
  };

  public MatchWork? MatchWork => field ??= Kind switch {
    CardDefinitionKind.Work => new(Art, GetResource<WorkData>("work")),
    _ => null,
  };

  public CardDefinition CardDefinition(int id) => Kind switch {
    CardDefinitionKind.Work => new WorkCardDefinition(id, BaseCost, GetArg<Vector2I>("size").ToWallVector()),
    CardDefinitionKind.Props => new PropsCardDefinition(id, BaseCost, GetArg<int>("score_delta")),
    CardDefinitionKind.ReduceWorkCost => new ReduceWorkCardCostCardDefinition(id, BaseCost, GetArg<int>("reduction")),
    _ => throw new InvalidOperationException($"Cannot convert a {nameof(TestCard)} with {nameof(Kind)} {Kind} to {nameof(CardDefinition)}"),
  };
}
