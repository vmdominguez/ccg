using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

public sealed record AddCardEffectAction(Player Player, CardInstance Card, CardEffect Effect) : IAction {
  void IAction.Resolve(IResolutionContext context) {
    Card.AddEffect(Effect);
    Effect.OnAdd(context, Player.Hand.Index().First(pair => pair.Item == Card).Index, Card);
    context.PublishEvent(new CardInstancesChangedEvent(Player, new HashSet<CardInstance>([Card])));
  }
}

public sealed record RemoveCardEffectAction(Player Player, CardInstance Card, CardEffect Effect) : IAction {
  void IAction.Resolve(IResolutionContext context) {
    if (Card.Effects.Contains(Effect)) {
      Effect.OnRemove(context, Player.Hand.Index().First(pair => pair.Item == Card).Index, Card);
      Card.RemoveEffect(Effect);
      context.PublishEvent(new CardInstancesChangedEvent(Player, new HashSet<CardInstance>([Card])));
    }
  }
}
