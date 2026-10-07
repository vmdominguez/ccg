namespace vmd.ccg.Godot.Match;


public record MatchContext(Core.Match.Match Match, int PerspectivePlayerId);

public interface IMatch {
  MatchContext Context { get; }
}
