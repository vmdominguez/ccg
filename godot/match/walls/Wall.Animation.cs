using Godot;

namespace vmd.ccg.Godot.Match.Walls;

public partial class Wall {
  [ExportCategory("Animation")]
  private bool _enableAnimation = true;
  [Export]
  public bool EnableAnimation {
    get => _enableAnimation;
    set {
      _enableAnimation = value;
      if (IsNodeReady()) {
        UpdateAnimatedNodes();
      }
    }
  }

  private global::Godot.Collections.Dictionary<NodePath, WallAnimationSetting> _animatedNodes = [];
  [Export]
  public global::Godot.Collections.Dictionary<NodePath, WallAnimationSetting> AnimatedNodes {
    get => _animatedNodes;
    set {
      _animatedNodes = value;
      if (IsNodeReady()) {
        UpdateAnimatedNodes();
      }
    }
  }

  private void UpdateAnimatedNodes() {
    foreach (var (nodePath, setting) in AnimatedNodes) {
      if (nodePath is null || setting is null) {
        continue;
      }

      var node = GetNode(nodePath);

      if (setting.Visibility) {
        if (node is CanvasItem canvasItem) {
          canvasItem.Visible = EnableAnimation;
        }
        else {
          GD.PushWarning($"Unable to toggle visibility of {node.GetType()} node {node.Name} at path \"{nodePath}\"");
        }
      }

      if (setting.ShaderParameters is not null) {
        if (node is CanvasItem canvasItem) {
          if (canvasItem.Material is ShaderMaterial shaderMaterial) {
            foreach (var (parameter, @value) in setting.ShaderParameters) {
              Variant effectiveValue;
              switch (@value.VariantType) {
                case Variant.Type.Bool:
                  var boolValue = @value.AsBool();
                  effectiveValue = EnableAnimation ? boolValue : !boolValue;
                  break;
                default:
                  effectiveValue = !EnableAnimation;
                  break;
              }

              shaderMaterial.SetShaderParameter(parameter, effectiveValue);
            }
          }
          else {
            GD.PushWarning($"Unable to set shader parameters of node {node.Name} at path \"{nodePath}\": {nameof(Material)} is not {nameof(ShaderMaterial)}");
          }
        }
        else {
          GD.PushWarning($"Unable to set shader parameters of {node.GetType()} node {node.Name} at path \"{nodePath}\"");
        }
      }
    }
  }
}
