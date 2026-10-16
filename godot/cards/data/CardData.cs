namespace vmd.ccg.Godot.Cards.Data;

using System;
using global::Godot;
using vmd.ccg.Core.Cards;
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
  [Export] public string Description { get; set; }

  public static CardData From(CardInstance cardInstance, ICardArtTextureRepository repo) {
    CardData cardData = cardInstance.Definition switch {
      WorkCardDefinition => WorkCardData.From(cardInstance),
      EffectCardDefinition effectCard => new CardData() { Name = effectCard.Name, Description = effectCard.Description },
      _ => throw new ArgumentOutOfRangeException($"Can't create {nameof(CardData)} from {nameof(CardInstance)} with {nameof(CardInstance.Definition)} of type {cardInstance.Definition.GetType()}")
    };

    cardData.CurrentCost = cardInstance.CurrentCost;
    cardData.Art = repo.Get(cardInstance.Definition.Id);

    return cardData;
  }
}
