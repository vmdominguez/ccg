using System;
using System.Collections.Generic;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private readonly HashSet<IMatchController> _controllers = [];

  public void AddController(IMatchController controller) {
    if (Context is not null) {
      AttachController(controller, Context.Match);
    }

    _controllers.Add(controller);
  }

  private void AttachController(IMatchController controller, Core.Match.Match match) {
    match.CommandExecuted += controller.OnMatchStateChanged;
    controller.CommandSubmitted += OnControllerCommandSubmitted;
    controller.OnMatchStateChanged(match, null);
  }

  public void RemoveController(IMatchController controller) {
    if (Context is not null) {
      DetachController(controller, Context.Match);
    }
    _controllers.Remove(controller);
  }

  private void DetachController(IMatchController controller, Core.Match.Match match) {
    controller.CommandSubmitted -= OnControllerCommandSubmitted;
    match.CommandExecuted -= controller.OnMatchStateChanged;
  }

  private void OnControllerCommandSubmitted(ICommand command)
    => Context?.Match.ExecuteCommand(command);

  private class AIPlayerController : IMatchController {
    private readonly Core.Match.AI.AIPlayerController _coreController;
    private readonly Match _match;

    public AIPlayerController(int playerId, Match match) {
      _coreController = new(playerId);
      _coreController.CommandSubmitted += command => CommandSubmitted?.Invoke(command);

      _match = match;
      _match.MatchLogEntryProcessed += OnMatchLogEntryProcessed;
    }

    public event Action<ICommand>? CommandSubmitted;

    public void OnMatchStateChanged(IMatchState match, MatchLogEntry? entry) {
      if (entry is null) {
        _coreController.OnMatchStateChanged(match, null);
      }

      // otherwise we'll wait for the corresponding MatchLogEntryProcessed signal before letting
      // the core controller know about the command execution
    }

    private void OnMatchLogEntryProcessed(int entryIndex) {
      if (_match.Context is not null) {
        _match.GetTree().CreateTimer(Random.Shared.NextDouble() * 2)
          .Connect(
            Timer.SignalName.Timeout,
            Callable.From(() => _coreController.OnMatchStateChanged(_match.Context.Match, _match.Context.Match.Log[entryIndex])),
            (uint)ConnectFlags.OneShot
          );
      }
    }
  }
}
