using Godot;

namespace vmd.ccg.Godot;

[Tool]
[GlobalClass]
public partial class DropShadowButton : TextureButton {
  public override void _Ready() {
    var shader = GD.Load<Shader>("res://shaders/drop_shadow.gdshader");
    var shaderMaterial = new ShaderMaterial() { Shader = shader };
    shaderMaterial.SetShaderParameter("shadow_softness", 0f);
    Material = shaderMaterial;

    MouseEntered += () => shaderMaterial.SetShaderParameter("shadow_softness", Disabled ? 0 : 10);
    FocusEntered += () => shaderMaterial.SetShaderParameter("shadow_softness", Disabled ? 0 : 10);
    MouseExited += () => shaderMaterial.SetShaderParameter("shadow_softness", 0);
    FocusExited += () => shaderMaterial.SetShaderParameter("shadow_softness", 0);
    ButtonDown += () => shaderMaterial.SetShaderParameter("shadow_softness", Disabled ? 0 : 15f);
    ButtonUp += () => shaderMaterial.SetShaderParameter("shadow_softness", 0);

    if (Disabled) {
      Disable();
    }
    else {
      Enable();
    }
  }

  public void Disable() {
    SelfModulate = new Color(Colors.White, 0.6f);
    Disabled = true;
  }
  public void Enable() {
    SelfModulate = Colors.White;
    Disabled = false;
  }
}
