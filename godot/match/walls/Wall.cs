using System.Collections.Generic;
using Godot;

namespace vmd.ccg.Godot.Match.Walls;

[GlobalClass]
[Tool]
public partial class Wall : Node2D {
  [Signal] public delegate void WorkPlacementCompletedEventHandler(int sectionIndex);

  [Export] public NodePath[] SectionAnchors { get; set; }

  private void ClearSections() {
    foreach (var anchor in SectionAnchors) {
      var anchorNode = GetNode(anchor);
      foreach (var child in anchorNode.GetChildren()) {
        if (child is WallSection wallSection) {
          wallSection.WorkPlacementCompleted -= OnWallSectionWorkPlacementCompleted;
        }

        child.Free();
      }
    }
  }

  public void SetSections(IEnumerable<Core.Match.WallSection> sections) {
    ClearSections();
    var i = 0;
    foreach (var section in sections) {
      if (i >= SectionAnchors.Length) {
        GD.PushWarning($"Not enough section anchors for section index {i}");
        break;
      }

      var anchor = SectionAnchors[i];
      var parent = GetNode(anchor);
      var wallSection = new WallSection() {
        Owner = null,
        WallSectionIndex = i,
        WallSectionSize = section.Size.ToGodot(),
      };
      wallSection.WorkPlacementCompleted += OnWallSectionWorkPlacementCompleted;
      wallSection.SetPlacements(section.Works);
      parent.AddChild(wallSection);

      i++;
    }
  }

  public WallSection this[int i] => GetNode(SectionAnchors[i]).GetChild<WallSection>(0);

  private void OnWallSectionWorkPlacementCompleted(int sectionIndex) {
    EmitSignal(SignalName.WorkPlacementCompleted, sectionIndex);
  }
}
