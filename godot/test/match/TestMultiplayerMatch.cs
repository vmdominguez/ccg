using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Channels;
using System.Threading.Tasks;
using GdUnit4;
using Godot;
using NSubstitute;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Serialization;
using vmd.ccg.Core.Serialization.Json;
using vmd.ccg.Core.Simulation;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Test.Match;

[RequireGodotRuntime]
[TestSuite]
public class TestMultiplayerMatch {
  [TestCase]
  public static void SendsSubmittedCommandsToServer() {
    /* This test exercises selected MultiplayerMatch logic without involving any actual network calls. */

    var multiplayerMatch = new MultiplayerMatch(Substitute.For<IMatchSnapshotCodec>(), Substitute.For<IReadOnlyCardRepository>());
    var clientMatch = new TestMatchChild();
    multiplayerMatch.AddChild(clientMatch);
    Assertions.AddNode(multiplayerMatch);

    var tree = multiplayerMatch.GetTree();
    var path = multiplayerMatch.GetPath();
    using var multiplayer = new RecordingMultiplayerApi();
    tree.SetMultiplayer(multiplayer, path);
    try {
      var submissionId = Guid.NewGuid();
      var command = new PlayCardCommand(12, 3, new PlayWorkCardArgs(2, new WallVector(4, 5)));
      clientMatch.Submit(new CommandSubmission(submissionId, command));

      Assertions.AssertThat(multiplayer.Calls.Count).IsEqual(1);
      var call = multiplayer.Calls[0];
      Assertions.AssertThat(call.Peer).IsEqual(1);
      Assertions.AssertObject(call.Source).IsSame(multiplayerMatch);
      Assertions.AssertThat(call.Method.ToString()).IsEqual(MultiplayerMatchServer.MethodName.SubmitCommand.ToString());
      Assertions.AssertThat(call.Arguments.Length).IsEqual(1);
      Assertions.AssertThat(call.Arguments[0].VariantType).IsEqual(Variant.Type.Dictionary);

      var submission = call.Arguments[0].AsGodotDictionary();
      Assertions.AssertThat(submission.Count).IsEqual(3);
      Assertions.AssertThat(submission["submission_id"].AsString()).IsEqual(submissionId.ToString());
      Assertions.AssertThat(submission["command_id"].AsString()).IsEqual(PlayCardCommand.CommandId);
      Assertions.AssertThat(submission["command_payload"].VariantType).IsEqual(Variant.Type.Dictionary);

      var payload = submission["command_payload"].AsGodotDictionary().ToSystem();
      AssertDictionariesEqual(MatchSnapshotConverter.ToSnapshot(command).Payload, payload);
    }
    finally {
      tree.SetMultiplayer(null, path);
    }
  }

