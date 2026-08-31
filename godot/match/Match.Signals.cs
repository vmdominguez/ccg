using System.Linq;
using Godot;
using vmd.ccg.Core.Match;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Match;

public partial class Match {
  [Signal]
  public delegate void TurnStartedEventHandler(int playerId, string playerName, bool isPerspectivePlayer);
  [Signal]
  public delegate void CardsDrawnEventHandler(int playerId, Godot.Collections.Array<string> cardInstanceIds);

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
        case CardsDrawnEvent e:
          EmitSignal(
            SignalName.CardsDrawn,
            e.PlayerId.Value,
            new Godot.Collections.Array<string>(e.CardInstanceIds.Select(x => x.ToString()))
          );
          break;
      }
    }
  }
}
