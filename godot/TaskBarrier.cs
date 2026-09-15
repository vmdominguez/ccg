using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace vmd.ccg.Godot;

/// <summary>
/// Utility to synchronize on a group of (possibly asynchronous) tasks.
/// </summary>
[GlobalClass]
public partial class TaskBarrier : RefCounted {
  private int _pending;
  private readonly TaskCompletionSource _completion =
      new(TaskCreationOptions.RunContinuationsAsynchronously);

  public void Add() {
    Interlocked.Increment(ref _pending);
  }

  public void Done() {
    if (Interlocked.Decrement(ref _pending) == 0) {
      _completion.TrySetResult();
    }
  }

  public Task WaitAsync() {
    return Volatile.Read(ref _pending) == 0
        ? Task.CompletedTask
        : _completion.Task;
  }
}
