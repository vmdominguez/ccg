using System.Collections.Generic;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Godot.Match.Walls;

[GlobalClass]
[Tool]
public partial class WallSection : Control {

  private Vector2 _wallSectionSize = Vector2.One;
  [Export]
  public Vector2 WallSectionSize {
    get => _wallSectionSize;
    set {
      _wallSectionSize = value;
      if (IsNodeReady()) {
        LayoutWorks();
      }
    }
  }

  public Vector2 CellSize => Size / WallSectionSize;

  private readonly Dictionary<WallVector, Work> _placements = [];

  public void AddPlacement(WallVector position, WorkCardDefinition workDefinition) {
    var work = new Work(workDefinition) {
      Owner = null,
      Position = CellSize * position.ToGodot(),
      Size = CellSize * workDefinition.Size.ToGodot(),
    };
    AddChild(work);
    _placements.Add(position, work);
  }

  public override void _Ready() {
    SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

    LayoutWorks();
  }

  private void LayoutWorks() {
    foreach (var (placementPosition, work) in _placements) {
      work.Position = CellSize * placementPosition.ToGodot();
      work.Size = CellSize * work.Definition.Size.ToGodot();
    }
  }
}
