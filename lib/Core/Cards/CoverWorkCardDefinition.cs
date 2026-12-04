using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Cards;

/// <summary>
/// A card that places a work that covers existing works in positions it occupies.
/// </summary>
public record CoverWorkCardDefinition : WorkCardDefinition, IWork {
  private readonly int[,] _values;
  public int this[WallVector position] => _values[position.X, position.Y];

  public CoverWorkCardDefinition(int id, int baseCost, WallVector size, int[,]? values = null)
    : base(id, baseCost, size) {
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
      throw new InvalidOperationException($"{nameof(CoverWorkCardDefinition)}.{nameof(PlayCost)} called with incompatible {argsMsg}");
    }
    if (playWorkCardArgs.WallSectionIndex >= match.Wall.Count) {
      throw new InvalidOperationException($"Match wall doesn't have a section with index {playWorkCardArgs.WallSectionIndex}");
    }
    var team = match.Teams.SingleOrDefault(t => t.Players.ContainsKey(player.Id))
      ?? throw new InvalidOperationException($"Match doesn't have a team with {nameof(Player)} {player.Id} (id {player.Id})");

    return match.Wall[playWorkCardArgs.WallSectionIndex].CoveredValues(team, Size, playWorkCardArgs.Position);
  }

  internal override IWork WorkForPlay(IMatchState matchState, PlayWorkCardArgs args) => this;
}
