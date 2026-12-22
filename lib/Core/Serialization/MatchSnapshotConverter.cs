namespace vmd.ccg.Core.Serialization;

using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Triggers;

/// <summary>
/// Converts between <see cref="IMatchState"/> and <see cref="MatchSnapshot"/>.
/// </summary>
public static class MatchSnapshotConverter {
  private static readonly Dictionary<string, FromDictionary<ICommand>> _commandRegistry = new() {
    [StartMatchCommand.CommandId] = StartMatchCommand.FromDictionary,
    [PlayCardCommand.CommandId] = PlayCardCommand.FromDictionary,
    [EndTurnCommand.CommandId] = EndTurnCommand.FromDictionary,
  };
  private static readonly Dictionary<string, FromDictionary<InitialTrigger>> _initialTriggerRegistry = new() {
    [MatchPointWinCondition.TriggerId] = MatchPointWinCondition.FromDictionary,
  };
  internal static IReadOnlyDictionary<string, FromDictionary<ICommand>> CommandRegistry => _commandRegistry;
  internal static IReadOnlyDictionary<string, FromDictionary<InitialTrigger>> InitialTriggerRegistry => _initialTriggerRegistry;

  public static MatchSnapshot ToSnapshot(IMatchState match) => new(
    1,
    match.Wall.Select(section => section.Size),
    match.Teams.Select(ToSnapshot),
    match.InitialTriggers.Select(ToSnapshot),
    match.Log.Select(ToSnapshot)
  );

  public static TeamSnapshot ToSnapshot(Team team) => new(
      team.Id,
      team.Players.Values.Select(ToSnapshot)
    );

  public static PlayerSnapshot ToSnapshot(Player player) => new(
      player.Id,
      player.InitialCardIds,
      player.BaseAP
    );

  public static TriggerSnapshot ToSnapshot(InitialTrigger trigger)
    => new(trigger.Id, trigger.ToDictionary());

  public static CommandSnapshot ToSnapshot(MatchLogEntry entry) => ToSnapshot(entry.Command);

  public static CommandSnapshot ToSnapshot(ICommand command)
    => new(command.Id, command.ToDictionary());

  public static async Task<MatchEngine> FromSnapshot(
    MatchSnapshot matchSnapshot,
    IReadOnlyCardRepository repo,
    CancellationToken ct = default
  ) {
    var match = new MatchEngine(
      matchSnapshot.WallSectionSizes,
      await Task.WhenAll(matchSnapshot.Teams.Select(p => FromSnapshot(p, repo, ct))),
      [.. matchSnapshot.InitialTriggers.Select(FromSnapshot)]
    );

    foreach (var commandDto in matchSnapshot.CommandLog) {
      var command = FromSnapshot(commandDto);
      match.ExecuteCommand(command);
    }

    return match;
  }

  public static async Task<Team> FromSnapshot(TeamSnapshot teamSnapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
    teamSnapshot.TeamId,
    await Task.WhenAll(teamSnapshot.Players.Select(p => FromSnapshot(p, repo, ct)))
  );

  public static async Task<Player> FromSnapshot(PlayerSnapshot playerSnapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
      playerSnapshot.PlayerId,
      await Task.WhenAll(playerSnapshot.InitialCards.Select(async id => {
        try {
          return await repo.Get(id, ct);
        }
        catch (KeyNotFoundException ex) {
          throw new InvalidOperationException($"Card definition for id {id} was not found.", ex);
        }
      })),
      playerSnapshot.BaseAP
  );

  public static InitialTrigger FromSnapshot(TriggerSnapshot triggerSnapshot) {
    if (!_initialTriggerRegistry.TryGetValue(triggerSnapshot.TriggerId, out var factory)) {
      throw new InvalidOperationException($"No implementation found for {triggerSnapshot.TriggerId}");
    }

    return factory(triggerSnapshot.Payload);
  }

  public static ICommand FromSnapshot(CommandSnapshot commandSnapshot) {
    if (!_commandRegistry.TryGetValue(commandSnapshot.CommandId, out var factory)) {
      throw new InvalidOperationException($"No implementation found for {commandSnapshot.CommandId}");
    }

    return factory(commandSnapshot.Payload);
  }
}
