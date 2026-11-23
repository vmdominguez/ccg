using System.Collections;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

public sealed record StartMatchCommand : ICommand {
  public const string CommandId = "start_match";

  public string Id => CommandId;

  IEnumerable<IAction> ICommand.ProduceActions(MatchEngine _) => [new StartMatchAction()];

  IDictionary ICommand.ToDictionary() => new Dictionary<object, object>();
  internal static StartMatchCommand FromDictionary(IDictionary _) => new();
};
