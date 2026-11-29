using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Godot.Match;

public record CommandSubmission(Guid Id, ICommand Command);
public enum CommandResult {
  Accepted,
  Rejected,
  Deferred,
}
public record CommandSubmissionResponse(Guid Id, CommandResult Result, string? Reason = null);

public partial class Match {
  public event EventHandler<Match, CommandSubmission>? CommandSubmitted;

  private readonly Queue<MatchLogEntry> _matchLogEntries = new();
  private bool _processingMatchLogEntries = false;

  public async void OnCommandExecuted(IMatchState matchState, MatchLogEntry entry) {
    _lastObservedMatchState = matchState;

    if (Debug) {
      GD.Print($"{entry.Command.Id}{(!entry.Events.Any() ? "" : ":")}");
      foreach (var @event in entry.Events) {
        GD.Print($"- {@event.Description}");
      }
    }

    _matchLogEntries.Enqueue(entry);

    if (!_processingMatchLogEntries) {
      _processingMatchLogEntries = true;

      while (_matchLogEntries.Count > 0) {
        var currentEntry = _matchLogEntries.Dequeue();
        var groups = GroupEvents(currentEntry.Events);
        if (groups.Count == 0) {
          continue;
        }

        foreach (var group in groups) {
          var groupBarrier = new TaskBarrier();
          foreach (var @event in group) {
            HandleEvent(matchState, @event, groupBarrier);
          }
          await groupBarrier.WaitAsync();
        }

        // find the index of the current entry
        var currentEntryIndex = matchState.Log.Index().FirstOrDefault(pair => pair.Item == currentEntry).Index;
        EmitSignal(SignalName.MatchLogEntryProcessed, currentEntryIndex);
      }

      _processingMatchLogEntries = false;
    }
  }

  private readonly Dictionary<Guid, CommandSubmission> _pendingCommandSubmissions = [];
  private void SubmitCommand(ICommand command) {
    var submission = new CommandSubmission(Guid.NewGuid(), command);
    _pendingCommandSubmissions[submission.Id] = submission;
    CommandSubmitted?.Invoke(this, submission);
  }

  public void OnCommandResponse(CommandSubmissionResponse response) {
    if (_pendingCommandSubmissions.TryGetValue(response.Id, out var submission)) {
      _pendingCommandSubmissions.Remove(response.Id);
      if (response.Result != CommandResult.Accepted) {
        GD.PushWarning($"{submission.Command.Id} command submission with id {submission.Id} was not accepted: ({response.Result}{(string.IsNullOrWhiteSpace(response.Reason) ? "" : $": {response.Reason}")})");
        if (submission.Command is PlayCardCommand) {
          Hand.ReturnPlacedCard();
        }
      }
    }
    else {
      GD.PushWarning($"No pending command submission with id {response.Id} found");
    }
  }
}
