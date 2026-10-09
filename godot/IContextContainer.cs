namespace vmd.ccg.Godot;

/// <summary>
/// An interface for finding a reference to a context object.
/// </summary>
/// <typeparam name="TContext">The type of the context object.</typeparam>
interface IContextContainer<TContext> {
  TContext Context { get; }
}
