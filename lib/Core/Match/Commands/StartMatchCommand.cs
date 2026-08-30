namespace vmd.ccg.Core.Match.Commands;

public sealed record StartMatchCommand : ICommand {
  public const string CommandId = "start_match";

  public string Id => CommandId;
};
