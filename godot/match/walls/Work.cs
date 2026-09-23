using System;
using Godot;
using vmd.ccg.Core.Cards;

namespace vmd.ccg.Godot.Match.Walls;

[Tool]
[GlobalClass]
public partial class Work : TextureRect {
  private static readonly Texture2D workTexture = GD.Load<Texture2D>("res://art/img/card_art/samurai-no-bushi-work.png");

  public WorkCardDefinition Definition { get; private set; }

  public Work() : base() { }

  public Work(WorkCardDefinition definition) : this() {
    Definition = definition;
  }

  private float _progress = 0;
  [ExportCategory("Placement")]
  [Export(PropertyHint.Range, "0,1,0.01")]
  public float Progress {
    get => _progress;
    set {
      var prevProgress = _progress;
      _progress = value;
      if (Material is ShaderMaterial shaderMaterial) {
        shaderMaterial.SetShaderParameter("progress", value);
      }
      // remove the material when full progress is reached
      if (value >= 1 && value > prevProgress && !Engine.IsEditorHint()) {
        Material = null;
      }
    }
  }

  public override void _Ready() {
    Texture = workTexture;
    StretchMode = StretchModeEnum.KeepAspectCentered;
    var textureSize = Texture.GetSize();
    ExpandMode = textureSize.X > textureSize.Y ? ExpandModeEnum.FitWidthProportional : ExpandModeEnum.FitHeightProportional;

    var shader = GD.Load<Shader>("res://match/walls/work_placement_paint_mask.gdshader");
    var material = new ShaderMaterial() {
      Shader = shader,
    };
    var sprayTexture = GD.Load<Texture2D>("res://art/img/badge-bg.png");
    material.SetShaderParameter("brush_texture", sprayTexture);
    material.SetShaderParameter("progress", Math.Min(Progress, 1f));
    Material = material;
  }
}
