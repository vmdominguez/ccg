using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot;

public static class ModelDb {
  public const string DataDirectory = "res://data";

  private static readonly List<CardModel> _cards = [
    ("Props", new PropsCardDefinition(0, 1, 1), "Add 1 to your team's score"),
    ("Essex Samurai", new CoverWorkCardDefinition(1, 4, (2, 2))),
  ];
  public static IReadOnlyDictionary<string, CardModel> Cards => _cards.ToDictionary(c => c.Slug);

  private static TResource GetResource<TResource>(CardModel cardModel, string prefix, string extension) where TResource : Resource
    => GD.Load<TResource>($"{DataDirectory}/{cardModel.Slug}/{prefix}-{cardModel.Slug}.{extension}");

  public static Texture2D GetArt(CardModel cardModel) => GetResource<Texture2D>(cardModel, "card-art", "png") ?? CardArtPlaceholder.Next();
  public static CardViewModel GetCardViewModel(CardModel cardModel) => cardModel.ToViewModel(GetArt(cardModel));
  public static WorkData GetWorkData(CardModel cardModel) => GetResource<WorkData>(cardModel, "work-data", "tres");
  public static WorkViewModel GetWorkViewModel(CardModel cardModel) => new(cardModel.Name, GetArt(cardModel), GetWorkData(cardModel));
}

public partial record CardModel(string Name, CardDefinition Definition, string? Description = null) {
  public string Slug => TokenStartRegex()
    .Replace(NewTokenRegex().Replace(Name, "$1-$2"), "$1-$2")
    .Replace("_", "-")
    .ToLowerInvariant();

  [GeneratedRegex(@"([a-z0-9])[\s]*([A-Z])")]
  private static partial Regex NewTokenRegex();
  [GeneratedRegex(@"([A-Z])[\s]*([A-Z][a-z])")]
  private static partial Regex TokenStartRegex();

  public static implicit operator CardModel((string Name, CardDefinition Definition) tuple) => new(tuple.Name, tuple.Definition);
  public static implicit operator CardModel((string Name, CardDefinition Definition, string? Description) tuple) => new(tuple.Name, tuple.Definition, tuple.Description);

  public CardViewModel ToViewModel(Texture2D art) => Definition.ToViewModel(Name, art, Description);
}
