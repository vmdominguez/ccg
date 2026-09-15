namespace vmd.ccg.Core.Serialization;

using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Commands;

/// <summary>
/// Converts between <see cref="MatchEngine"/> and <see cref="MatchSnapshot"/>.
/// </summary>
public static class MatchSnapshotConverter {
  private static readonly Dictionary<string, FromDictionary<ICommand>> _commandRegistry = new() {
    [StartMatchCommand.CommandId] = StartMatchCommand.FromDictionary,
    [PlayCardCommand.CommandId] = PlayCardCommand.FromDictionary,
  };
  public static IReadOnlyDictionary<string, FromDictionary<ICommand>> CommandRegistry => _commandRegistry;

  public static MatchSnapshot ToSnapshot(Match match) => new(
    1,
    match.Wall.Select(section => section.Size),
    match.Teams.Select(ToSnapshot),
    match.Log.Select(ToSnapshot)
  );

  public static TeamSnapshot ToSnapshot(Team team) => new(
      team.Name,
      team.Players.Values.Select(ToSnapshot)
    );

  public static PlayerSnapshot ToSnapshot(Player player) => new(
      player.Id,
      player.Name,
      player.InitialCardIds,
      player.BaseAP
    );

  public static CommandSnapshot ToSnapshot(MatchLogEntry entry)
    => new(entry.Command.Id, entry.Command.ToDictionary());

  public static async Task<Match> FromSnapshot(
    MatchSnapshot matchSnapshot,
    IReadOnlyCardRepository repo,
    CancellationToken ct = default
  ) {
    var match = new Match(
      matchSnapshot.WallSectionSizes,
      await Task.WhenAll(matchSnapshot.Teams.Select(p => FromSnapshot(p, repo, ct)))
    );

    foreach (var commandDto in matchSnapshot.CommandLog) {
      var command = FromSnapshot(commandDto);
      match.ExecuteCommand(command);
    }

    return match;
  }

  public static async Task<Team> FromSnapshot(TeamSnapshot teamSnapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
    teamSnapshot.Name,
    await Task.WhenAll(teamSnapshot.Players.Select(p => FromSnapshot(p, repo, ct)))
  );

  public static async Task<Player> FromSnapshot(PlayerSnapshot playerSnapshot, IReadOnlyCardRepository repo, CancellationToken ct = default) => new(
      playerSnapshot.PlayerId,
      playerSnapshot.Name,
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

  public static ICommand FromSnapshot(CommandSnapshot commandSnapshot) {
    if (!_commandRegistry.TryGetValue(commandSnapshot.CommandId, out var factory)) {
      throw new InvalidOperationException($"No implementation found for {commandSnapshot.CommandId}");
    }

    return factory(commandSnapshot.Payload);
  }
}
