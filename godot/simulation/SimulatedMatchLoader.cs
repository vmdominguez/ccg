using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Simulation;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Simulation;

public record LoadableSimulatedMatch : SimulatedMatch {
  public PackedScene WallScene { get; }
  public LoadableSimulatedMatch(SimulatedMatch sim, PackedScene wallScene) : base(sim) {
    WallScene = wallScene;
  }
}

[Tool]
public partial class SimulatedMatchLoader : Control {
  public const int PerspectivePlayerId = 0;
  public const int OtherPlayerId = 1;
  public static readonly WallVector WallSize = (6, 2);
  public static readonly IReadOnlyList<(string Name, Func<LoadableSimulatedMatch> Create)> Sims = [
    ("Augment Work", AugmentWork)
  ];
  private VBoxContainer VBoxContainer => GetNode<VBoxContainer>("VBoxContainer");
  private ItemList SimsItemList => VBoxContainer.GetNode<ItemList>("SimsItemList");
  private Button LoadButton => VBoxContainer.GetNode<Button>("LoadButton");

  public override void _Ready() {
    foreach (var sim in Sims) {
      SimsItemList.AddItem(sim.Name);
    }
  }

  private void ItemSelected(int _) => LoadButton.Disabled = false;

  private void Load() {
    var sim = Sims[SimsItemList.GetSelectedItems().First()];
    var simulatedMatch = sim.Create();
    var matchScene = GD.Load<PackedScene>("res://match/match.tscn");
    var match = matchScene.Instantiate<Match.Match>();
    match.Context = simulatedMatch.AsMatchContext(simulatedMatch.WallScene);
    match.SetMatchState(simulatedMatch.MatchEngine);
    simulatedMatch.MatchEngine.CommandExecuted += match.OnCommandExecuted;
    match.CommandSubmitted += (sender, submission) => {
      try {
        simulatedMatch.MatchEngine.ExecuteCommand(submission.Command);
      }
      catch (Exception e) {
        sender.OnCommandResponse(new CommandSubmissionResponse(submission.Id, CommandResult.Rejected, e.Message));
        return;
      }
      sender.OnCommandResponse(new CommandSubmissionResponse(submission.Id, CommandResult.Accepted));
    };

    GetTree().ChangeSceneToNode(match);
  }

  private static LoadableSimulatedMatch AugmentWork() => new(
    new SimulatedMatchBuilder()
      .Started()
      .WithWallSizes(WallSize)
      .WithPlacements(new SimulatedWorkPlacement(PerspectivePlayerId, (2, 2), (0, 0)), new SimulatedWorkPlacement(OtherPlayerId, (1, 2), (1, 0)))
      .WithPlayer(p => p
        .WithHand(new AugmentWorkCardDefinition(2, 0, (1, 1)), new AugmentWorkCardDefinition(3, 0, (2, 1)))
      )
      .Build(),
    GD.Load<PackedScene>("res://match/walls/braga/braga.tscn")
  );
}
