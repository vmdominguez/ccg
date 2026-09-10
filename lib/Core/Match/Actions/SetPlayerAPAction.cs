using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record SetPlayerAPAction(Player Player, int AP) : IAction {
  public void Resolve(IResolutionContext context) {
    if (Player.AP != AP) {
      var prevAp = Player.AP;
      Player.AP = AP;
      context.PublishEvent(new PlayerAPChangedEvent(Player, AP, AP - prevAp));
    }
  }
}
