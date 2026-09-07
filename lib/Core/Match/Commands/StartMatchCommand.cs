using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

public sealed record StartMatchCommand : ICommand, IExecutableCommand {
  public const string CommandId = "start_match";

  public string Id => CommandId;

  IEnumerable<IAction> IExecutableCommand.ProduceActions(Match _) => [new StartMatchAction()];
};
