using System.Collections;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Cards;

public record PlayWorkCardArgs(WallVector Position) : IPlayCardArgs {
  public const string ArgsId = "work";
  public string Id => ArgsId;

  IDictionary IPlayCardArgs.ToDictionary() => new Dictionary<string, object>() {
    ["position"] = Position.ToDictionary(),
  };

  internal static PlayWorkCardArgs FromDictionary(IDictionary d)
    => new(WallVector.FromDictionary(d.Get<IDictionary>("position")));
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

  internal override void Play(IResolutionContext context, Player player, IPlayCardArgs args) {
    if (args is not PlayWorkCardArgs) {
      throw new InvalidOperationException($"{nameof(WorkCardDefinition)}.{nameof(Play)} called with incompatible args of type {args.GetType()}");
    }

    var placement = new WorkPlacement(context.Match.CurrentTeam, player, this, ((PlayWorkCardArgs)args).Position);
    var scoreChanges = context.Match.Wall.Place(placement);
    context.PublishEvent(new WorkPlacedEvent(player, placement, scoreChanges));
  }
}
