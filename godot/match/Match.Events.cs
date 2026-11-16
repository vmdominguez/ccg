using System.Collections.Generic;
using Godot;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Godot.Match;

public partial class Match {
  [Signal] public delegate void MatchLogEntryProcessedEventHandler(int entryIndex);
  [Signal] public delegate void MatchStartedEventHandler(TaskBarrier barrier);
  [Signal]
  public delegate void TurnStartedEventHandler(
    string teamName,
    bool isPerspectivePlayerTeam,
    TaskBarrier barrier
  );
  [Signal] public delegate void CardPlayedEventHandler(int playerId, int cardHandIndex);
  [Signal] public delegate void WorkPlacementCompletedEventHandler(int wallSectionIndex);

  /// <summary>
  /// Groups events to synchronize animations.
  /// </summary>
  private static List<List<IEvent>> GroupEvents(IEnumerable<IEvent> events) {
    List<List<IEvent>> groups = [];

    var remainingEvents = new Queue<IEvent>(events);
    while (remainingEvents.Count > 0) {
      var @event = remainingEvents.Dequeue();
      List<IEvent> group = [@event];

      switch (@event) {
        // group consecutive like events of certain types
        case CardsDrawnEvent:
        case PlayerAPChangedEvent:
          while (remainingEvents.Count > 0) {
            var nextEvent = remainingEvents.Peek();
            if (nextEvent is not (CardsDrawnEvent or PlayerAPChangedEvent)) {
              break;
            }
            group.Add(remainingEvents.Dequeue());
          }
          break;
        case TurnStartedEvent:
          while (remainingEvents.Count > 0) {
            var nextEvent = remainingEvents.Peek();
            if (nextEvent is not (CardsDrawnEvent or PlayerAPChangedEvent or ScoresChangedEvent)) {
              break;
            }
            group.Add(remainingEvents.Dequeue());
          }
          break;
        case CardPlayedEvent:
          while (remainingEvents.Count > 0) {
            var nextEvent = remainingEvents.Peek();
            if (nextEvent is not (PlayerAPChangedEvent or ScoresChangedEvent)) {
              break;
            }
            group.Add(remainingEvents.Dequeue());
          }
          break;
      }

      groups.Add(group);
    }

    return groups;
  }

  private void HandleEvent(IEvent @event, TaskBarrier barrier) {
    switch (@event) {
      case MatchStartedEvent:
        EmitSignal(SignalName.MatchStarted, barrier);
        break;
      case TurnStartedEvent e:
        OnTeamTurnStarted(e);
        EmitSignal(SignalName.TurnStarted, e.Team.Name, e.Team.Players.ContainsKey(Context!.PerspectivePlayerId), barrier);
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
      case WorkPlacedEvent e:
        OnWorkPlaced(e, barrier);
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
    }
  }
}
