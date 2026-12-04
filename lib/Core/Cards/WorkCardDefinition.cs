using System.Collections;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Cards;

public record PlayWorkCardArgs(int WallSectionIndex, WallVector Position) : IPlayCardArgs {
  public const string ArgsId = "work";
  public string Id => ArgsId;

  IDictionary IPlayCardArgs.ToDictionary() => new Dictionary<string, object>() {
    ["wallSectionIndex"] = WallSectionIndex,
    ["position"] = Position.ToDictionary(),
  };

  internal static PlayWorkCardArgs FromDictionary(IDictionary d)
    => new(d.Get<int>("wallSectionIndex"), WallVector.FromDictionary(d.Get<IDictionary>("position")));
}

public abstract record WorkCardDefinition(int Id, int BaseCost, WallVector Size) : CardDefinition(Id, BaseCost) {

  internal abstract IWork WorkForPlay(IMatchState matchState, PlayWorkCardArgs args);

  /// <summary>
  /// Indicates whether the card can be played with the given <see cref="PlayWorkCardArgs"/> with the given <see cref="IMatchState"/>.
  /// This can be used to add specific rules to where the card's <see cref="IWork"/> can be placed.
  /// </summary>
  public virtual bool CanPlay(IMatchState matchState, Player player, PlayWorkCardArgs args) => true;

  internal override void Play(IResolutionContext context, Player player, CardInstance card, IPlayCardArgs? args = null) {
    if (args is not PlayWorkCardArgs playWorkCardArgs) {
      var argsMsg = args is null ? "null args" : $"args of type {args.GetType()}";
      throw new InvalidOperationException($"{nameof(WorkCardDefinition)}.{nameof(Play)} called with incompatible {argsMsg}");
    }
    if (!CanPlay(context.MatchEngine, player, playWorkCardArgs)) {
      throw new InvalidOperationException($"{nameof(WorkCardDefinition)} {Id} cannot be played with the given {nameof(PlayWorkCardArgs)}");
    }
    if (playWorkCardArgs.WallSectionIndex >= context.MatchEngine.Wall.Count) {
      throw new InvalidOperationException($"Match wall doesn't have a section with index {playWorkCardArgs.WallSectionIndex}");
    }
    var team = context.MatchEngine.Teams.SingleOrDefault(t => t.Players.ContainsKey(player.Id))
      ?? throw new InvalidOperationException($"Match doesn't have a team with {nameof(Player)} {player.Id} (id {player.Id})");

    var placement = new WorkPlacement(team.Id, player.Id, WorkForPlay(context.MatchEngine, playWorkCardArgs), playWorkCardArgs.Position, card);
    context.MatchEngine.Wall[playWorkCardArgs.WallSectionIndex].Place(placement);
    context.MatchEngine.Triggers.Add(new WorkPlacementTrigger(playWorkCardArgs.WallSectionIndex, placement));

    context.PublishEvent(new WorkPlacedEvent(player, playWorkCardArgs.WallSectionIndex, placement));
  }
}
