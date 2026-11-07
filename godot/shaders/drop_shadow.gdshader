shader_type canvas_item;

uniform vec4 shadow_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec2 shadow_offset = vec2(0.0, 0.0);
// Controls the blur radius (in pixels).
// 0 = sharp shadow
// 1 = slight blur
// 2-4 = progressively softer
uniform float shadow_softness = 10.0;

void fragment() {
    // size of one texel in UV coordinates
    // TEXTURE_PIXEL_SIZE is (1 / texture_width, 1 / texture_height)
    vec2 texel = TEXTURE_PIXEL_SIZE;
    // sample the original image
    vec4 image = texture(TEXTURE, UV);
    // position where the shadow should be sampled
    vec2 shadow_uv = UV - shadow_offset * texel;

    // accumulate alpha from neighboring pixels
    float shadow_alpha = 0.0;
    float total_weight = 0.0;

    // sample a 5x5 grid around the shadow position
    // the larger shadow_softness becomes, the farther apart
    // these samples are, making the shadow blurrier
    for (int x = -2; x <= 2; x++) {
        for (int y = -2; y <= 2; y++) {
            vec2 offset = vec2(float(x), float(y)) * shadow_softness * texel;

            // give closer samples more weight than distant ones
            float weight = 1.0 / (1.0 + length(vec2(float(x), float(y))));

            shadow_alpha += texture(TEXTURE, shadow_uv + offset).a * weight;
            total_weight += weight;
        }
    }

    // normalize so alpha stays between 0 and 1
    shadow_alpha /= total_weight;

    // draw the shadow
    vec4 shadow = shadow_color;
    shadow.a *= shadow_alpha;

    // draw the original image over the shadow
    // COLOR includes the node's self_modulate value
    COLOR = mix(shadow, image * COLOR, image.a);
}
