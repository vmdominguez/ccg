using System.Linq;
using Godot;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Test.Match;

public static partial class TestContextContainer {
  public partial class Container<TContext>(TContext context) : Node, IContextContainer<TContext> {
    public TContext Context => context;
  }

  public static Container<MatchContext> From(Core.Match.Match match)
    => new(new MatchContext(match, match.Players.First().Key));
}
