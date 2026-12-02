using System.Collections.Generic;
using System.Threading.Tasks;
using GdUnit4;
using GdUnit4.Asserts;
using Godot;
using vmd.ccg.Core.Match.Commands;
using vmd.ccg.Core.Match.Events;
using vmd.ccg.Core.Simulation;
using vmd.ccg.Godot.Simulation;

namespace vmd.ccg.Godot.Test.Match;

[TestSuite]
[RequireGodotRuntime]
public class TestMatchEvents {
  [TestCase]
  public static async Task HandlesCardInstancesChanged() {
    var sim = new SimulatedMatchBuilder()
      .Started()
      .WithPlayer(p => p.WithHand(new NoopCardDefinition(0, 1), new NoopCardDefinition(1, 2)))
      .Build();

    var scene = GD.Load<PackedScene>("res://match/match.tscn");
    var match = scene.Instantiate<Godot.Match.Match>();
    match.Context = sim.AsMatchContext(GD.Load<PackedScene>("res://test/match/test_match_wall.tscn"));
    match.SetMatchState(sim.MatchEngine);

    var runner = ISceneRunner.Load(match);

    var signalMonitor = Assertions.AssertSignal(match).StartMonitoring();
    match.OnCommandExecuted(
      sim.MatchEngine,
      new Core.Match.MatchLogEntry(
        new PlayCardCommand(0, 0),
        [new CardInstancesChangedEvent(sim.MatchEngine.Players[0], new Dictionary<int, CardInstanceChanges>() {
          [0] = new(new(0, -1)),
          [1] = new(new(10, 8)),
        })]
      )
    );

    await signalMonitor.IsEmitted(Godot.Match.Match.SignalName.MatchLogEntryProcessed, -1).WithTimeout(500);

    Assertions.AssertInt(match.Hand.GetCard(0).CurrentCost).IsEqual(0);
    Assertions.AssertInt(match.Hand.GetCard(1).CurrentCost).IsEqual(10);
  }
}
