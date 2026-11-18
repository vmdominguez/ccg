using System.Collections;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Triggers;

/// <summary>
/// Represents passive match state which activates based on specific conditions.
/// </summary>
public abstract class Trigger {
  internal Trigger() { }

  internal abstract IEnumerable<IAction> OnEvent(IEvent @event, IMatchState match);

  internal virtual TriggerActivatedEvent GetActivatedEvent() => new(this);
  internal virtual TriggerResolvedEvent GetResolvedEvent() => new(this);
}

/// <summary>
/// A <see cref="Trigger" /> that a match can begin with.
/// </summary>
public abstract class InitialTrigger : Trigger {
  internal InitialTrigger(string id) : base() {
    Id = id;
  }

  internal string Id { get; }
  public abstract string Description { get; }
  internal abstract IDictionary ToDictionary();
}
