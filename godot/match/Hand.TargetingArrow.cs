using System.Linq;
using Godot;
using vmd.ccg.Godot.Cards;

namespace vmd.ccg.Godot.Match;

public partial class Hand {

  public TargetingArrow Arrow => this.EnsureControlNode<TargetingArrow>("TargetingArrow", node => node.ZIndex = 1);
  public bool IsTargeting => Arrow.IsTargeting;

  [ExportCategory("Preview")]
  [ExportGroup("Targeting Arrow")]
  private bool _enableTargetingArrowPreview = false;
  [Export]
  public bool EnableTargetingArrowPreview {
    get => _enableTargetingArrowPreview;
    set {
      _enableTargetingArrowPreview = value;
      UpdateTargetingArrowPreview();
    }
  }

  private Control _targetingArrowPreviewEndpoint;
  [Export]
  public Control TargetingArrowPreviewEndpoint {
    get => _targetingArrowPreviewEndpoint;
    set {
      _targetingArrowPreviewEndpoint = value;
      UpdateTargetingArrowPreview();
    }
  }

  private bool _targetingArrowPreviewEndpointIsValid = false;
  [Export]
  public bool TargetingArrowPreviewEndpointIsValid {
    get => _targetingArrowPreviewEndpointIsValid;
    set {
      _targetingArrowPreviewEndpointIsValid = value;
      UpdateTargetingArrowPreview();
    }
  }

  private void UpdateTargetingArrowPreview() {
    if (!Engine.IsEditorHint()) {
      return;
    }

    if (EnableTargetingArrowPreview) {
      if (TargetingArrowPreviewEndpoint is null) {
        GD.PushWarning("Targeting arrow preview enabled but no endpoint set");
        return;
      }
      var card = GetCards().FirstOrDefault();
      if (card is null) {
        GD.PushWarning("Targeting arrow preview enabled but no cards available");
      }

      Arrow.StartTargeting(card);
      Arrow.UpdateTarget(TargetingArrowPreviewEndpointIsValid, TargetingArrowPreviewEndpoint.GlobalPosition - Arrow.GlobalPosition);
    }
    else {
      Arrow.StopTargeting();
    }
  }

  [Tool]
  public partial class TargetingArrow : Control {
    // use the palette's first and second colors for valid/invalid
    // TODO: can i do this with a theme?
    private static readonly ColorPalette palette = GD.Load<ColorPalette>("res://palette.tres");
    private static readonly Color ValidColor = palette.Colors.Length >= 1 ? palette.Colors[0] : Colors.Green;
    private static readonly Color InvalidColor = palette.Colors.Length >= 2 ? palette.Colors[1] : Colors.Red;
    private const float StrokeWidth = 12.0f;
    private const float SourceYOffset = 0.2f;
    private static readonly Texture2D ArrowHeadTexture = GD.Load<Texture2D>("res://art/img/arrow-head.svg");
    private static readonly Vector2 ArrowHeadSize = new(128f, 128f);
    private const float ArrowHeadRotationOffset = Mathf.Pi / 2;
    private static readonly Vector2 ArrowHeadPositionOffset = new(0.5f, 0.2f);
    private static readonly Vector2 StartControlScale = new(-0.5f, 0.2f);
    private static readonly Vector2 EndControlScale = new(-0.5f, -0.2f);

    private Card _source;
    private Vector2 _endPoint;
    public bool IsTargeting { get; private set; } = false;
    public bool IsValidTarget { get; private set; } = false;

    public void StartTargeting(Card source) {
      _source = source;
      IsTargeting = true;
      Visible = true;

      var callable = Callable.From(QueueRedraw);
      if (IsInstanceValid(source) && !source.IsConnected(CanvasItem.SignalName.ItemRectChanged, callable)) {
        source.Connect(CanvasItem.SignalName.ItemRectChanged, callable);
      }
    }

    public void UpdateTarget(bool isValid, Vector2? atPosition = null) {
      if (atPosition.HasValue) {
        _endPoint = atPosition.Value;
      }
      IsValidTarget = isValid;
      QueueRedraw();
    }
    public void UpdateTarget(Vector2 atPosition) => UpdateTarget(IsValidTarget, atPosition);
    public Vector2 TargetGlobalPosition => GlobalPosition + _endPoint;

    public void StopTargeting() {
      var callable = Callable.From(QueueRedraw);
      if (IsInstanceValid(_source) && _source.IsConnected(CanvasItem.SignalName.ItemRectChanged, callable)) {
        _source.Disconnect(CanvasItem.SignalName.ItemRectChanged, callable);
      }

      IsTargeting = false;
      Visible = false;
    }

    public override void _Draw() {
      if (!IsTargeting || _source is null) return;

      Color currentColor = IsValidTarget ? ValidColor : InvalidColor;

      var sourceLocalPos = _source.GlobalPosition - GlobalPosition;
      var startPos = sourceLocalPos + new Vector2(_source.Size.X / 2, _source.Size.Y * SourceYOffset);

      // we'll use a Curve2D to get points for a curved line
      var curve = new Curve2D();
      // our control points will be based on the direct line between the start and end points
      var direction = _endPoint - startPos;
      if (direction.LengthSquared() < 1.0f) {
        return;
      }

      Vector2[] points;
      // if the line would curve back on itself, just draw a straight line
      if (Mathf.Abs(direction.Y) <= 1.0f) {
        points = [startPos, _endPoint];
      }
      else {
        curve.AddPoint(startPos, @out: direction * StartControlScale);
        curve.AddPoint(_endPoint, @in: direction * EndControlScale);
        points = curve.Tessellate();
      }
      if (points.Length < 2) {
        return;
      }

      DrawArrowLine(points, currentColor);
      DrawArrowHead(points[^2], points[^1], currentColor);
    }

    private void DrawArrowLine(Vector2[] points, Color color) {
      // we'll draw segments of the line by linearly interpolating the width
      for (var i = 0; i < points.Length - 1; i++) {
        if (points[i].DistanceSquaredTo(points[i + 1]) < 1.0f) {
          continue;
        }

        var t = (float)(i + 0.5f) / (points.Length - 1);
        var width = Mathf.Lerp(0f, StrokeWidth, t);
        DrawLine(points[i], points[i + 1], color, width, true);
      }
    }

    private void DrawArrowHead(Vector2 start, Vector2 end, Color color) {
      Vector2 direction = end - start;
      if (direction.LengthSquared() < 1.0f) return;
      direction = direction.Normalized();

      float rotationAngle = direction.Angle() + ArrowHeadRotationOffset;

      // Save transform context or draw rotated polygon/texture
      DrawSetTransform(end, rotationAngle, Vector2.One);

      DrawTextureRect(
        ArrowHeadTexture,
        new Rect2(-ArrowHeadSize.X * ArrowHeadPositionOffset.X, -ArrowHeadSize.Y * ArrowHeadPositionOffset.Y / 2f, ArrowHeadSize.X, ArrowHeadSize.Y),
        false,
        color
      );

      // Reset transform so it doesn't mess up subsequent draws
      DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }
  }
}
