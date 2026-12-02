namespace vmd.ccg.Core.Match.Events;

public sealed record CardInstancesChangedEvent(Player Player, IReadOnlyDictionary<int, CardInstanceChanges> Changes) : IEvent {
  public string Description => $"{nameof(Player)} {Player.Id} cards at indices (${string.Join(", ", Changes.Keys)}) changed.";
}

public record CardInstanceCostChange(int Cost, int Delta);
public record CardInstanceEffectsChanges(IEnumerable<CardEffect>? Added = null, IEnumerable<CardEffect>? Removed = null);
public record CardInstanceChanges(CardInstanceCostChange? Cost = null, CardInstanceEffectsChanges? Effects = null);
