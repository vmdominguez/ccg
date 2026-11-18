using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Core.Match.Events;

public abstract record TriggerEvent : IEvent {
  public Trigger Trigger { get; }
  private readonly string _action;

  internal TriggerEvent(Trigger trigger, string action) {
    Trigger = trigger;
    _action = action;
  }

  public string Description => $"{Trigger.GetType().Name} trigger {_action}";
}

public record TriggerActivatedEvent : TriggerEvent {
  internal TriggerActivatedEvent(Trigger trigger) : base(trigger, "activated") { }
}

public sealed record TriggerActivatedEvent<T>(T Trigger) : TriggerActivatedEvent(Trigger) where T : Trigger {
  public new T Trigger => (T)base.Trigger;
}

public record TriggerResolvedEvent : TriggerEvent {
  internal TriggerResolvedEvent(Trigger trigger) : base(trigger, "resolved") { }
}

public sealed record TriggerResolvedEvent<T>(T Trigger) : TriggerResolvedEvent(Trigger) where T : Trigger {
  public new T Trigger => (T)base.Trigger;
}
