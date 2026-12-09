using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Match.Actions;

internal sealed record SetPlayerAPAction(Player Player, int AP, int? StartAP = null) : IAction {
  public void Resolve(IResolutionContext context) {
    if (Player.AP != AP || (StartAP is not null && Player.StartAP != StartAP)) {
      var prevAp = Player.AP;
      Player.AP = AP;

      ValueChange? startAPChange = null;
      if (StartAP is { } startAP) {
        var prevStartAp = Player.StartAP;
        Player.StartAP = startAP;
        startAPChange = (startAP, startAP - prevStartAp);
      }

      context.PublishEvent(new PlayerAPChangedEvent(Player, (AP, AP - prevAp), startAPChange));
    }
  }
}
