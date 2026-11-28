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

public record WorkCardDefinition : CardDefinition, IWorkValues {
  public WallVector Size { get; }
  private readonly int[,] _values;
  public int this[int x, int y] => _values[x, y];
  public int this[WallVector position] => this[position.X, position.Y];
  public int TotalValue => _values.Cast<int>().Sum();

  public WorkCardDefinition(Guid id, string name, int baseCost, WallVector size, int[,]? values = null)
    : base(id, name, baseCost) {
    Size = size;

    _values = new int[size.X, size.Y];
    // values defines the value of each coordinate in the work
    for (var x = 0; x < size.X; x++) {
      for (var y = 0; y < size.Y; y++) {
        if (values is not null && x < values.GetLength(0) && y < values.GetLength(1)) {
          _values[x, y] = values[x, y];
        }
        else {
          // for coordinates not covered in values, assign 1
          _values[x, y] = 1;
        }
      }
    }
  }

  // play cost for a work card is the values of works at all positions this work would cover that do _not_ belong
  // to the player's team
  public override int PlayCost(IMatchState match, Player player, IPlayCardArgs? args = null) {
    if (args is not PlayWorkCardArgs playWorkCardArgs) {
      var argsMsg = args is null ? "null args" : $"args of type {args.GetType()}";
      throw new InvalidOperationException($"{nameof(WorkCardDefinition)}.{nameof(PlayCost)} called with incompatible {argsMsg}");
    }
    if (playWorkCardArgs.WallSectionIndex >= match.Wall.Count) {
      throw new InvalidOperationException($"Match wall doesn't have a section with index {playWorkCardArgs.WallSectionIndex}");
    }
    var team = match.Teams.SingleOrDefault(t => t.Players.ContainsKey(player.Id))
      ?? throw new InvalidOperationException($"Match doesn't have a team with {nameof(Player)} {player.Id} (id {player.Id})");

    return match.Wall[playWorkCardArgs.WallSectionIndex].CoveredValues(team, this, playWorkCardArgs.Position);
  }

  internal override void Play(IResolutionContext context, Player player, IPlayCardArgs? args = null) {
    if (args is not PlayWorkCardArgs playWorkCardArgs) {
      var argsMsg = args is null ? "null args" : $"args of type {args.GetType()}";
      throw new InvalidOperationException($"{nameof(WorkCardDefinition)}.{nameof(Play)} called with incompatible {argsMsg}");
    }
    if (playWorkCardArgs.WallSectionIndex >= context.MatchEngine.Wall.Count) {
      throw new InvalidOperationException($"Match wall doesn't have a section with index {playWorkCardArgs.WallSectionIndex}");
    }
    var team = context.MatchEngine.Teams.SingleOrDefault(t => t.Players.ContainsKey(player.Id))
      ?? throw new InvalidOperationException($"Match doesn't have a team with {nameof(Player)} {player.Id} (id {player.Id})");

    var placement = new WorkPlacement(team.Id, player.Id, this, playWorkCardArgs.Position);
    context.MatchEngine.Wall[playWorkCardArgs.WallSectionIndex].Place(placement);
    context.MatchEngine.Triggers.Add(new WorkPlacementTrigger(playWorkCardArgs.WallSectionIndex, placement));

    context.PublishEvent(new WorkPlacedEvent(player, playWorkCardArgs.WallSectionIndex, placement));
  }
}
