using System.Collections;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Triggers;

public abstract class WinCondition : InitialTrigger {
  internal WinCondition(string id, string description, Func<IEvent, IMatchState, Team?> predicate) : base(id) {
    Description = description;
    _predicate = predicate;
  }

  private readonly Func<IEvent, IMatchState, Team?> _predicate;
  public override string Description { get; }

  internal override TriggerResult OnEvent(IEvent @event, IMatchState match) {
    var winner = _predicate(@event, match);
    if (winner is not null) {
      return new([new CompleteMatchAction(winner)]);
    }

    return TriggerResult.Noop();
  }
}

public sealed class MatchPointWinCondition(int matchPoint)
  : WinCondition(
      TriggerId,
      $"First to {matchPoint} wins",
      (_, match) => match.Teams.FirstOrDefault(t => t.Score >= matchPoint)
    ) {
  public const string TriggerId = "match_point_win_condition";

  public int MatchPoint => matchPoint;

  internal override IDictionary ToDictionary() => new Dictionary<string, object>() { ["matchPoint"] = MatchPoint };

  internal static MatchPointWinCondition FromDictionary(IDictionary d)
    => new(d.Get<int>("matchPoint"));
}
