using System.Collections;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Match.Triggers;

public abstract class WinCondition : InitialTrigger {
  internal WinCondition(string id, string description, Func<IAction, IReadOnlyMatch, Team?> predicate) : base(id) {
    Description = description;
    _predicate = predicate;
  }

  private readonly Func<IAction, IReadOnlyMatch, Team?> _predicate;
  public override string Description { get; }

  internal override IEnumerable<IAction> Resolve(IAction lastAction, IReadOnlyMatch match) {
    var winner = _predicate(lastAction, match);
    if (winner is not null) {
      return [new CompleteMatchAction(winner)];
    }

    return [];
  }
}

public sealed class MatchPointWinCondition(int matchPoint)
  : WinCondition(
      TriggerId,
      $"First team to {matchPoint} wins",
      (_, match) => match.Teams.FirstOrDefault(t => t.Score >= matchPoint)
    ) {
  public const string TriggerId = "match_point_win_condition";

  public int MatchPoint => matchPoint;

  internal override IDictionary ToDictionary() => new Dictionary<string, object>() { ["matchPoint"] = MatchPoint };

  internal static MatchPointWinCondition FromDictionary(IDictionary d)
    => new(d.Get<int>("matchPoint"));
}
