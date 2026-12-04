using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Match.AI;

public static class AIMatchController {
  private record PlayCandidate(IMatchState MatchState, int PlayerId, int CardIndex) {
    public Player Player => MatchState.Players[PlayerId];
    public CardInstance CardInstance => Player.Hand[CardIndex];
  }

  public static ICommand GetCommand(IMatchState matchState) {
    var player = matchState.CurrentTeam.Players.Values.FirstOrDefault(p => p.Active)
      ?? throw new InvalidOperationException("Can't find an active player");

    // first try to play a card: work cards of highest value first, followed by others
    var playCardCommand = player.Hand
      .Index()
      .OrderByDescending(pair => pair.Item.Definition switch {
        IWorkValues workValues => 1 + workValues.TotalValue,
        _ => 0,
      })
      .Select(pair => TryGetPlayCardCommand(new PlayCandidate(matchState, player.Id, pair.Index)))
      .FirstOrDefault(command => command is not null);
    if (playCardCommand is not null) {
      return playCardCommand;
    }

    // otherwise just end the player's turn
    return new EndTurnCommand(player.Id);
  }

  private static PlayCardCommand? TryGetPlayCardCommand(PlayCandidate candidate) {
    if (candidate.CardInstance.CurrentCost > candidate.Player.AP) {
      return null;
    }

    return GetPotentialPlayCardArgs(candidate)
      .Where(args => candidate.CardInstance.CurrentCost + candidate.CardInstance.Definition.PlayCost(candidate.MatchState, candidate.Player, args) <= candidate.Player.AP)
      .Select(args => new PlayCardCommand(candidate.PlayerId, candidate.CardIndex, args))
      .FirstOrDefault();
  }

  private static IEnumerable<IPlayCardArgs?> GetPotentialPlayCardArgs(PlayCandidate candidate) {
    if (candidate.CardInstance.Definition is WorkCardDefinition workCardDefinition) {
      // any wall section position where the work can be placed
      return candidate.MatchState.Wall
        .SelectMany((section, sectionIndex) => section.Positions.Select(position => new PlayWorkCardArgs(sectionIndex, position)))
        .Where(args
          => candidate.MatchState.Wall[args.WallSectionIndex].CanPlace(workCardDefinition.Size, args.Position)
            && workCardDefinition.CanPlay(candidate.MatchState, candidate.Player, args))
        // randomize order
        .OrderBy(_ => Random.Shared.NextInt64());
    }
    else {
      return [null];
    }
  }
}
