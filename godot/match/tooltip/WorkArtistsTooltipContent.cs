using System.Linq;
using Godot;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match.Tooltip;

[Tool]
public partial class WorkArtistsTooltipContent(WorkData work) : VBoxContainer {
  private readonly WorkData _work = work;

  public override void _Ready() {
    if (_work.Artists is not null && _work.Artists.Length != 0) {
      var nameLabel = new Label() { Text = string.Join(" | ", _work.Artists.Select(a => a.Name)) };
      nameLabel.AddThemeFontSizeOverride("font_size", 64);
      AddChild(nameLabel);
    }
    if (_work.Year != default || _work.Location != "") {
      var txt = "";
      if (_work.Year != default) {
        txt += _work.Year.ToString();
      }
      if (_work.Location != "") {
        if (_work.Year != default) txt += " ";
        txt += $"({_work.Location})";
      }
      AddChild(new Label() { Text = txt });
    }

    var artistHandles = _work.Artists is null ? [] : _work.Artists.Where(a => a.Handles is not null).SelectMany(a => a.Handles);
    foreach (var artistHandle in artistHandles) {
      var handleContainer = new HBoxContainer();
      handleContainer.AddThemeConstantOverride("separation", 10);

      string handleKindTextureFile = artistHandle.Kind switch {
        ArtistHandle.ArtistHandleKind.Instagram => "instagram.png",
        _ => throw new System.NotImplementedException(),
      };
      var textureRect = new TextureRect() {
        Size = new Vector2(48, 48),
        Texture = GD.Load<Texture2D>($"res://art/img/{handleKindTextureFile}"),
      };
      handleContainer.AddChild(textureRect);

      var handleLabel = new Label() { Text = $"@{artistHandle.Handle}" };
      handleLabel.AddThemeFontOverride("font", new SystemFont() { FontNames = ["sans-serif"] });
      handleContainer.AddChild(handleLabel);

      AddChild(handleContainer);
    }
  }
}
