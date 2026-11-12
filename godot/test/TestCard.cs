using System;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Godot.Cards.Data;

namespace vmd.ccg.Godot.Test;

[GlobalClass]
[Tool]
public partial class TestCard : Resource {
  public enum CardDefinitionKind {
    Work,
    Props,
  }

  [Export]
  public string Id {
    get;
    set {
      if (Guid.TryParse(value, out var valid)) {
        field = valid.ToString();
      }
      else {
        GD.PushWarning($"Invalid GUID \"{value}\". Value ignored.");
      }
    }
  } = Guid.Empty.ToString();
  public Guid CardDefinitionId {
    get => Guid.Parse(Id);
    set => Id = value.ToString();
  }
  [Export] public CardDefinitionKind Kind { get; set; }
  [Export] public int BaseCost { get; set; }
  [Export] public Texture2D? Art { get; set; }
  [Export] public global::Godot.Collections.Dictionary<string, Variant>? Args { get; set; }
  [Export] public global::Godot.Collections.Dictionary<string, Resource>? Resources { get; set; }

  public T GetArg<[MustBeVariant] T>(string key)
    => Args is not null && Args.TryGetValue(key, out var variantValue) ? variantValue.As<T>()
      : throw new InvalidOperationException($"Cannot find arg with key {key} of type {typeof(T)}");
  public T? GetResource<T>(string key) where T : Resource
    => Resources is not null && Resources.TryGetValue(key, out var resource) && resource is T tResource ? tResource : null;

  public CardData CardData {
    get {
      if (field is null) {
        var cardData = Kind switch {
          CardDefinitionKind.Work => new WorkCardData() {
            Name = GetArg<string>("name"),
            Size = GetArg<Vector2I>("size"),
          },
          CardDefinitionKind.Props => new CardData() {
            Name = CardDefinition.Name,
            Description = ((PropsCardDefinition)CardDefinition).Description,
          },
          _ => new CardData() { Name = "Test Card" }
        };

        cardData.BaseCost = BaseCost;
        cardData.Art = Art;

        field = cardData;
      }
      return field;
    }
  }

  public CardDefinition CardDefinition => field ??= Kind switch {
    CardDefinitionKind.Work => new WorkCardDefinition(CardDefinitionId, GetArg<string>("name"), BaseCost, GetArg<Vector2I>("size").ToWallVector()),
    CardDefinitionKind.Props => new PropsCardDefinition(CardDefinitionId, BaseCost, GetArg<int>("score_delta")),
    _ => throw new InvalidOperationException($"Cannot convert a {nameof(TestCard)} with {nameof(Kind)} {Kind} to {nameof(CardDefinition)}"),
  };
}
