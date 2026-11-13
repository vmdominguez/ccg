using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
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

  private readonly Queue<MatchLogEntry> _matchLogEntries = new();
  private bool _processingMatchLogEntries = false;

  private async void OnCommandExecuted(object _, MatchLogEntry entry) {
    if (Debug) {
      GD.Print($"{entry.Command.Id}{(!entry.Events.Any() ? "" : ":")}");
      foreach (var @event in entry.Events) {
        GD.Print($"- {@event.Description}");
      }
    }

    _matchLogEntries.Enqueue(entry);

    if (!_processingMatchLogEntries) {
      _processingMatchLogEntries = true;

      while (_matchLogEntries.Count > 0) {
        var currentEntry = _matchLogEntries.Dequeue();
        var groups = GroupEvents(currentEntry.Events);
        if (groups.Count == 0) {
          continue;
        }

        foreach (var group in groups) {
          var groupBarrier = new TaskBarrier();
          foreach (var @event in group) {
            HandleEvent(@event, groupBarrier);
          }
          await groupBarrier.WaitAsync();
        }

        // find the index of the current entry
        var currentEntryIndex = Context?.Match.Log
          .Index()
          .Where(x => x.Item == currentEntry)
          .Select(x => x.Index)
          .DefaultIfEmpty(-1)
          .First() ?? -1;
        EmitSignal(SignalName.MatchLogEntryProcessed, currentEntryIndex);
      }

      _processingMatchLogEntries = false;
    }
  }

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
            if (nextEvent is not (CardsDrawnEvent or PlayerAPChangedEvent)) {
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
