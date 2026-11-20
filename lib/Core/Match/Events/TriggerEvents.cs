using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Match.Events;

public record TriggerEvent : IEvent {
  internal ITrigger Trigger { get; }

  internal TriggerEvent(ITrigger trigger) {
    Trigger = trigger;
  }

  public string Description => $"{Trigger.GetType().Name} trigger activated";
}
