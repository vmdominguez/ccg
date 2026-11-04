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
  [Export]
  public Color TeamColor {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        foreach (var cell in Values.GetChildren().OfType<Control>()) {
          foreach (var badge in cell.GetChildren().OfType<Control>()) {
            badge.Set("background_spray_color", TeamColor);
          }
        }
      }
    }
  } = Colors.Black;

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

  private GridContainer Values => this.EnsureControlNode<GridContainer>("Values", n => n.Visible = false);
  public void ShowValues() => Values.Visible = true;
  public void HideValues() => Values.Visible = false;

  public const float ValueBadgeAspectRatio = 37f / 40f;
  public const float ValueBadgeHeightRatio = 3f / 5f;

  public override void _Ready() {
    StretchMode = StretchModeEnum.KeepAspectCovered;

    UpdateWorkVisuals();
    UpdateProgress();
  }

  public override void _Notification(int what) {
    switch ((long)what) {
      case NotificationResized:
        ResizeValues();
        break;
    }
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
    ExpandMode = ExpandModeEnum.IgnoreSize;


    /* (re)create badges representing the work's values */

    foreach (var child in Values.GetChildren()) {
      child.Free();
    }
    Values.Columns = Definition.Size.X;

    var (cellSize, badgeSize) = ValuesSizes();
    var matchContext = this.GetContext<MatchContext>();

    for (int y = 0; y < Definition.Size.Y; y++) {
      for (int x = 0; x < Definition.Size.X; x++) {
        var cell = new CenterContainer() {
          Owner = null,
          CustomMinimumSize = cellSize,
          MouseFilter = MouseFilterEnum.Ignore,
        };

        var @value = Definition[new Core.WallVector(x, y)];
        var badgeScene = GD.Load<PackedScene>("res://match/walls/work_value_badge.tscn");
        var badge = badgeScene.Instantiate<Control>();
        badge.Set("value", @value);
        badge.Set("background_spray_color", TeamColor);
        badge.CustomMinimumSize = badgeSize;

        cell.AddChild(badge);
        Values.AddChild(cell);
      }
    }
  }

  private (Vector2, Vector2) ValuesSizes() {
    var cellSize = Size / Definition.Size.ToGodot();
    var badgeHeight = cellSize.Y * ValueBadgeHeightRatio;
    var badgeWidth = badgeHeight * ValueBadgeAspectRatio;
    var badgeSize = new Vector2(badgeWidth, badgeHeight);

    return (cellSize, badgeSize);
  }

  private void ResizeValues() {
    if (Definition is null) {
      return;
    }

    var (cellSize, badgeSize) = ValuesSizes();
    foreach (var cell in Values.GetChildren().OfType<Control>()) {
      cell.CustomMinimumSize = cellSize;
      foreach (var badge in cell.GetChildren().OfType<Control>()) {
        badge.CustomMinimumSize = badgeSize;
      }
    }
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
