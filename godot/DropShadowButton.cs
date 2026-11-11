using Godot;

namespace vmd.ccg.Godot;

[Tool]
[GlobalClass]
public partial class DropShadowButton : TextureButton {
  private enum SoftnessSetting {
    Normal = 0,
    Focused = 10,
    Highlighted = 15,
    Emphasized = 20
  }

  private SoftnessSetting Softness {
    get;
    set {
      field = value;

      UpdateSoftness();
    }
  } = SoftnessSetting.Normal;

  public override void _Ready() {
    var shader = GD.Load<Shader>("res://shaders/drop_shadow.gdshader");
    var shaderMaterial = new ShaderMaterial() { Shader = shader };
    shaderMaterial.SetShaderParameter("shadow_softness", 0f);
    Material = shaderMaterial;

    MouseEntered += () => Softness = SoftnessSetting.Highlighted;
    MouseExited += () => Softness = SoftnessSetting.Normal;
    FocusEntered += UpdateSoftness;
    FocusExited += UpdateSoftness;
    ButtonDown += () => Softness = SoftnessSetting.Emphasized;
    ButtonUp += () => Softness = SoftnessSetting.Normal;

    if (Disabled) {
      Disable();
    }
    else {
      Enable();
    }
  }

  private void UpdateSoftness() {
    if (Material is ShaderMaterial shaderMaterial) {
      float shadowSoftness = 0f;
      if (!Disabled) {
        shadowSoftness = (float)(HasFocus() && SoftnessSetting.Focused > Softness ? SoftnessSetting.Focused : Softness);
      }
      shaderMaterial.SetShaderParameter("shadow_softness", shadowSoftness);
    }
  }

  public void Disable() {
    SelfModulate = new Color(Colors.White, 0.6f);
    Disabled = true;
    UpdateSoftness();
  }
  public void Enable() {
    SelfModulate = Colors.White;
    Disabled = false;
    UpdateSoftness();
  }
}
