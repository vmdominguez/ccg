using System.Collections;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

public sealed record PlayCardCommand(int PlayerId, int CardIndex, IPlayCardArgs Args) : ICommand {
  public const string CommandId = "play_card";
  public string Id => CommandId;

  private static readonly Dictionary<string, FromDictionary<IPlayCardArgs>> _argsRegistry = new() {
    [PlayWorkCardArgs.ArgsId] = PlayWorkCardArgs.FromDictionary,
  };

  IEnumerable<IAction> ICommand.ProduceActions(Match _) => [new PlayCardAction(PlayerId, CardIndex, Args)];

  IDictionary ICommand.ToDictionary() => new Dictionary<string, object>() {
    ["playerId"] = PlayerId,
    ["cardIndex"] = CardIndex,
    ["argsId"] = Args.Id,
    ["args"] = Args.ToDictionary(),
  };

  internal static PlayCardCommand FromDictionary(IDictionary d) => new(
    d.Get<int>("playerId"),
    d.Get<int>("cardIndex"),
    _argsRegistry.TryGetValue(d.Get<string>("argsId"), out var factory) ?
      factory(d.Get<IDictionary>("args"))
      :
      throw new Exception($"No {nameof(IPlayCardArgs)} FromDictionary factory found")
  );
};
