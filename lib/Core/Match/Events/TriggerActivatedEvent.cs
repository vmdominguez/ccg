using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Match.Events;

public sealed record TriggerActivatedEvent(Trigger Trigger) : IEvent {
  public string Description => $"{Trigger.GetType()} trigger resolved";
}
