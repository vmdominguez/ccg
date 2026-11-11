using Godot;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Godot.Match.Tooltip;

[Tool]
public partial class WorkValuesTooltipContent : HBoxContainer {
  public const int ValueCellMargin = 10;
  public const float ImpactIconMarginRatio = 1 / 3f;

  private WorkCardDefinition? Work {
    get;
    set {
      field = value;
      if (IsNodeReady() && value is not null) {
        Grid.GridSize = value.Size.ToGodotI();
      }
    }
  }

  public static WorkValuesTooltipContent From(WorkCardDefinition work) {
    var scene = GD.Load<PackedScene>("res://match/tooltip/work_values_tooltip_content.tscn");
    var workValuesTooltipContent = scene.Instantiate<WorkValuesTooltipContent>();
    workValuesTooltipContent.Work = work;
    return workValuesTooltipContent;
  }

  public TextureRect Icon => GetNode<TextureRect>("Icon");
  public Grid Grid => GetNode<Grid>("Grid");

  public override void _Ready() {
    if (Work is null && !Engine.IsEditorHint()) {
      GD.PushWarning($"null ${nameof(Work)}");
      return;
    }

    var workSize = Work?.Size ?? new Core.WallVector(2, 2);
    Grid.GridSize = workSize.ToGodotI();

    for (int y = 0; y < workSize.Y; y++) {
      for (int x = 0; x < workSize.X; x++) {
        var marginContainer = new MarginContainer() { Owner = null };
        foreach (var dir in new string[] { "top", "bottom", "left", "right" }) {
          var margin = dir == "left" || dir == "right" ? ValueCellMargin * 2 : ValueCellMargin;
          marginContainer.AddThemeConstantOverride($"margin_{dir}", margin);
        }
        var @value = Work is null ? ((y * workSize.X) + x + 1) : Work[new Core.WallVector(x, y)];
        var valueLabel = new Label() {
          Owner = null,
          Text = @value.ToString(),
          HorizontalAlignment = HorizontalAlignment.Center,
          VerticalAlignment = VerticalAlignment.Center,
        };

        marginContainer.AddChild(valueLabel);
        Grid.AddChild(marginContainer);
      }
    }
  }
}
