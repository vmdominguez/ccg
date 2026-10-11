namespace vmd.ccg.Core.Match.Events;

public record ScoresChangedEvent(IReadOnlyDictionary<Team, (int, int)> ScoreChanges) : IEvent {
  public string Description => string.Join(", ", ScoreChanges.Select(pair => $"{pair.Key.Name} score set to {pair.Value.Item1} ({(pair.Value.Item2 < 0 ? "" : "+")}{pair.Value.Item2})"));
}
