using System.Collections;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Triggers;

internal record TriggerResult(IEnumerable<IAction> Actions, IEvent? Event = null, bool Remove = false) {
  public static TriggerResult Noop() => new([]);
}

/// <summary>
/// Represents passive match state which activates based on specific conditions.
/// </summary>
internal interface ITrigger {
  TriggerResult OnEvent(IEvent @event, IMatchState match);
}

internal class LambdaTrigger(Func<IEvent, IMatchState, TriggerResult> onEvent) : ITrigger {
  TriggerResult ITrigger.OnEvent(IEvent @event, IMatchState match) => onEvent(@event, match);
}

/// <summary>
/// A <see cref="ITrigger" /> that a match can begin with.
/// </summary>
public abstract class InitialTrigger : ITrigger {
  internal InitialTrigger(string id) : base() {
    Id = id;
  }

  internal string Id { get; }
  public abstract string Description { get; }
  internal abstract IDictionary ToDictionary();

  internal abstract TriggerResult OnEvent(IEvent @event, IMatchState match);
  TriggerResult ITrigger.OnEvent(IEvent @event, IMatchState match) => OnEvent(@event, match);
}
