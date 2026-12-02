using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Simulation;

public record NoopCardDefinition(int Id, int BaseCost) : CardDefinition(Id, BaseCost) {
  internal override void Play(IResolutionContext context, Player player, CardInstance card, IPlayCardArgs? args = null) {
    // no-op
  }
}
