using Godot;

namespace vmd.ccg.Godot;

public static class Palette {
  public static Color Positive => GetColor("positive");
  public static Color Negative => GetColor("negative");
  public static Color TooltipEmphasis => GetColor("tooltip_emphasis");

  private static Color GetColor(string name) {
    var theme = GD.Load<Theme>("res://theme.tres");
    return theme.GetColor(name, "game");
  }
}
