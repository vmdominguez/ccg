namespace vmd.ccg.Core.Cards;

/// <summary>
/// Interface defining operations for obtaining <see cref="CardDefinition"/> based on id.
/// </summary>
public interface IReadOnlyCardRepository {
  /// <summary>
  /// Determines if the repository contains a definition for <paramref name="id"/>.
  /// </summary>
  /// <param name="id">The id of the card definition to look up.</param>
  /// <returns>true if the repository contains a card definition with the given id.</returns>
  ValueTask<bool> Has(Guid id, CancellationToken ct = default);
  /// <summary>
  /// Retrieves the card definition corresponding to <paramref name="id"/>.
  /// </summary>
  /// <param name="id">The id of the card definition to retrieve.</param>
  /// <returns>The <see cref="CardDefinition"/> with the given id.</returns>
  /// <exception cref="KeyNotFoundException">
  /// Thrown when no value exists for <paramref name="id"/>.
  /// </exception>
  ValueTask<CardDefinition> Get(Guid id, CancellationToken ct = default);
}
