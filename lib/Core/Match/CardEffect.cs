using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match;

/// <summary>
/// Represents an effect that can be applied/removed from a card.
/// </summary>
public abstract class CardEffect {
  internal CardEffect() { }
  internal virtual void OnAdd(IResolutionContext context, int cardIndex, CardInstance card) { }
  internal virtual void OnCardCostChange(IResolutionContext context, int cardIndex, CardInstance card) { }
  internal virtual void OnRemove(IResolutionContext context, int cardIndex, CardInstance card) { }
}
