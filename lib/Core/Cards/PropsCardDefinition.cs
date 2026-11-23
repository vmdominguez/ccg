using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Cards;

public sealed record PropsCardDefinition(Guid Id, int BaseCost, int ScoreDelta)
  : SimpleEffectCardDefinition(
    Id,
    "Props",
    BaseCost,
    $"Add {ScoreDelta} to your team's score.",
    (ctx, player, _) => {
      var team = ctx.MatchEngine.Teams.FirstOrDefault(t => t.Players.ContainsKey(player.Id))
        ?? throw new ArgumentException($"Player with id {player.Id} not found in the match");

      return new SetScoresAction(new Dictionary<Team, int>() {
        [team] = team.Score + ScoreDelta,
      });
    }
  ) { }
