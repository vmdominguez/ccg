namespace vmd.ccg.Core.Match.Events;

/// <summary>
/// Represents a change in match state.
/// </summary>
public interface IEvent {
  /// <summary>
  /// User-friendly description of the event
  /// </summary>
  public string Description { get; }
}