  [TestCase]
  public static async Task SendsCommandsAndMatchStateAmongstPeers() {
    Error error;

    var serverPeer = new ENetMultiplayerPeer();
    var clientPeer = new ENetMultiplayerPeer();
    var root = new Node();
    Assertions.AddNode(root);
    var tree = root.GetTree();

    var serverRoot = new Node { Name = "ServerPeer" };
    root.AddChild(serverRoot);
    var clientRoot = new Node { Name = "ClientPeer" };
    root.AddChild(clientRoot);

    var serverApi = new SceneMultiplayer();
    var clientApi = new SceneMultiplayer();
    var serverMultiplayerSet = false;
    var clientMultiplayerSet = false;

    try {
      error = serverPeer.CreateServer(0);
      if (error != Error.Ok) {
        throw new InvalidOperationException($"Could not create ENet server: {error}");
      }
      var port = serverPeer.Host.GetLocalPort();

      serverApi.MultiplayerPeer = serverPeer;
      tree.SetMultiplayer(serverApi, serverRoot.GetPath());
      serverMultiplayerSet = true;
      tree.SetMultiplayer(clientApi, clientRoot.GetPath());
      clientMultiplayerSet = true;

      var serverMonitor = Assertions.AssertSignal(serverApi).StartMonitoring();
      var clientMonitor = Assertions.AssertSignal(clientApi).StartMonitoring();

      error = clientPeer.CreateClient("127.0.0.1", port);
      if (error != Error.Ok) {
        throw new InvalidOperationException($"Could not connect ENet client: {error}");
      }
      clientApi.MultiplayerPeer = clientPeer;

      var matchEngine = new MatchBuilder()
        .WithPlayer(p => p.WithDeck([.. Enumerable.Repeat(new NoopCardDefinition(0, 0), 10)]))
        .Build();
      var cardRepo = Substitute.For<IReadOnlyCardRepository>();
      cardRepo.Get(default).Returns(callInfo => new NoopCardDefinition(callInfo.ArgAt<int>(0), 0));

      var serverMatchHarness = new MultiplayerMatchServer(matchEngine, new JsonMatchSnapshotCodec(), cardRepo) { Name = "Match" };
      serverRoot.AddChild(serverMatchHarness, forceReadableName: true);
      var clientMatchHarness = new MultiplayerMatch(new JsonMatchSnapshotCodec(), cardRepo) { Name = "Match" };
      clientRoot.AddChild(clientMatchHarness, forceReadableName: true);

      await clientMonitor.IsEmitted(MultiplayerApi.SignalName.ConnectedToServer).WithTimeout(500);
      await serverMonitor.IsEmitted(
        MultiplayerApi.SignalName.PeerConnected, clientApi.GetUniqueId()
      ).WithTimeout(500);

      var serverMatch = new TestMatchChild();
      serverMatchHarness.AddChild(serverMatch);
      var clientMatch = new TestMatchChild();
      clientMatchHarness.AddChild(clientMatch);

      var serverStartExecuted = serverMatch.WaitForCommandExecutedAsync().WaitAsync(TimeSpan.FromSeconds(5));
      var clientStartExecuted = clientMatch.WaitForCommandExecutedAsync().WaitAsync(TimeSpan.FromSeconds(5));

      /* Start the match and ensure both server and client states are updated. */

      serverMatchHarness.StartMatch();

      var startMatchResults = await Task.WhenAll(serverStartExecuted, clientStartExecuted);

      Assertions.AssertThat(serverMatch.CommandExecutedCount).IsEqual(1);
      Assertions.AssertThat(clientMatch.CommandExecutedCount).IsEqual(1);

      AssertMatchStateEqual(matchEngine, startMatchResults[0]);
      AssertMatchStateEqual(matchEngine, startMatchResults[1]);


      /* Submit an invalid command from the client. */

      var invalidSubmissionId = Guid.NewGuid();
      var invalidCommandResponseWaiter = clientMatch.WaitForCommandResponseAsync()
        .WaitAsync(TimeSpan.FromSeconds(5));
      clientMatch.Submit(new(invalidSubmissionId, new StartMatchCommand()));
      var invalidCommandResponse = await invalidCommandResponseWaiter;
      Assertions.AssertThat(invalidCommandResponse.Id).IsEqual(invalidSubmissionId);
      Assertions.AssertThat(invalidCommandResponse.Result).IsEqual(CommandResult.Rejected);
      Assertions.AssertString(invalidCommandResponse.Reason).IsNotNull();
      Assertions.AssertThat(serverMatch.CommandExecutedCount).IsEqual(1);
      Assertions.AssertThat(clientMatch.CommandExecutedCount).IsEqual(1);


      /* Submit a valid command from the client. */

      var validClientSubmissionId = Guid.NewGuid();
      var validClientCommandResponseWaiter = clientMatch.WaitForCommandResponseAsync()
        .WaitAsync(TimeSpan.FromSeconds(5));
      var validClientCommandExecutedOnServer = serverMatch.WaitForCommandExecutedAsync().WaitAsync(TimeSpan.FromSeconds(5));
      var validClientCommandExectedOnClient = clientMatch.WaitForCommandExecutedAsync().WaitAsync(TimeSpan.FromSeconds(5));
      clientMatch.Submit(new(validClientSubmissionId, new PlayCardCommand(0, 0)));
      var validClientCommandResponse = await validClientCommandResponseWaiter;
      Assertions.AssertThat(validClientCommandResponse.Id).IsEqual(validClientSubmissionId);
      Assertions.AssertThat(validClientCommandResponse.Result)
        .AppendFailureMessage(validClientCommandResponse.Reason ?? "unknown reason")
        .IsEqual(CommandResult.Accepted);
      Assertions.AssertThat(serverMatch.CommandExecutedCount).IsEqual(2);
      Assertions.AssertThat(clientMatch.CommandExecutedCount).IsEqual(2);
      var validClientCommandResults = await Task.WhenAll(validClientCommandExecutedOnServer, validClientCommandExectedOnClient);
      AssertMatchStateEqual(matchEngine, validClientCommandResults[0]);
      AssertMatchStateEqual(matchEngine, validClientCommandResults[1]);


      /* Submit a valid command from the server. */

      var validServerSubmissionId = Guid.NewGuid();
      var validServerCommandResponseWaiter = clientMatch.WaitForCommandResponseAsync()
        .WaitAsync(TimeSpan.FromSeconds(5));
      var validServerCommandExecutedOnServer = serverMatch.WaitForCommandExecutedAsync().WaitAsync(TimeSpan.FromSeconds(5));
      var validServerCommandExectedOnClient = clientMatch.WaitForCommandExecutedAsync().WaitAsync(TimeSpan.FromSeconds(5));
      clientMatch.Submit(new(validServerSubmissionId, new EndTurnCommand(0)));
      var validServerCommandResponse = await validServerCommandResponseWaiter;
      Assertions.AssertThat(validServerCommandResponse.Id).IsEqual(validServerSubmissionId);
      Assertions.AssertThat(validServerCommandResponse.Result)
        .AppendFailureMessage(validServerCommandResponse.Reason ?? "unknown reason")
        .IsEqual(CommandResult.Accepted);
      Assertions.AssertThat(serverMatch.CommandExecutedCount).IsEqual(3);
      Assertions.AssertThat(clientMatch.CommandExecutedCount).IsEqual(3);
      var validServerCommandResults = await Task.WhenAll(validServerCommandExecutedOnServer, validServerCommandExectedOnClient);
      AssertMatchStateEqual(matchEngine, validServerCommandResults[0]);
      AssertMatchStateEqual(matchEngine, validServerCommandResults[1]);
    }
    finally {
      clientPeer.Close();
      serverPeer.Close();

      if (clientMultiplayerSet) {
        tree.SetMultiplayer(null, clientRoot.GetPath());
      }
      if (serverMultiplayerSet) {
        tree.SetMultiplayer(null, serverRoot.GetPath());
      }
    }
  }

