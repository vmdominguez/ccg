namespace vmd.ccg.Core.Match.Actions;

using vmd.ccg.Core.Match.Events;

/// <summary>
/// Resolves <see cref="IAction"/>s against <see cref="Match"/> state, updating
/// the <see cref="Match"/> and producing <see cref="IEvent"/>s.
/// </summary>
internal static class ActionEngine {
  private class ResolutionContext(Match match, IEnumerable<IAction> initialActions) : Queue<IAction>(initialActions), IResolutionContext {
    public Match Match => match;
    private readonly List<IEvent> events = [];
    public IEnumerable<IEvent> Events => events;

    public void EnqueueAction(IAction action) => Enqueue(action);

    public void PublishEvent(IEvent evt) {
      events.Add(evt);

      // make a copy to tolerate removing from the list
      var triggersEnumerator = Match.Triggers.ToList().GetEnumerator();
      while (!Match.Completed && triggersEnumerator.MoveNext()) {
        var trigger = triggersEnumerator.Current;
        var triggerResult = trigger.OnEvent(evt, match);

        if (triggerResult.Remove) {
          Match.Triggers.Remove(trigger);
        }

        if (triggerResult.Actions.Any()) {
          events.Add(triggerResult.Event ?? new TriggerEvent(trigger));

          var triggerActionsEnumerator = triggerResult.Actions.GetEnumerator();
          while (!match.Completed && triggerActionsEnumerator.MoveNext()) {
            var triggerAction = triggerActionsEnumerator.Current;
            triggerAction.Resolve(this);
          }
        }
      }
    }
  }

  public static IEnumerable<IEvent> Resolve(Match match, IEnumerable<IAction> actions) {
    var context = new ResolutionContext(match, actions);

    while (context.Count > 0 && !match.Completed) {
      var action = context.Dequeue();
      action.Resolve(context);
    }

    return context.Events;
  }
}
