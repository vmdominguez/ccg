using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal interface IResolutionContext {
  public MatchEngine MatchEngine { get; }
  public void EnqueueAction(IAction action);
  public void PrependActions(IEnumerable<IAction> actions);
  public void PublishEvent(IEvent evt);
}

/// <summary>
/// Represents any intent to manipulate match state. This can be as a result of an
/// <see cref="ICommand"/> or as a result of another <see cref="IAction"/>.
/// </summary>
internal interface IAction {
  void Resolve(IResolutionContext context);
}
