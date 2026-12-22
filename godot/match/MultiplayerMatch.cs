using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Godot.Match;

/// <summary>
/// A wrapper for <see cref="Match"/> that serializes submitted commands
/// and sends them to the server, then deserializes the resulting
/// responds and forwards it to the <see cref="Match"/>.
/// </summary>
public partial class MultiplayerMatch(IMatchSnapshotCodec matchSnapshotCodec, IReadOnlyCardRepository cardRepo) : Node {
  protected readonly IMatchSnapshotCodec snapshotCodec = matchSnapshotCodec;

  public override void _Ready() {
    ChildEnteredTree += OnChildEnteredTree;
    ChildExitingTree += OnChildExitingTree;

    // handle already added children
    foreach (var child in GetChildren()) {
      OnChildEnteredTree(child);
    }
  }

  private void OnChildEnteredTree(Node child) {
    if (child is not IMatch match) {
      return;
    }

    match.CommandSubmitted += OnCommandSubmitted;
  }

  private void OnChildExitingTree(Node child) {
    if (child is not IMatch match) {
      return;
    }

    match.CommandSubmitted -= OnCommandSubmitted;
  }

  private readonly Dictionary<Guid, IMatch> _pendingSubmissions = [];

  private void OnCommandSubmitted(IMatch match, CommandSubmission submission) {
    var commandSnapshot = MatchSnapshotConverter.ToSnapshot(submission.Command);

    _pendingSubmissions[submission.Id] = match;
    var error = RpcId(1, MultiplayerMatchServer.MethodName.SubmitCommand,
      new global::Godot.Collections.Dictionary<string, Variant>() {
        ["submission_id"] = submission.Id.ToString(),
        ["command_id"] = commandSnapshot.CommandId,
        ["command_payload"] = commandSnapshot.Payload.ToGodot(),
      }
    );

    if (error != Error.Ok) {
      _pendingSubmissions.Remove(submission.Id);
      match.OnCommandResponse(new(submission.Id, CommandResult.Rejected, $"Error invoking {MultiplayerMatchServer.MethodName.SubmitCommand}: {error}"));
    }
  }

  [Rpc]
  private void RespondToCommand(global::Godot.Collections.Dictionary<string, string> responseDictionary) {
    var submissionId = Guid.Parse(responseDictionary["submission_id"]);
    var response = new CommandSubmissionResponse(
      submissionId,
      Enum.Parse<CommandResult>(responseDictionary["result"]),
      responseDictionary.TryGetValue("reason", out var reason) ? reason : null
    );

    if (!_pendingSubmissions.TryGetValue(submissionId, out var match)) {
      GD.PushWarning($"Response received for submission {submissionId} which does not correspond to a known {nameof(IMatch)}");
      return;
    }

    match.OnCommandResponse(response);
  }

  [Rpc(CallLocal = true)]
  private async void UpdateMatchState(byte[] serializedMatchState) {
    var snapshot = snapshotCodec.Deserialize(serializedMatchState);
    var matchEngine = await MatchSnapshotConverter.FromSnapshot(snapshot, cardRepo);

    foreach (var match in GetChildren().OfType<IMatch>()) {
      match.OnCommandExecuted(matchEngine, matchEngine.Log[^1]);
    }
  }

  [Rpc(MultiplayerApi.RpcMode.AnyPeer)]
#pragma warning disable CA1822 // Mark members as static
  private void SubmitCommand() {
    // no-op; needed so RPC checksums of client and server match harnesses match
  }
#pragma warning restore CA1822 // Mark members as static
}
