using vmd.ccg.Core.Match;
using System.Collections;
using System.Reflection;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Core.Test;

/// <summary>
/// Static class for converting <see cref="MatchEngine"/> into a Verify snapshot-friendly data structure.
/// The point is to deduplicate domain objects in the snapshot and instead serialize them once and refer to them
/// by snapshot-local ids everywhere else. Events and triggers share a type-and-arguments representation.
/// </summary>
public static class MatchConverter {
  interface IVerification { string Id { get; } }
  sealed record CardDefinitionVerification(string Id, CardDefinition Definition) : IVerification;
  sealed record CardInstanceVerification(string Id, string DefinitionId, int CurrentCost) : IVerification;
  sealed record PlayerVerification(
    string Id,
    int PlayerId,
    bool Active,
    int AP,
    IReadOnlyList<string> Deck,
    IReadOnlyList<CardInstanceVerification> Hand
  ) : IVerification;
  sealed record TeamVerification(
    string Id,
    int TeamId,
    IReadOnlyList<PlayerVerification> Players,
    int Score
  ) : IVerification;
  sealed record WorkPlacementVerification(
    string Id,
    int TeamId,
    int PlayerId,
    string Work,
    WallVector Position
  ) : IVerification;
  sealed record WallSectionVerification(
    WallVector Size,
    IReadOnlyList<WorkPlacementVerification> Works
  );
  sealed record MatchLogEntryVerification(
    string CommandId,
    IReadOnlyList<ObjectVerification> Events
  );
  sealed record ObjectVerification(
    string Type,
    object Args
  );
  sealed record MatchVerification(
    IReadOnlyList<CardDefinitionVerification> Cards,
    IReadOnlyList<TeamVerification> Teams,
    IReadOnlyList<WallSectionVerification> Wall,
    IReadOnlyList<ObjectVerification> Triggers,
    IReadOnlyList<MatchLogEntryVerification> Log,
    bool Started,
    bool Completed,
    int Turn,
    string CurrentTeam
  );

  interface IVerificationCollection { string GetId(object domainObject); }
  /// <summary>
  /// Data structure tracking domain objects and their snapshot-local ids.
  /// </summary>
  /// <typeparam name="TDomain">The type of the domain object.</typeparam>
  /// <typeparam name="TVerification">The domain object's correspoinding snapshot record type.</typeparam>
  /// <param name="factory">A function to convert a domain object into its snapshot record.</param>
  private class VerificationCollection<TDomain, TVerification>(Func<int, TDomain, TVerification> factory)
    : IVerificationCollection
    where TDomain : notnull
    where TVerification : IVerification {
    private readonly Dictionary<TDomain, TVerification> _map = [];

    public IReadOnlyList<TVerification> Verifications => [.. _map.Values];

    public string GetId(TDomain domainObject) {
      return Convert(domainObject).Id;
    }

    string IVerificationCollection.GetId(object domainObject) {
      return GetId((TDomain)domainObject);
    }

    public TVerification Convert(TDomain domainObject) {
      if (_map.TryGetValue(domainObject, out var existingVerification)) {
        return existingVerification;
      }

      var verification = factory(_map.Count + 1, domainObject);
      _map[domainObject] = verification;
      return verification;
    }
  }

  public static ConversionResult Convert(MatchEngine match, IReadOnlyDictionary<string, object> _) {
    VerificationCollection<CardDefinition, CardDefinitionVerification> cardDefinitions
      = new((i, d) => new CardDefinitionVerification($"Card_{i}", d));
    VerificationCollection<CardInstance, CardInstanceVerification> cardInstances
      = new((i, c) => new CardInstanceVerification($"CardInstance_{i}", cardDefinitions.GetId(c.Definition), c.CurrentCost));
    VerificationCollection<Player, PlayerVerification> players
      = new((i, p) => new PlayerVerification(
          $"Player_{i}",
          p.Id,
          p.Active,
          p.AP,
          [.. GetNonPublicProperty<IReadOnlyCollection<CardDefinition>>(p, "Deck").Select(cardDefinitions.GetId)],
          [.. p.Hand.Select(cardInstances.Convert)]
        ));
    VerificationCollection<Team, TeamVerification> teams
      = new((i, t) => new TeamVerification($"Team_{i}", t.Id, [.. t.Players.Values.Select(players.Convert)], t.Score));
    VerificationCollection<WorkPlacement, WorkPlacementVerification> workPlacements
      = new((i, p) => new WorkPlacementVerification(
          $"WorkPlacement_{i}",
          p.TeamId,
          p.PlayerId,
          p.Work is CardDefinition cardDefinition ? cardDefinitions.GetId(cardDefinition) : $"Work_${p.Work.Id}",
          p.Position
        ));

    var collections = new Dictionary<Type, IVerificationCollection> {
      [typeof(CardDefinition)] = cardDefinitions,
      [typeof(CardInstance)] = cardInstances,
      [typeof(Player)] = players,
      [typeof(Team)] = teams,
      [typeof(WorkPlacement)] = workPlacements,
    };

    var teamVerifications = match.Teams.Select(teams.Convert).ToList();
    var wallVerification = match.Wall.Select(section => new WallSectionVerification(section.Size, [.. section.Works.Select(workPlacements.Convert)])).ToList();
    var logVerifications = match.Log.Select(entry => new MatchLogEntryVerification(
      entry.Command.Id,
      [.. entry.Events.Select(evt => ConvertObject(evt, collections))]
    )).ToList();
    var triggerVerifications = GetNonPublicProperty<IEnumerable>(match, "Triggers")
      .Cast<object>()
      .Select(trigger => ConvertObject(trigger, collections))
      .ToList();

    return new(
      info: new MatchVerification(
        [.. cardDefinitions.Verifications],
        teamVerifications,
        wallVerification,
        triggerVerifications,
        logVerifications,
        match.Started,
        match.Completed,
        match.Turn,
        teams.GetId(match.CurrentTeam)
      ),
      targets: []
    );
  }

  private static ObjectVerification ConvertObject(
    object value,
    IReadOnlyDictionary<Type, IVerificationCollection> collections
  ) {
    var args = value.GetType()
      .GetProperties(BindingFlags.Instance | BindingFlags.Public)
      .ToDictionary(property => property.Name, property => ConvertValue(property.GetValue(value), collections));

    return new ObjectVerification(value.GetType().Name, args);
  }

  private static T GetNonPublicProperty<T>(object instance, string propertyName) where T : class {
    var property = instance.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic)
      ?? throw new InvalidOperationException($"Non-public property '{instance.GetType().FullName}.{propertyName}' was not found.");

    return property.GetValue(instance) as T
      ?? throw new InvalidOperationException($"Non-public property '{instance.GetType().FullName}.{propertyName}' was not a {typeof(T).FullName}.");
  }

  private static object? ConvertValue(
    object? value,
    IReadOnlyDictionary<Type, IVerificationCollection> collections
  ) {
    return value switch {
      null => null,
      IDictionary dictionary => dictionary
        .Keys
        .Cast<object>()
        .ToDictionary(
          key => ConvertValue(key, collections)!,
          key => ConvertValue(dictionary[key], collections)
        ),
      IEnumerable enumerable when value is not string => enumerable
        .Cast<object?>()
        .Select(item => ConvertValue(item, collections))
        .ToList(),
      _ => collections.TryGetValue(value.GetType(), out var collection) ? collection.GetId(value) : value,
    };
  }
}
