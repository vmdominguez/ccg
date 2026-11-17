using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core;

namespace vmd.ccg.Godot.Match.Walls;

[Tool]
[GlobalClass]
public partial class WorkTextureRect : TextureRect {
  public const float RedeemedValueBadgeOffsetYRatio = .2f;

  [Signal] public delegate void ValuesVisibilityChangedEventHandler(bool visible);
  [Signal] public delegate void ValueBadgeAnimationCompletedEventHandler(Vector2I position, int value);

  public WorkTextureRect() : base() {
    MouseFilter = MouseFilterEnum.Ignore;
    ExpandMode = ExpandModeEnum.IgnoreSize;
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
        foreach (var (_, _, badge) in ValuesBadges) {
          badge.Set("background_spray_color", TeamColor);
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

  public const float ValueBadgeAspectRatio = 37f / 40f;
  public const float ValueBadgeHeightRatio = 3f / 5f;

  public override void _Ready() {
    StretchMode = StretchModeEnum.KeepAspectCovered;

    UpdateProgress();
    UpdateValues();

    ValuesContainer.VisibilityChanged += OnValuesContainerVisibilityChanged;
  }

  public override void _Notification(int what) {
    switch ((long)what) {
      case NotificationResized:
        ResizeValues();
        break;
    }
  }

  #region values
  public IWorkValues? Values {
    get;
    set {
      field = value;
      if (IsNodeReady()) {
        UpdateValues();
      }
    }
  }

  private GridContainer ValuesContainer => this.EnsureControlNode<GridContainer>("Values", n => n.Visible = false);
  private IEnumerable<(CenterContainer Cell, Control Wrapper, Control Badge)> ValuesBadges
    => ValuesContainer.GetChildren().OfType<CenterContainer>().Select(cell => (cell, cell.GetNode<Control>("BadgeWrapper"), cell.GetNode<Control>("BadgeWrapper/ValueBadge")));
  public bool ValuesVisible => ValuesContainer.Visible;
  public bool? _pendingValuesVisibility;
  private void ToggleValuesVisibility(bool visible) {
    if (_valuesAnimating) {
      _pendingValuesVisibility = visible;
    }
    else {
      ValuesContainer.Visible = visible;
    }
  }
  public void ShowValues() => ToggleValuesVisibility(true);
  public void HideValues() => ToggleValuesVisibility(false);
  private void OnValuesContainerVisibilityChanged() => EmitSignal(SignalName.ValuesVisibilityChanged, ValuesContainer.Visible);

  private bool _valuesAnimating = false;
  public void PlayValuesRedeemedAnimation(IEnumerable<WallVector> positions) {
    if (_valuesAnimating) {
      return;
    }

    if (Values is null) {
      GD.PushWarning($"{nameof(PlayValuesRedeemedAnimation)} called but {nameof(Values)} is null");
      return;
    }

    _valuesAnimating = true;
    var tween = CreateTween();
    var (cellSize, _) = ValuesSizes();
    var badgeNodes = ValuesBadges.ToList();
    foreach (var position in positions) {
      var index = position.X + (position.Y * Values.Size.X);
      if (index >= badgeNodes.Count) {
        GD.PushWarning($"Could not find values badge at index {index} (corresponding to position {position})");
        continue;
      }

      var badge = badgeNodes[index].Badge;
      badge.ZIndex = 1;
      var newBadgePositon = new Vector2(0, -cellSize.Y * RedeemedValueBadgeOffsetYRatio);
      tween.Parallel().TweenProperty(badge, "position", newBadgePositon, 1)
        .SetEase(Tween.EaseType.Out);
      tween.Connect(
        Tween.SignalName.Finished,
        Callable.From(() => {
          badge.ZIndex = 0;
          badge.Position = Vector2.Zero;
          EmitSignal(SignalName.ValueBadgeAnimationCompleted, position.ToGodotI(), Values[position]);
        }),
        (uint)ConnectFlags.OneShot
      );
    }

    // if not already visible, values should be hidden after the animation
    if (!ValuesVisible) {
      ValuesContainer.Visible = true;
      _pendingValuesVisibility = false;
    }

    tween.Connect(
      Tween.SignalName.Finished,
      Callable.From(() => {
        _valuesAnimating = false;
        if (_pendingValuesVisibility.HasValue) {
          ToggleValuesVisibility(_pendingValuesVisibility.Value);
        }
        _pendingValuesVisibility = null;
      }),
      (uint)ConnectFlags.OneShot
    );
  }

  private void UpdateValues() {
    /* (re)create badges representing the work's values */

    foreach (var child in ValuesContainer.GetChildren()) {
      child.Free();
    }

    if (Values is null) {
      return;
    }

    ValuesContainer.Columns = Values.Size.X;

    var (cellSize, badgeSize) = ValuesSizes();

    for (int row = 0; row < Values.Size.Y; row++) {
      for (int col = 0; col < Values.Size.X; col++) {
        var cell = new CenterContainer() {
          Owner = null,
          CustomMinimumSize = cellSize,
          MouseFilter = MouseFilterEnum.Ignore,
        };

        var @value = Values[col, row];
        var badgeScene = GD.Load<PackedScene>("res://match/walls/work_value_badge.tscn");
        var badge = badgeScene.Instantiate<Control>();
        badge.Name = "ValueBadge";
        badge.Set("value", @value);
        badge.Set("background_spray_color", TeamColor);
        badge.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        Control wrapper = new() {
          Name = "BadgeWrapper",
          CustomMinimumSize = badgeSize,
          MouseFilter = MouseFilterEnum.Ignore
        };

        wrapper.AddChild(badge);
        cell.AddChild(wrapper);
        ValuesContainer.AddChild(cell);
      }
    }

  }

  private (Vector2, Vector2) ValuesSizes() {
    var cellSize = Size / Values!.Size.ToGodotI();
    var badgeHeight = cellSize.Y * ValueBadgeHeightRatio;
    var badgeWidth = badgeHeight * ValueBadgeAspectRatio;
    var badgeSize = new Vector2(badgeWidth, badgeHeight);

    return (cellSize, badgeSize);
  }

  private void ResizeValues() {
    if (Values is null) {
      return;
    }

    var (cellSize, badgeSize) = ValuesSizes();
    foreach (var (cell, wrapper, _) in ValuesBadges) {
      cell.CustomMinimumSize = cellSize;
      wrapper.CustomMinimumSize = badgeSize;
    }
  }
  #endregion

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
