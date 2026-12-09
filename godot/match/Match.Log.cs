using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  private void Print(MatchLogEntry entry) {
    GD.Print($"{entry.Command.Id}{(!entry.Events.Any() ? "" : ":")}");

    foreach (var @event in entry.Events) {
      GD.Print($"- {(Context?.EntityMap is { } entityMap ? EventToString(entityMap, @event) : @event.Description)}");
    }
  }

  private static string EventToString(EntityMap entityMap, IEvent @event) => @event switch {
    TurnStartedEvent e => $"{entityMap.Teams[e.Team.Id].Name} started their turn",
    PlayerAPChangedEvent e => $"{entityMap.Players[e.Player.Id].Name} AP set to {e.AP}{(e.StartAP is null ? "" : $", start AP set to {e.StartAP}")})",
    CardsDrawnEvent e => $"{entityMap.Players[e.Player.Id].Name} drew [{string.Join(", ", e.Cards.Select(card => entityMap.Cards[card.Definition.Id].Name))}]",
    CardPlayedEvent e => $"{entityMap.Players[e.Player.Id].Name} played {entityMap.Cards[e.Card.Definition.Id].Name} ({e.Cost} AP)",
    WorkPlacedEvent e => $"{entityMap.Players[e.Player.Id].Name} placed work {entityMap.Works[e.Placement.Work.Id].Name} at {e.Placement.Position} in wall section {e.WallSectionIndex}",
    WorkPlacementScoredEvent e => $"{entityMap.Works[e.Trigger.WorkPlacement.Work.Id].Name} (wall section {e.Trigger.WallSectionIndex}, {e.Trigger.WorkPlacement.Position}) scored",
    ScoresChangedEvent e => string.Join(", ", e.ScoreChanges.Select(pair => $"{entityMap.Teams[pair.Key.Id].Name} score set to {pair.Value.Item1} ({(pair.Value.Item2 < 0 ? "" : "+")}{pair.Value.Item2})")),
    TeamTurnEndedEvent e => $"{entityMap.Teams[e.Team.Id].Name} ended their turn",
    CardInstancesChangedEvent e => CardInstancesChangedEventToString(entityMap, e),
    _ => @event.Description,
  };

  private static string CardInstancesChangedEventToString(EntityMap entityMap, CardInstancesChangedEvent e) {
    var s = $"{entityMap.Players[e.Player.Id].Name} cards in hand changed:";

    foreach (var (cardIndex, changes) in e.Changes) {
      s += $"\n  - {cardIndex} ({entityMap.Cards[e.Player.Hand[cardIndex].Definition.Id].Name}):";
      if (changes.Cost is { } cost) {
        s += $"\n    - cost {cost.Cost} ({(cost.Delta > 0 ? "+" : "")}{cost.Delta})";
      }
      if (changes.Effects is { } effects) {
        var f = "";
        if (effects.Added is { } added) {
          f += $"added: [{string.Join(", ", added.Select(effect => effect.GetType()))}]";
        }
        if (effects.Added is not null && effects.Removed is not null) {
          f += "; ";
        }
        if (effects.Removed is { } removed) {
          f += $"removed: [{string.Join(", ", removed.Select(effect => effect.GetType()))}]";
        }

        s += $"\n.   - effects ({f})";
      }
    }

    return s;
  }
}
