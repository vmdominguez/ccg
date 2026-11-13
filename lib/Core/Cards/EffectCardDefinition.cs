using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Cards;

public abstract record EffectCardDefinition(Guid Id, string Name, int BaseCost, string Description) :
  CardDefinition(Id, Name, BaseCost, Description) {
  internal abstract IEnumerable<IAction> Resolve(IResolutionContext context, Player player, IPlayCardArgs? args);

  internal override void Play(IResolutionContext context, Player player, IPlayCardArgs? args = null) {
    var actions = Resolve(context, player, args);
    foreach (var action in actions) {
      context.EnqueueAction(action);
    }
  }
}

public record SimpleEffectCardDefinition : EffectCardDefinition {
  internal delegate IAction ActionFactory(IResolutionContext context, Player player, IPlayCardArgs? args);
  internal readonly IEnumerable<ActionFactory> _actionFactories;

  internal SimpleEffectCardDefinition(
    Guid Id,
    string Name,
    int BaseCost,
    string Description,
    IEnumerable<ActionFactory> actionFactories
  ) : base(Id, Name, BaseCost, Description) {
    _actionFactories = actionFactories;
  }

  internal SimpleEffectCardDefinition(
    Guid Id,
    string Name,
    int BaseCost,
    string Description,
    params ActionFactory[] actionFactories
  ) : this(Id, Name, BaseCost, Description, (IEnumerable<ActionFactory>)actionFactories) { }

  internal override IEnumerable<IAction> Resolve(IResolutionContext context, Player player, IPlayCardArgs? args = null)
    => _actionFactories.Select(f => f(context, player, args));
}
