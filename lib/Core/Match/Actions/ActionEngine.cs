namespace vmd.ccg.Core.Match.Actions;

using vmd.ccg.Core.Match.Events;

/// <summary>
/// Resolves <see cref="IAction"/>s against <see cref="Match"/> state, updating
/// the <see cref="Match"/> and producing <see cref="IEvent"/>s.
/// </summary>
internal static class ActionEngine {
  private class ResolutionContext(Match match, Queue<IAction> queue) : IResolutionContext {
    public Match Match => match;
    private readonly List<IEvent> events = [];
    public IEnumerable<IEvent> Events => events;

    public void EnqueueAction(IAction action) {
      queue.Enqueue(action);
    }

    public void PublishEvent(IEvent evt) {
      events.Add(evt);
    }
  }

  public static IEnumerable<IEvent> Resolve(Match match, IEnumerable<IAction> actions) {
    Queue<IAction> queue = new(actions);
    List<IEvent> events = [];

    while (queue.Count > 0) {
      var action = queue.Dequeue();
      var context = new ResolutionContext(match, queue);
      action.Resolve(context);

      foreach (var trigger in match.Triggers) {
        var triggerActions = trigger.Resolve(action, match);
        foreach (var triggerAction in triggerActions) {
          triggerAction.Resolve(context);
        }

        if (triggerActions.Any()) {
          events.Add(new TriggerActivatedEvent(trigger));
        }
      }

      events.AddRange(context.Events);
    }

    return events;
  }
}