  private static void AssertDictionariesEqual(IDictionary expected, IDictionary actual) {
    Assertions.AssertThat(actual.Count).IsEqual(expected.Count);
    foreach (DictionaryEntry entry in expected) {
      Assertions.AssertThat(actual.Contains(entry.Key)).IsTrue();
      var value = actual[entry.Key];
      if (entry.Value is IDictionary nested) {
        if (value is IDictionary actualNested) {
          AssertDictionariesEqual(nested, actualNested);
        }
        else {
          Assertions.AssertThat(value is IDictionary).IsTrue();
        }
      }
      else {
        Assertions.AssertThat(Equals(value, entry.Value))
          .AppendFailureMessage($"Mismatch for dictionary key {entry.Key}")
          .IsTrue();
      }
    }
  }

  private static void AssertMatchStateEqual(MatchEngine matchEngine, (IMatchState State, MatchLogEntry Entry) commandExecuted) {
    var (matchState, entry) = commandExecuted;
    Assertions.AssertObject(entry.Command).IsEqual(matchEngine.Log[^1].Command);
    static IEnumerable<(Type Type, string Description)> mapEvents(MatchLogEntry entry) => entry.Events.Select(evt => (Type: evt.GetType(), evt.Description));
    Assertions.AssertArray(mapEvents(entry)).ContainsExactly(mapEvents(matchEngine.Log[^1]));
    var expectedJson = JsonNode.Parse(JsonMatchSerializer.ToJson(matchEngine));
    var actualJson = JsonNode.Parse(JsonMatchSerializer.ToJson(matchState));
    Assertions.AssertThat(JsonNode.DeepEquals(expectedJson, actualJson)).IsTrue();
  }
}

public partial class RecordingMultiplayerApi : MultiplayerApiExtension {
  public record RpcCall(int Peer, GodotObject Source, StringName Method, Variant[] Arguments);

  public List<RpcCall> Calls { get; } = [];

  public override Error _ObjectConfigurationAdd(GodotObject @object, Variant configuration) => Error.Ok;
  public override Error _ObjectConfigurationRemove(GodotObject @object, Variant configuration) => Error.Ok;
  public override Error _Poll() => Error.Ok;

  public override Error _Rpc(int peer, GodotObject @object, StringName method, global::Godot.Collections.Array args) {
    Calls.Add(new(peer, @object, method, [.. args]));
    return Error.Ok;
  }
}

public partial class TestMatchChild : Node, IMatch {
  private readonly Channel<CommandSubmissionResponse> _commandResponses =
    Channel.CreateUnbounded<CommandSubmissionResponse>();
  private readonly Channel<(IMatchState State, MatchLogEntry Entry)> _commandExecutions =
    Channel.CreateUnbounded<(IMatchState, MatchLogEntry)>();

  public event EventHandler<IMatch, CommandSubmission>? CommandSubmitted;

  public void Submit(CommandSubmission submission) => CommandSubmitted?.Invoke(this, submission);

  public Task<CommandSubmissionResponse> WaitForCommandResponseAsync() =>
    _commandResponses.Reader.ReadAsync().AsTask();

  public Task<(IMatchState State, MatchLogEntry Entry)> WaitForCommandExecutedAsync() =>
    _commandExecutions.Reader.ReadAsync().AsTask();

  public int CommandExecutedCount { get; private set; }

  public void OnCommandResponse(CommandSubmissionResponse response) {
    if (!_commandResponses.Writer.TryWrite(response)) {
      throw new InvalidOperationException("Could not queue command response");
    }
  }

  public void OnCommandExecuted(IMatchState matchState, MatchLogEntry entry) {
    CommandExecutedCount++;
    if (!_commandExecutions.Writer.TryWrite((matchState, entry))) {
      throw new InvalidOperationException("Could not queue command execution");
    }
  }
}
