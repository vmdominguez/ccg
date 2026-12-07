using System.Collections.Generic;
using Godot;

namespace vmd.ccg.Godot.Match.Tooltip;

[Tool]
public partial class CardsKeywordTooltipContent(string keyword) : VBoxContainer {
  // this will probably move elsewhere at some point...
  public static readonly IReadOnlyDictionary<string, string> KeywordDescriptions = new Dictionary<string, string>() {
    ["Added Art"] = "This card can only be played over a single work belonging to your team.",
  };

  public override void _Ready() {
    SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

    var keywordLabel = new Label() {
      Owner = null,
      Text = keyword,
      ThemeTypeVariation = "KeywordLabel",
    };
    keywordLabel.AddThemeColorOverride("font_color", Palette.TooltipEmphasis);
    AddChild(keywordLabel);

    if (KeywordDescriptions.TryGetValue(keyword, out var description)) {
      AddChild(new Label() { Owner = null, Text = description, AutowrapMode = TextServer.AutowrapMode.Word });
    }
  }
}
