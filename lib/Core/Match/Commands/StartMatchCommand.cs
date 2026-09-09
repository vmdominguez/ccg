using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

public sealed record StartMatchCommand : ICommand {
  public const string CommandId = "start_match";

  public string Id => CommandId;

  IEnumerable<IAction> ICommand.ProduceActions(Match _) => [new StartMatchAction()];

  IDictionary<string, object> ICommand.ToDictionary() => new Dictionary<string, object>();
  internal static StartMatchCommand FromDictionary(IDictionary<string, object> _) => new();
};
