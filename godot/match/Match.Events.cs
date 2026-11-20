using System;
using System.Collections.Generic;
using Godot;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Match.Triggers;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  [Signal] public delegate void MatchLogEntryProcessedEventHandler(int entryIndex);
  [Signal] public delegate void CardPlayedEventHandler(int playerId, int cardHandIndex);
  [Signal] public delegate void WorkPlacementCompletedEventHandler(int wallSectionIndex);
  [Signal] public delegate void MatchCompletedEventHandler();

  /// <summary>
  /// Groups events to synchronize animations.
  /// </summary>
  private static List<List<IEvent>> GroupEvents(IEnumerable<IEvent> events) {
    List<List<IEvent>> groups = [];

    var remainingEvents = new Queue<IEvent>(events);
    while (remainingEvents.Count > 0) {
      var @event = remainingEvents.Dequeue();
      List<IEvent> group = [@event];

      HashSet<Type> likeTypes = @event switch {
        TurnStartedEvent => [typeof(CardsDrawnEvent), typeof(PlayerAPChangedEvent), typeof(ScoresChangedEvent), typeof(WorkPlacementScoredEvent)],
        CardsDrawnEvent or PlayerAPChangedEvent => [typeof(CardsDrawnEvent), typeof(PlayerAPChangedEvent), typeof(CardInstanceCostsChangedEvent)],
        CardPlayedEvent => [typeof(PlayerAPChangedEvent), typeof(ScoresChangedEvent), typeof(CardInstanceCostsChangedEvent)],
        _ => [],
      };

      if (likeTypes.Count != 0) {
        while (remainingEvents.Count > 0) {
          var nextEvent = remainingEvents.Peek();
          if (!likeTypes.Contains(nextEvent.GetType())) {
            break;
          }
          group.Add(remainingEvents.Dequeue());
        }
      }

      groups.Add(group);
    }

    return groups;
  }

  private void HandleEvent(IEvent @event, TaskBarrier barrier) {
    switch (@event) {
      case MatchStartedEvent:
        OnMatchStarted(barrier);
        break;
      case TurnStartedEvent e:
        OnTeamTurnStarted(e, barrier);
        break;
      case PlayerAPChangedEvent e:
        OnPlayerAPChanged(e);
        break;
      case CardsDrawnEvent e:
        OnCardsDrawn(e, barrier);
        break;
      case CardPlayedEvent e:
        OnCardPlayed(e, barrier);
        break;
      case CardInstanceCostsChangedEvent e:
        OnCardInstanceCostsChanged(e);
        break;
      case WorkPlacedEvent e:
        OnWorkPlaced(e, barrier);
        break;
      case WorkPlacementScoredEvent e:
        OnWorkPlacementTriggerActivated(e);
        break;
      case ScoresChangedEvent e:
        UpdateTeamScores(e);
        break;
      case PlayerTurnEndedEvent e:
        OnPlayerTurnEnded(e);
        break;
      case TeamTurnEndedEvent e:
        OnTeamTurnEnded(e);
        break;
      case MatchCompletedEvent e:
        OnMatchCompleted(e, barrier);
        break;
    }
  }
}
