namespace vmd.ccg.Godot.Cards.Data;

using global::Godot;

/// <summary>
/// <see cref="Resource"/> for rendering cards.
/// </summary>
[Tool]
[GlobalClass]
public partial class CardData : Resource {
  [Signal] public delegate void CurrentCostChangedEventHandler();

  [Export] public string Name { get; set; }
  [Export] public Texture2D Art { get; set; }
  [Export]
  public int CurrentCost {
    get;
    set {
      var changed = field != value;
      field = value;
      if (changed) {
        EmitChanged();
        EmitSignal(SignalName.CurrentCostChanged);
      }
    }
  }
  [Export] public int BaseCost { get; set; }
  [Export] public string Description { get; set; }
}
