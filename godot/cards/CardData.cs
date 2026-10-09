namespace vmd.ccg.Godot.Cards;

using global::Godot;
using vmd.ccg.Core.Match;

/// <summary>
/// <see cref="Resource"/> for rendering cards.
/// </summary>
[Tool]
[GlobalClass]
public partial class CardData : Resource {
  [Export] public string Name { get; set; }
  [Export] public Texture2D Art { get; set; }
  [Export] public int CurrentCost { get; set; }

  public static CardData From(CardInstance cardInstance, ICardArtTextureRepository repo) {
    return new CardData() {
      Name = cardInstance.Definition.Name,
      Art = repo.Get(cardInstance.Definition.Id),
      CurrentCost = cardInstance.CurrentCost,
    };
  }
}
