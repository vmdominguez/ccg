using System.Collections;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Commands;

public sealed record PlayCardCommand(int PlayerId, int CardIndex, IPlayCardArgs? Args = null) : ICommand {
  public const string CommandId = "play_card";
  public string Id => CommandId;

  private static readonly Dictionary<string, FromDictionary<IPlayCardArgs>> _argsRegistry = new() {
    [PlayWorkCardArgs.ArgsId] = PlayWorkCardArgs.FromDictionary,
  };
  internal static IReadOnlyDictionary<string, FromDictionary<IPlayCardArgs>> ArgsRegistry => _argsRegistry;

  IEnumerable<IAction> ICommand.ProduceActions(MatchEngine _) => [new PlayCardAction(PlayerId, CardIndex, Args)];

  IDictionary ICommand.ToDictionary() {
    var dict = new Dictionary<string, object>() {
      ["playerId"] = PlayerId,
      ["cardIndex"] = CardIndex,
    };
    if (Args is not null) {
      dict["argsId"] = Args.Id;
      dict["args"] = Args.ToDictionary();
    }

    return dict;
  }

  internal static PlayCardCommand FromDictionary(IDictionary d) {
    IPlayCardArgs? args = null;
    if (d.Contains("argsId")) {
      args = _argsRegistry.TryGetValue(d.Get<string>("argsId"), out var factory) ?
        factory(d.Get<IDictionary>("args"))
        :
        throw new Exception($"No {nameof(IPlayCardArgs)} FromDictionary factory found");
    }

    return new PlayCardCommand(d.Get<int>("playerId"), d.Get<int>("cardIndex"), args);
  }
};
