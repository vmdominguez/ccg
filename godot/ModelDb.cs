using System.Text.RegularExpressions;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot;

public static partial class ModelDb {
  public const string DataDirectory = "res://data";

  [ModelDbCard("Props")]
  private static readonly CardModel PropsModel = ("Props", new PropsCardDefinition(0, 1, 1), "Add 1 to your team's score");
  [ModelDbCard("EssexSamurai")]
  private static readonly CardModel EssexSamuraiModel = ("Essex Samurai", new CoverWorkCardDefinition(1, 4, (2, 2)));
  [ModelDbCard("EssexWildflowers")]
  private static readonly CardModel EssexWildflowers = ("Essex Wildflowers", new CoverWorkCardDefinition(2, 4, (2, 2)));

  public static partial class Cards { }

  private static string GetAssetSlug(string name) => TokenStartRegex()
    .Replace(NewTokenRegex().Replace(name, "$1-$2"), "$1-$2")
    .Replace("_", "-")
    .ToLowerInvariant();

  [GeneratedRegex(@"([a-z0-9])[\s]*([A-Z])")]
  private static partial Regex NewTokenRegex();
  [GeneratedRegex(@"([A-Z])[\s]*([A-Z][a-z])")]
  private static partial Regex TokenStartRegex();

  private static TResource GetResource<TResource>(CardModel cardModel, string prefix, string extension) where TResource : Resource {
    var slug = GetAssetSlug(cardModel.Name);
    return GD.Load<TResource>($"{DataDirectory}/{slug}/{prefix}-{slug}.{extension}");
  }

  public static Texture2D GetArt(CardModel cardModel) => GetResource<Texture2D>(cardModel, "card-art", "png") ?? CardArtPlaceholder.Next();
  public static CardViewModel GetCardViewModel(CardModel cardModel) => cardModel.ToViewModel(GetArt(cardModel));
  public static WorkData GetWorkData(CardModel cardModel) => GetResource<WorkData>(cardModel, "work-data", "tres");
  public static WorkViewModel GetWorkViewModel(CardModel cardModel) => new(cardModel.Name, GetArt(cardModel), GetWorkData(cardModel));
}

[System.AttributeUsage(System.AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
internal sealed class ModelDbCardAttribute(string symbolName) : System.Attribute {
  public string SymbolName { get; } = symbolName;
}

public record CardModel(string Name, CardDefinition Definition, string? Description = null) {
  public static implicit operator CardModel((string Name, CardDefinition Definition) tuple) => new(tuple.Name, tuple.Definition);
  public static implicit operator CardModel((string Name, CardDefinition Definition, string? Description) tuple) => new(tuple.Name, tuple.Definition, tuple.Description);

  public CardViewModel ToViewModel(Texture2D art) => Definition.ToViewModel(Name, art, Description);
}
