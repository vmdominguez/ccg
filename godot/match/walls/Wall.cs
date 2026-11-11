using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core;

namespace vmd.ccg.Godot.Match.Walls;

[GlobalClass]
[Tool]
public partial class Wall : Node2D {
  public record SectionState(WallVector Size, IEnumerable<WallSection.Placement> Placements);

  [Signal] public delegate void WorkFocusedEventHandler(int sectionIndex, Vector2I wallPosition, Rect2 placementRect);
  [Signal] public delegate void WorkUnfocusedEventHandler(int sectionIndex);
  [Signal] public delegate void WorkPlacementCompletedEventHandler(int sectionIndex);

  [Export] public NodePath[]? SectionAnchors { get; set; }

  private void ClearSections() {
    foreach (var anchor in SectionAnchors ?? []) {
      var anchorNode = GetNode(anchor);
      foreach (var child in anchorNode.GetChildren()) {
        if (child is WallSection wallSection) {
          wallSection.WorkFocused -= OnWallSectionWorkFocused;
          wallSection.WorkUnfocused -= OnWallSectionWorkUnfocused;
          wallSection.WorkPlacementCompleted -= OnWallSectionWorkPlacementCompleted;
        }

        child.Free();
      }
    }
  }

  public void SetSections(IEnumerable<SectionState> sections) {
    ClearSections();

    if (SectionAnchors is null) {
      GD.PushWarning("No section anchors to set wall sections");
      return;
    }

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
        WallSectionSize = section.Size.ToGodotI(),
        EnableMouseInput = true,
      };
      wallSection.WorkFocused += OnWallSectionWorkFocused;
      wallSection.WorkUnfocused += OnWallSectionWorkUnfocused;
      wallSection.WorkPlacementCompleted += OnWallSectionWorkPlacementCompleted;
      wallSection.SetPlacements(section.Placements);
      parent.AddChild(wallSection);

      i++;
    }
  }

  public WallSection this[int i] => GetNode(SectionAnchors![i]).GetChild<WallSection>(0);
  public IEnumerable<WallSection> Sections => SectionAnchors!.Select(a => GetNode(a).GetChild<WallSection>(0));

  public void ShowFocusedWorkValues() {
    foreach (var wallSection in Sections) {
      wallSection.ShowFocusedWorkValues();
    }
  }


  public void HideFocusedWorkValues() {
    foreach (var wallSection in Sections) {
      wallSection.HideFocusedWorkValues();
    }
  }

  private void OnWallSectionWorkFocused(int sectionIndex, Vector2I wallPosition, Rect2 placementRect)
    => EmitSignal(SignalName.WorkFocused, sectionIndex, wallPosition, placementRect);
  private void OnWallSectionWorkUnfocused(int sectionIndex)
    => EmitSignal(SignalName.WorkUnfocused, sectionIndex);
  private void OnWallSectionWorkPlacementCompleted(int sectionIndex) {
    EmitSignal(SignalName.WorkPlacementCompleted, sectionIndex);
  }
}
