using System;
using System.Collections.Generic;
using Godot;
using vmd.ccg.Core.Match;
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

  private record EventContext<TEvent>(IMatchState MatchState, TEvent Event, TaskBarrier Barrier) where TEvent : IEvent;

  private void HandleEvent(IMatchState matchState, IEvent @event, TaskBarrier barrier) {
    EventContext<TEvent> CreateContext<TEvent>(TEvent e) where TEvent : IEvent => new(matchState, e, barrier);

    switch (@event) {
      case MatchStartedEvent e:
        OnMatchStarted(CreateContext(e));
        break;
      case TurnStartedEvent e:
        OnTeamTurnStarted(CreateContext(e));
        break;
      case PlayerAPChangedEvent e:
        OnPlayerAPChanged(CreateContext(e));
        break;
      case CardsDrawnEvent e:
        OnCardsDrawn(CreateContext(e));
        break;
      case CardPlayedEvent e:
        OnCardPlayed(CreateContext(e));
        break;
      case CardInstanceCostsChangedEvent e:
        OnCardInstanceCostsChanged(CreateContext(e));
        break;
      case WorkPlacedEvent e:
        OnWorkPlaced(CreateContext(e));
        break;
      case WorkPlacementScoredEvent e:
        OnWorkPlacementTriggerActivated(CreateContext(e));
        break;
      case ScoresChangedEvent e:
        UpdateTeamScores(CreateContext(e));
        break;
      case PlayerTurnEndedEvent e:
        OnPlayerTurnEnded(CreateContext(e));
        break;
      case TeamTurnEndedEvent e:
        OnTeamTurnEnded(CreateContext(e));
        break;
      case MatchCompletedEvent e:
        OnMatchCompleted(CreateContext(e));
        break;
    }
  }
}
