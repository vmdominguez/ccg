namespace vmd.ccg.Core.Match.Events;

public sealed record CardInstanceCostsChangedEvent(Player Player, IReadOnlyDictionary<int, (int, int)> CostChanges) : IEvent {
  public string Description
    => $"{Player.Name} card cost changes: "
      + string.Join(", ", CostChanges.Select(pair => $"card at index {pair.Key} cost set to {pair.Value.Item1} ({(pair.Value.Item2 < 0 ? "" : "+")}{pair.Value.Item2})"));
}
