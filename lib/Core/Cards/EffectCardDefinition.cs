using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Cards;

public abstract record EffectCardDefinition(int Id, int BaseCost) :
  CardDefinition(Id, BaseCost) {
  internal abstract IEnumerable<IAction> Resolve(IResolutionContext context, Player player, CardInstance card, IPlayCardArgs? args);

  internal override void Play(IResolutionContext context, Player player, CardInstance card, IPlayCardArgs? args = null) {
    var actions = Resolve(context, player, card, args);
    foreach (var action in actions) {
      context.EnqueueAction(action);
    }
  }
}

public record SimpleEffectCardDefinition : EffectCardDefinition {
  internal delegate IAction ActionFactory(IResolutionContext context, Player player, CardInstance card, IPlayCardArgs? args);
  internal readonly IEnumerable<ActionFactory> _actionFactories;

  internal SimpleEffectCardDefinition(int Id, int BaseCost, IEnumerable<ActionFactory> actionFactories)
    : base(Id, BaseCost) {
    _actionFactories = actionFactories;
  }

  internal SimpleEffectCardDefinition(int Id, int BaseCost, params ActionFactory[] actionFactories) : this(Id, BaseCost, (IEnumerable<ActionFactory>)actionFactories) { }

  internal override IEnumerable<IAction> Resolve(IResolutionContext context, Player player, CardInstance card, IPlayCardArgs? args = null)
    => _actionFactories.Select(f => f(context, player, card, args));
}
