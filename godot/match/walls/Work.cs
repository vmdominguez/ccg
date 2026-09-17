using Godot;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Godot.Match.Walls;

[Tool]
public partial class Work : TextureRect {
  private static readonly Texture2D workTexture = GD.Load<Texture2D>("res://art/img/card_art/samurai-no-bushi-work.png");

  public WorkCardDefinition Definition { get; private set; }

  public Work() : base() { }

  public Work(WorkCardDefinition definition) : this() {
    Definition = definition;
    Texture = workTexture;
  }
}
