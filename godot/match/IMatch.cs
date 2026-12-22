using System;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Godot.Match;

public interface IMatch {
  public event EventHandler<IMatch, CommandSubmission>? CommandSubmitted;
  public void OnCommandResponse(CommandSubmissionResponse response);
  public void OnCommandExecuted(IMatchState matchState, MatchLogEntry entry);
}

public record CommandSubmission(Guid Id, ICommand Command);
public enum CommandResult {
  Accepted,
  Rejected,
  Deferred,
}
public record CommandSubmissionResponse(Guid Id, CommandResult Result, string? Reason = null);
