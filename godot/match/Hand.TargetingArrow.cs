using System.Linq;
using Godot;
using vmd.ccg.Godot.Cards;

namespace vmd.ccg.Godot.Match;

public partial class Hand {

  public TargetingArrow Arrow => this.EnsureNode<TargetingArrow>("TargetingArrow", node => node.ZIndex = 1);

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
    private Color validColor = Colors.Green;
    private Color invalidColor = Colors.Red;
    private const float StrokeWidth = 8.0f;
    private const float SourceYOffset = 0.2f;
    private Texture2D arrowHeadTexture; // Optional custom head texture


    private Card _source;
    private Vector2 _endPoint;
    private bool _isTargeting = false;
    private bool _isValidTarget = false;

    public void StartTargeting(Card source) {
      _source = source;
      _isTargeting = true;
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
      else {
        _endPoint = GetLocalMousePosition();
      }
      _isValidTarget = isValid;
      QueueRedraw();
    }

    public void StopTargeting() {
      var callable = Callable.From(QueueRedraw);
      if (IsInstanceValid(_source) && _source.IsConnected(CanvasItem.SignalName.ItemRectChanged, callable)) {
        _source.Disconnect(CanvasItem.SignalName.ItemRectChanged, callable);
      }

      _isTargeting = false;
      Visible = false;
    }

    public override void _Draw() {
      if (!_isTargeting) return;

      Color currentColor = _isValidTarget ? validColor : invalidColor;

      var sourceLocalPos = _source.GlobalPosition - GlobalPosition;
      var startPos = sourceLocalPos + new Vector2(_source.Size.X / 2, _source.Size.Y * SourceYOffset);

      // Draw the body stroke (straight or curved via points)
      // For a simple straight line (extendable to quadratic bezier paths):
      DrawLine(startPos, _endPoint, currentColor, StrokeWidth, true);

      // Draw Arrow Head aligned to the end direction
      DrawArrowHead(startPos, _endPoint, currentColor);
    }

    private void DrawArrowHead(Vector2 start, Vector2 end, Color color) {
      Vector2 direction = end - start;
      if (direction.LengthSquared() < 1.0f) return;
      direction = direction.Normalized();

      float rotationAngle = direction.Angle();

      // Save transform context or draw rotated polygon/texture
      DrawSetTransform(end, rotationAngle, Vector2.One);

      if (arrowHeadTexture != null) {
        // Center texture at the end point tip
        Vector2 texSize = arrowHeadTexture.GetSize();
        DrawTextureRect(arrowHeadTexture, new Rect2(-texSize.X, -texSize.Y / 2f, texSize.X, texSize.Y), false, color);
      }
      else {
        // Fallback procedural triangle head (consistent size independent of length)
        var headPoints = new Vector2[]
        {
        new (0, 0),             // Tip
        new (-24, -12),         // Top wing
        new (-18, 0),           // Inner notch (optional styling)
        new (-24, 12)           // Bottom wing
        };
        DrawPolygon(headPoints, [color]);
      }

      // Reset transform so it doesn't mess up subsequent draws
      DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }
  }
}
