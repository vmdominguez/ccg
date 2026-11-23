using System.Collections;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

/// <summary>
/// Represents intent from a match controller (representing a user, AI, etc).
/// </summary>
public interface ICommand {
  string Id { get; }
  internal IEnumerable<IAction> ProduceActions(MatchEngine match);
  internal IDictionary ToDictionary();
}
