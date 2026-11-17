using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Match.Events;

public record TriggerResolvedEvent : IEvent {
  internal TriggerResolvedEvent(Trigger trigger) {
    Trigger = trigger;
  }

  public Trigger Trigger { get; }

  public string Description => $"{Trigger.GetType().Name} trigger resolved";
}

public sealed record TriggerResolvedEvent<T>(T Trigger) : TriggerResolvedEvent(Trigger) where T : Trigger {
  public new T Trigger => (T)base.Trigger;
}
