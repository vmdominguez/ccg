using Godot;
using vmd.ccg.Godot.Cards;

namespace vmd.ccg.Godot.Match;

public partial class Hand {

  public TargetingArrow Arrow => this.EnsureNode<TargetingArrow>("TargetingArrow", node => node.ZIndex = 1);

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

      source.Connect(CanvasItem.SignalName.ItemRectChanged, Callable.From(QueueRedraw));
    }

    public void UpdateTarget(bool isValid) {
      _endPoint = GetLocalMousePosition();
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
