using System.Linq;
using Godot;
using vmd.ccg.Godot.Test;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match.Tooltip;

[Tool]
public partial class Tooltip : PanelContainer {
  private VBoxContainer ContentContainer => GetNode<VBoxContainer>("ContentContainer");
  private readonly StyleBoxLine _contentSeparatorStyleBox = new() {
    Color = Colors.White,
  };

  public Control[]? Content {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        UpdateContent();
      }
    }
  }

  public override void _Ready() {
    UpdateContent();
  }

  private void UpdateContent() {
    foreach (var existingChild in ContentContainer.GetChildren()) {
      existingChild.Free();
    }

    var content = Content;
    if (content is null) {
      if (Engine.IsEditorHint()) {
        content = [
          new WorkArtistsTooltipContent(
            TestCardCollection.Shared.First(c => c.Kind == TestCardData.CardDefinitionKind.Work).GetResource<WorkData>("work")!
          ),
          new Label() { Owner = null, Text = "This is preview content in another section." },
        ];
      }
      else {
        return;
      }
    }

    var i = 0;
    foreach (var child in content) {
      if (i > 0) {
        var separator = new HSeparator() { Owner = null };
        separator.AddThemeStyleboxOverride("separator", _contentSeparatorStyleBox);
        ContentContainer.AddChild(separator);
      }
      ContentContainer.AddChild(child);
      i++;
    }
  }
}
