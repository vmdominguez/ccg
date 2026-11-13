using System.Collections;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Cards;

/// <summary>
/// Interface from which all card play argument data structures derive.
/// </summary>
public interface IPlayCardArgs {
  public string Id { get; }
  internal IDictionary ToDictionary();
}

/// <summary>
/// Represents the definition of a single card.
/// </summary>
public abstract record CardDefinition(Guid Id, string Name, int BaseCost, string? Description = null) {
  public virtual int PlayCost(IMatchState match, Player player, IPlayCardArgs? args = null) => 0;
  internal abstract void Play(IResolutionContext context, Player player, IPlayCardArgs? args = null);
}
