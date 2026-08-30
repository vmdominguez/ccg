using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Match;

public partial class Match {
  [Signal]
  public delegate void TurnStartedEventHandler(int playerId, string playerName, bool isPerspectivePlayer);

  private void OnCommandExecuted(object _, MatchLogEntry entry) {
    if (Debug) {
      GD.Print($"{entry.Command.Id}{(!entry.Events.Any() ? "" : ":")}");
    }

    foreach (var evt in entry.Events) {
      if (Debug) {
        GD.Print($"- {evt.Description}");
      }

      switch (evt) {
        case TurnStartedEvent e:
          var player = MatchEngine.Match.Players[e.PlayerId];
          EmitSignal(SignalName.TurnStarted, player.Id.Value, player.Name, player.Id == PerspectivePlayerId);
          break;
      }
    }
  }
}
