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

    while (queue.Count > 0 && !match.Completed) {
      var action = queue.Dequeue();
      var context = new ResolutionContext(match, queue);
      action.Resolve(context);

      var triggersEnumerator = match.Triggers.GetEnumerator();
      while (!match.Completed && triggersEnumerator.MoveNext()) {
        var trigger = triggersEnumerator.Current;
        var triggerActions = trigger.Resolve(action, match);
        var triggerActionsEnumerator = triggerActions.GetEnumerator();
        while (!match.Completed && triggerActionsEnumerator.MoveNext()) {
          var triggerAction = triggerActionsEnumerator.Current;
          triggerAction.Resolve(context);
        }

        if (!match.Completed && triggerActions.Any()) {
          context.PublishEvent(trigger.GetResolvedEvent());
        }
      }

      events.AddRange(context.Events);
    }

    return events;
  }
}
