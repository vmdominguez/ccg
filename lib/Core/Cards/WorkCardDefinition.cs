using System.Collections;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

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

public record WorkCardDefinition : CardDefinition {
  public WallVector Size { get; }
  private readonly int[,] _values;
  public int this[WallVector position] {
    get => _values[position.X, position.Y];
  }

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

  internal override void Play(IResolutionContext context, Player player, IPlayCardArgs? args = null) {
    if (args is not PlayWorkCardArgs playWorkCardArgs) {
      var argsMsg = args is null ? "null args" : $"args of type {args.GetType()}";
      throw new InvalidOperationException($"{nameof(WorkCardDefinition)}.{nameof(Play)} called with incompatible {argsMsg}");
    }
    if (playWorkCardArgs.WallSectionIndex >= context.Match.Wall.Count) {
      throw new InvalidOperationException($"Match wall doesn't have a section with index {playWorkCardArgs.WallSectionIndex}");
    }

    var placement = new WorkPlacement(context.Match.CurrentTeam, player, this, playWorkCardArgs.Position);
    var scoreChanges = context.Match.Wall[playWorkCardArgs.WallSectionIndex].Place(placement);
    context.PublishEvent(new WorkPlacedEvent(player, playWorkCardArgs.WallSectionIndex, placement));

    context.EnqueueAction(new SetScoresAction(scoreChanges.ToDictionary(
      pair => pair.Key,
      pair => pair.Key.Score + pair.Value
    )));
  }
}
