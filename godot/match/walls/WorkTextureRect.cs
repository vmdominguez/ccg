using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match.Walls;

[Tool]
[GlobalClass]
public partial class WorkTextureRect : TextureRect {
  public WorkTextureRect() : base() {
    MouseFilter = MouseFilterEnum.Ignore;
  }

  public WorkTextureRect(WorkCardDefinition definition) : this() {
    Definition = definition;
  }

  private const int NumRows = 5;
  private static readonly List<Texture2D> CanTextures = [..
    Enumerable.Range(1, 4)
      .Select(i => GD.Load<Texture2D>($"res://art/img/spray-can-{i}.png"))
  ];
  // two states for each texture minus the center texture
  private static int NumCanTextureStates => Mathf.FloorToInt(CanTextures.Count * 2 - 1);
  private Sprite2D PaintCan => this.EnsureNode("PaintCan", () => new Sprite2D() {
    Texture = CanTextures[0],
  });

  [ExportCategory("Placement")]
  [Export(PropertyHint.Range, "0,1,0.01")]
  public float Progress {
    get;
    set {
      var prevProgress = field;
      field = value;

      UpdateProgress(prevProgress);
    }
  }

  public Work Work { get; private set; }

  public WorkCardDefinition Definition {
    get;
    private set {
      field = value;
      if (IsNodeReady()) {
        UpdateWorkVisuals();
      }
    }
  }

  public override void _Ready() {
    StretchMode = StretchModeEnum.KeepAspectCentered;

    UpdateWorkVisuals();
    UpdateProgress();
  }

  private void UpdateWorkVisuals() {
    if (Definition is null) {
      return;
    }

    var repo = this.GetContext<IWorkDataRepository>();
    if (repo is null) {
      GD.PushWarning($"{nameof(IWorkDataRepository)} not found");
      return;
    }

    var workData = repo.Get(Definition.Id);
    Work = workData.Work;
    Texture = workData.Art;
    var textureSize = Texture.GetSize();
    ExpandMode = textureSize.X > textureSize.Y ? ExpandModeEnum.FitWidthProportional : ExpandModeEnum.FitHeightProportional;
  }

  private void UpdateProgress(float? prevProgress = null) {
    // add the material if necessary
    if (Progress < 1 && Material is null) {
      var shader = GD.Load<Shader>("res://match/walls/work_placement_paint_mask.gdshader");
      var material = new ShaderMaterial() {
        Shader = shader,
      };
      var sprayTexture = GD.Load<Texture2D>("res://art/img/badge-bg.png");
      material.SetShaderParameter("brush_texture", sprayTexture);
      material.SetShaderParameter("num_rows", NumRows);
      Material = material;
    }
    // remove the material when full progress is reached
    if (Progress >= 1 && prevProgress.HasValue && Progress > prevProgress) {
      Material = null;
    }
    // ensure the paint can is removed when progress is 0 or 1
    if (Progress <= 0 || Progress >= 1) {
      var paintCan = GetNodeOrNull("PaintCan");
      paintCan?.QueueFree();
      return;
    }

    if (Material is not ShaderMaterial shaderMaterial) {
      return;
    }

    shaderMaterial.SetShaderParameter("progress", Math.Min(Progress, 1f));


    /* Move the paint can */

    var rowf = NumRows * Progress;
    var row = Math.Min(Mathf.FloorToInt(rowf), NumRows - 1);
    var rowProgress = Mathf.Clamp(rowf - row, 0f, 1f);
    var isEvenRow = row % 2 == 0;
    var tx = isEvenRow ? rowProgress : 1 - rowProgress;
    var ty = (row + 0.5f) / NumRows;

    // update the can texture based on tx
    var canTextureState = Mathf.FloorToInt(tx * (NumCanTextureStates - 1));
    PaintCan.Texture = CanTextures[canTextureState % CanTextures.Count];
    PaintCan.FlipH = canTextureState >= CanTextures.Count;

    PaintCan.Position = Size * new Vector2(tx, ty);
  }
}
