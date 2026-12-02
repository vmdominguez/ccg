using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

public sealed record AddCardEffectAction(Player Player, CardInstance Card, CardEffect Effect) : IAction {
  void IAction.Resolve(IResolutionContext context) {
    Card.AddEffect(Effect);
    var cardIndex = Player.Hand.Index().First(pair => pair.Item == Card).Index;
    Effect.OnAdd(context, cardIndex, Card);
    context.PublishEvent(new CardInstancesChangedEvent(Player, new Dictionary<int, CardInstanceChanges>() { [cardIndex] = new(Effects: new(Added: [Effect])) }));
  }
}

public sealed record RemoveCardEffectAction(Player Player, CardInstance Card, CardEffect Effect) : IAction {
  void IAction.Resolve(IResolutionContext context) {
    if (Card.Effects.Contains(Effect)) {
      var cardIndex = Player.Hand.Index().First(pair => pair.Item == Card).Index;
      Effect.OnRemove(context, cardIndex, Card);
      Card.RemoveEffect(Effect);
      context.PublishEvent(new CardInstancesChangedEvent(Player, new Dictionary<int, CardInstanceChanges>() { [cardIndex] = new(Effects: new(Removed: [Effect])) }));
    }
  }
}
