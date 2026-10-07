shader_type canvas_item;

uniform vec4 color_a : source_color = vec4(0.98, 0.68, 0.8, 1.0);
uniform vec4 color_b : source_color = vec4(0.49, 0.35, 0.52, 1.0);
uniform vec2 direction = vec2(-1.0, 1.0);
uniform float speed = .1;

uniform bool deterministic = false;
uniform float time = 0.0;

float get_time() {
	return deterministic ? time : TIME;
}

void fragment() {
    // project the UV onto direction vector
    float norm_dir = dot(UV, normalize(direction));
    
    // create a smooth wave using sin()
    // by dividing by 2 and adding 0.5, the values stay strictly between 0.0 and 1.0
    float wave = sin(norm_dir * 3.14159 + get_time() * speed) * 0.5 + 0.5;
    
    COLOR = mix(color_a, color_b, wave);
}
