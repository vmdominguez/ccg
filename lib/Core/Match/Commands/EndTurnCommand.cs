using System.Collections;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

public sealed record EndTurnCommand(int PlayerId) : ICommand {
  public const string CommandId = "end_turn";
  public string Id => CommandId;

  IEnumerable<IAction> ICommand.ProduceActions(MatchEngine match) {
    var player = match.Players.Values.SingleOrDefault(p => p.Id == PlayerId)
      ?? throw new InvalidOperationException($"No player with id {PlayerId} found");
    return [new EndPlayerTurnAction(player)];
  }

  IDictionary ICommand.ToDictionary()
    => new Dictionary<string, object>() { ["playerId"] = PlayerId };

  internal static EndTurnCommand FromDictionary(IDictionary d)
    => new(d.Get<int>("playerId"));
}
