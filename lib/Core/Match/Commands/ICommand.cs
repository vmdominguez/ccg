using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

/// <summary>
/// Represents intent from a match controller (representing a user, AI, etc).
/// </summary>
public interface ICommand {
  string Id { get; }
}

/// <summary>
/// Internal interface defining logic for a command to produce the actions
/// that should be resolved as a result of executing the command.
/// </summary>
internal interface IExecutableCommand : ICommand {
  IEnumerable<IAction> ProduceActions(Match match);
}
