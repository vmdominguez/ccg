using System.Collections;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Triggers;

/// <summary>
/// Represents passive match state which activates based on specific conditions.
/// </summary>
public abstract class Trigger {
  internal Trigger() { }
  public abstract string Description { get; }

  internal abstract IEnumerable<IAction> Resolve(IReadOnlyMatch match);
}

/// <summary>
/// A <see cref="Trigger" /> that a match can begin with.
/// </summary>
public abstract class InitialTrigger : Trigger {
  internal InitialTrigger(string id) : base() {
    Id = id;
  }

  internal string Id { get; }
  internal abstract IDictionary ToDictionary();
}
