using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Match;

public partial class Match {
  [Signal]
  public delegate void TurnStartedEventHandler(
    int playerId,
    string playerName,
    bool isPerspectivePlayer,
    TaskBarrier barrier
  );
  [Signal]
  public delegate void CardsDrawnEventHandler(
    int playerId,
    Godot.Collections.Array<string> cardInstanceIds,
    TaskBarrier barrier
  );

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
            DispatchSignal(@event, groupBarrier);
          }
          await groupBarrier.WaitAsync();
        }
      }

      _processingMatchLogEntries = false;
    }
  }

  /// <summary>
  /// Groups events to synchronize animations.
  /// </summary>
  private List<List<IEvent>> GroupEvents(IEnumerable<IEvent> events) {
    List<List<IEvent>> groups = [];

    var remainingEvents = new Queue<IEvent>(events);
    while (remainingEvents.Count > 0) {
      var @event = remainingEvents.Dequeue();
      List<IEvent> group = [@event];

      switch (@event) {
        // group consecutive like events of certain types
        case CardsDrawnEvent:
          while (remainingEvents.Count > 0) {
            var nextEvent = remainingEvents.Peek();
            if (nextEvent.GetType() != @event.GetType()) {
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

  private void DispatchSignal(IEvent @event, TaskBarrier barrier) {
    switch (@event) {
      case TurnStartedEvent e:
        var player = MatchEngine.Match.Players[e.PlayerId];
        EmitSignal(SignalName.TurnStarted, player.Id.Value, player.Name, player.Id == PerspectivePlayerId, barrier);
        break;
      case CardsDrawnEvent e:
        EmitSignal(
          SignalName.CardsDrawn,
          e.PlayerId.Value,
          new Godot.Collections.Array<string>(e.CardInstanceIds.Select(x => x.ToString())),
          barrier
        );
        break;
    }
  }
}
