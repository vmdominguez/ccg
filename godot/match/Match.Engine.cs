using System;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  public void ConnectMatchEngine(MatchEngine matchEngine) {
    SetMatchState(matchEngine);
    matchEngine.CommandExecuted += OnCommandExecuted;
    CommandSubmitted += (sender, submission) => {
      try {
        matchEngine.ExecuteCommand(submission.Command);
      }
      catch (Exception e) {
        sender.OnCommandResponse(new CommandSubmissionResponse(submission.Id, CommandResult.Rejected, e.Message));
        return;
      }
      sender.OnCommandResponse(new CommandSubmissionResponse(submission.Id, CommandResult.Accepted));
    };
  }
}
