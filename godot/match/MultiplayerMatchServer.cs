using System;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;

namespace vmd.ccg.Godot.Match;

/// <summary>
/// A <see cref="MultiplayerMatch"/> that serves as the network authority for the match.
/// </summary>
public partial class MultiplayerMatchServer(
  MatchEngine matchEngine,
  IMatchSnapshotCodec matchSnapshotCodec, IReadOnlyCardRepository cardRepo
) : MultiplayerMatch(matchSnapshotCodec, cardRepo) {

  public void StartMatch() {
    matchEngine.ExecuteCommand(new StartMatchCommand());

    UpdatePeerMatchState();
  }

  private void UpdatePeerMatchState() {
    /* Serialize the current match state and send it to all the peers. */
    var snapshot = MatchSnapshotConverter.ToSnapshot(matchEngine);
    var serialized = snapshotCodec.Serialize(snapshot);
    var updateError = Rpc(MultiplayerMatch.MethodName.UpdateMatchState, serialized);
    if (updateError != Error.Ok) {
      GD.PushError($"Unable to invoke ${MultiplayerMatch.MethodName.UpdateMatchState} on all peers: ${updateError}");
    }
  }

  [Rpc(MultiplayerApi.RpcMode.AnyPeer)]
  private void SubmitCommand(global::Godot.Collections.Dictionary<string, Variant> submission) {
    if (!Multiplayer.IsServer()) {
      GD.PushWarning($"{nameof(SubmitCommand)} called on a non-server multiplayer peer");
      return;
    }

    var submissionIdStr = submission["submission_id"].AsString();
    var remoteSenderId = Multiplayer.GetRemoteSenderId();

    var command = MatchSnapshotConverter.FromSnapshot(new CommandSnapshot(
      submission["command_id"].AsString(),
      submission["command_payload"].AsGodotDictionary().ToSystem()
    ));

    CommandResult commandResult;
    var response = new global::Godot.Collections.Dictionary<string, string>() {
      ["submission_id"] = submissionIdStr,
    };
    try {
      matchEngine.ExecuteCommand(command);
      commandResult = CommandResult.Accepted;
    }
    catch (Exception e) {
      commandResult = CommandResult.Rejected;
      response["reason"] = e.Message;
    }
    response["result"] = commandResult.ToString();


    var responseError = RpcId(remoteSenderId, MultiplayerMatch.MethodName.RespondToCommand, response);
    if (responseError != Error.Ok) {
      GD.PushError($"Unable to invoke ${MultiplayerMatch.MethodName.RespondToCommand} on peer {remoteSenderId}: {responseError}");
    }

    if (commandResult == CommandResult.Accepted) {
      UpdatePeerMatchState();
    }
  }
}
