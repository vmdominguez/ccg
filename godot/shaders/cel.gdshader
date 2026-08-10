/* source: https://saturnmind.hashnode.dev/shaders-cel-shading */

shader_type spatial;
// depth_draw_opaque: ensures the shader draws opaque objects with
//   depth testing, meaning objects closer to the camera obscure those
//   farther away, preventing visual artifacts like incorrect object overlap
// specular_schlick_ggx: applies a physically based rendering (PBR)
//   method to calculate reflections
render_mode depth_draw_opaque, specular_schlick_ggx;

group_uniforms Material;
uniform float alpha_scissor_threshold : hint_range(0.0, 1.0, 0.001);
// base color (default white)
uniform vec4 color : source_color = vec4(1.0);
// optional 2D texture for color
uniform sampler2D albedo_texture;
uniform float metallic : hint_range(0.0, 1.0) = 0.0;
uniform float roughness : hint_range(0.0, 1.0) = 0.5;

group_uniforms Lighting;
// background light (default is low-intensity)
uniform vec3 ambient_light : source_color = vec3(0.1);
uniform bool use_ambient_light = true;
// specular highlight size (higher value = smaller, sharper highlights)
uniform float shininess : hint_range(1.0, 128.0) = 32.0;
// scales specular highlight brightness
uniform float specular_intensity : hint_range(0.0, 2.0) = 1.0;
// rim lighting; controls the brightness of edge highlights
uniform float rim_strength : hint_range(0.0, 1.0) = 1.0;

group_uniforms CelShading;
// sets the cutoff for diffuse light-to-shadow transitions (controls cel-shaded banding effect)
uniform float diffuse_threshold : hint_range(0.0, 1.0) = 0.5;
// controls softness of edges of lighting bands
uniform float diffuse_smoothness : hint_range(0.0, 1.0) = 0.5;
uniform float specular_threshold : hint_range(0.0, 1.0) = 0.5;
uniform float specular_smoothness : hint_range(0.0, 1.0) = 0.0;
// sets the cutoff for edge highlights
uniform float rim_threshold : hint_range(0.0, 1.0) = 0.8;
// controls softness of edge highlights
uniform float rim_smoothness : hint_range(0.0, 1.0) = 0.0;
// the number of lighting bands for directional light
uniform int directional_cuts : hint_range(1, 10) = 3;
// the number of lighting bands for point light
uniform int non_directional_cuts : hint_range(1, 10) = 3;
// extends light around edges, softening transitions from lit to shadowed areas
uniform float wrap : hint_range(-2.0, 2.0) = 0.0;
// sharpens or softens lighting transitions
uniform float steepness : hint_range(1.0, 8.0) = 1.0;
// optional 1D texture for color grading
uniform bool use_ramp = false;
uniform sampler2D ramp : source_color;
uniform bool use_borders = false;
uniform float border_width : hint_range(0.0, 0.1) = 0.01;
// toggle softer Half-Lambert lighting
uniform bool use_half_lambert = false;

void fragment() {
  vec4 tx = texture(albedo_texture, UV);
  ALBEDO = tx.rgb * color.rgb;
  ALPHA = tx.a * color.a;
  ALPHA_SCISSOR_THRESHOLD = alpha_scissor_threshold;
  if (use_ambient_light) {
    EMISSION = ALBEDO.rgb * ambient_light;
  } else {
    EMISSION = vec3(0.0);
  }
  METALLIC = metallic;
  ROUGHNESS = roughness;
}

void light() {
  // calculate the diffuse lighting angle
  // (cosign of angle between the surface normal `NORMAL`
  // and light direction `LIGHT`);
  // 1 means fully lit and -1 means fully shaddowed
  float NdotL = dot(NORMAL, LIGHT);
  float diffuse;
  if (use_half_lambert) {
    diffuse = pow(0.5 * NdotL + 0.5, 2.0);
  } else {
    diffuse = clamp(NdotL + wrap, 0.0, 1.0) * steepness;
  }
  // apply distance falloff
  diffuse *= ATTENUATION;

  // compute step size for discrete bands
  int cuts = LIGHT_IS_DIRECTIONAL ? directional_cuts : non_directional_cuts;
  float cuts_inv = 1.0 / float(cuts);
  // quantize diffuse lighting
  float diffuse_cell = floor(diffuse * float(cuts)) * cuts_inv;
  diffuse_cell = smoothstep(
    diffuse_threshold - diffuse_smoothness,
    diffuse_threshold + diffuse_smoothness,
    diffuse_cell
  );

  float border = 0.0;
  if (use_borders) {
    // create a binary mask for dark lines between light and shadow,
    // resulting in border as the outline contribution
    float corr_border_width = length(cross(NORMAL, LIGHT)) * border_width * steepness;
    border = step(diffuse_cell - corr_border_width, diffuse)
            - step(1.0 - corr_border_width, diffuse);
  }

  // colored diffuse lighting
  vec3 diffuse_contrib = ALBEDO * LIGHT_COLOR / 3.14159;
  if (use_ramp) {
    diffuse_contrib *= texture(ramp, vec2(diffuse_cell * (1.0 - border), 0.0)).rgb;
  } else {
    diffuse_contrib *= diffuse_cell * (1.0 - border);
  }

  float dist_atten = LIGHT_IS_DIRECTIONAL ? 1.0 : ATTENUATION;

  // normalized `LIGHT + VIEW` averages light and view directions
  vec3 halfway = normalize(LIGHT + VIEW);
  float specular = pow(clamp(dot(NORMAL, halfway), 0.0, 1.0), shininess) * specular_intensity;
  float specular_cell = smoothstep(
    specular_threshold - specular_smoothness,
    specular_threshold + specular_smoothness,
    specular
  );

  float rim = clamp(1.0 - dot(NORMAL, VIEW), 0.0, 1.0);
  float rim_cell = smoothstep(
    rim_threshold - rim_smoothness,
    rim_threshold + rim_smoothness,
    rim
  );

  // combine highlights
  float highlight = max(specular_cell, rim_cell * rim_strength);
  // combine lighting
  float light_contrib = diffuse_cell + highlight * diffuse_cell;
  DIFFUSE_LIGHT += light_contrib * diffuse_contrib * dist_atten;
}
