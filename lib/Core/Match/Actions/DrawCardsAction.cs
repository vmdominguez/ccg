using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

/// <param name="Player">State of the player whose cards should be drawn</param>
/// <param name="Count">The number of cards to draw</param>
internal sealed record DrawCardsAction(Player Player, int Count) : IAction {
  public void Resolve(IResolutionContext context) {
    List<ICardDefinition> drawnCards = [];

    // draw until done or no cards remaining
    while (Player.DeckCount > 0 && drawnCards.Count < Count) {
      drawnCards.Add(Player.Draw());
    }
    context.PublishEvent(new CardsDrawnEvent(Player, drawnCards.Select(c => c.Id)));
  }
}
