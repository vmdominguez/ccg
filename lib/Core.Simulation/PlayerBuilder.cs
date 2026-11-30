using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Core.Simulation;

public class PlayerBuilder {
  private int _id = 0;
  private int _baseAP = 1;
  private List<CardDefinition> _hand = [];
  private List<CardDefinition> _deck = [];

  public PlayerBuilder WithId(int id) {
    _id = id;
    return this;
  }

  public PlayerBuilder WithBaseAP(int baseAP) {
    _baseAP = baseAP;
    return this;
  }

  public PlayerBuilder WithHand(params CardDefinition[] cards) {
    _hand = [.. cards];
    return this;
  }

  public PlayerBuilder WithDeck(params CardDefinition[] cards) {
    _deck = [.. cards];
    _deck.Reverse();
    return this;
  }

  public Player Build() {
    List<CardDefinition> handDeckOrder = [.. _hand];
    handDeckOrder.Reverse();
    var player = new Player(_id, [.. _deck, .. handDeckOrder], _baseAP);
    for (var i = 0; i < handDeckOrder.Count; i++) {
      player.Draw();
    }
    return player;
  }
}
