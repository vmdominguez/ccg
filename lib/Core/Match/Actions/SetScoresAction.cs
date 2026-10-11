using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record SetScoresAction(IReadOnlyDictionary<Team, int> Scores) : IAction {
  public void Resolve(IResolutionContext context) {
    Dictionary<Team, (int, int)> scoreChanges = Scores.ToDictionary(
      pair => pair.Key,
      pair => (pair.Value, pair.Value - pair.Key.Score)
    );
    foreach (var pair in Scores) {
      pair.Key.Score = pair.Value;
    }
    context.PublishEvent(new ScoresChangedEvent(scoreChanges));
  }
}
