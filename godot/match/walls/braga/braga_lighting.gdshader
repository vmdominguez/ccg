shader_type canvas_item;

// Blend mode configuration
// 0 = Multiply (Original behavior)
// 1 = Additive (Brighten with clouds/light shifts)
// 2 = Subtractive (Darken with clouds/shadow shifts)
uniform int blend_mode : hint_range(0, 2) = 0;

// Global transparency control (0.0 = completely invisible, 1.0 = fully visible)
uniform float transparency : hint_range(0.0, 1.0) = 1.0;

// The noise texture representing the cloud patterns
uniform sampler2D noise_texture : repeat_enable;
// Speed of the cloud movement (X and Y)
uniform vec2 speed = vec2(-0.005, 0.002);
// Controls how strong the cloud variation is
uniform float effect_strength : hint_range(0.0, 1.0) = 0.5;
// Overall intensity pulse speed
uniform float time_scale = 1.0;

uniform bool deterministic = false;
uniform float time = 0.0;

float get_time() {
	return deterministic ? time : TIME;
}

void fragment() {
    // Get the original color of your painted layer
    vec4 original_color = texture(TEXTURE, UV);
    
    // Calculate moving UV coordinates for the noise texture
    vec2 moving_uv = UV + (get_time() * speed);
    
    // Sample the noise texture (reads the grayscale value 0.0 to 1.0)
    float noise_value = texture(noise_texture, moving_uv).r;
    
    // Smoothly fluctuate the lighting over time to simulate shifting sky brightness
    float sky_pulse = sin(get_time() * time_scale) * 0.1 + 0.9;
    
    // The dynamic modifier combination of noise and pulse
    float modifier = noise_value * sky_pulse;
    
    // Prepare the output color variable
    vec3 final_rgb = original_color.rgb;
    
    // Process based on chosen blend mode
    if (blend_mode == 0) {
        // Multiply: Darkens/tints based on the modifier
        final_rgb = mix(original_color.rgb, original_color.rgb * modifier, effect_strength);
    } 
    else if (blend_mode == 1) {
        // Additive: Adds brightness based on the modifier
        final_rgb = original_color.rgb + (modifier * effect_strength * original_color.rgb);
    } 
    else if (blend_mode == 2) {
        // Subtractive: Subtracts brightness (creates deeper shadows) based on the modifier
        final_rgb = original_color.rgb - ((1.0 - modifier) * effect_strength * original_color.rgb);
        // Clamp to prevent values from going below pure black
        final_rgb = max(vec3(0.0), final_rgb);
    }
    
    // Apply final colors and combine with original alpha scaled by master transparency
    COLOR = vec4(final_rgb, original_color.a * transparency);
}
