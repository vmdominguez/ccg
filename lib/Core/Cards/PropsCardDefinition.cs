using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Cards;

public sealed record PropsCardDefinition(int Id, int BaseCost, int ScoreDelta)
  : SimpleEffectCardDefinition(
    Id,
    BaseCost,
    (ctx, player, _, _) => {
      var team = ctx.MatchEngine.Teams.FirstOrDefault(t => t.Players.ContainsKey(player.Id))
        ?? throw new ArgumentException($"Player with id {player.Id} not found in the match");

      return new SetScoresAction(new Dictionary<Team, int>() {
        [team] = team.Score + ScoreDelta,
      });
    }
  ) { }
