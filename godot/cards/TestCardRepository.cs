using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Serialization;
using vmd.ccg.Core.Serialization.Json;

namespace vmd.ccg.Cards;

/// <summary>
/// A <see cref="IReadOnlyCardRepository"/> implementation that generates cards.
/// </summary>
[GlobalClass]
public partial class TestCardRepository : Resource, IReadOnlyCardRepository {
  private readonly Random rnd = new();
  private static readonly JsonMatchSnapshotCodec codec = new();

  public record TestCardDefinition(Guid Id, string Name, int BaseCost) : ICardDefinition { }

  protected internal readonly Dictionary<Guid, ICardDefinition> cards = [];

  public ValueTask<ICardDefinition> Get(Guid id, CancellationToken ct = default) {
    if (cards.TryGetValue(id, out ICardDefinition value)) {
      return ValueTask.FromResult(value);
    }

    var card = new TestCardDefinition(
      id,
      $"Card {cards.Count + 1}",
      rnd.Next(1, 5)
    );
    cards[id] = card;

    return ValueTask.FromResult<ICardDefinition>(card);
  }

  public ValueTask<bool> Has(Guid id, CancellationToken ct = default) {
    return ValueTask.FromResult(true);
  }

  public static Task<MatchEngine> LoadPreviewMatch(CancellationToken token = default) {
    var json = FileAccess.GetFileAsString("res://testdata/match-started.json");
    var dto = codec.Deserialize(codec.Encoding.GetBytes(json));
    return MatchSnapshotConverter.FromDto(dto, new TestCardRepository(), token);
  }
}
