shader_type canvas_item;

uniform vec2 cloud_direction = vec2(-0.005, 0.002);

uniform vec4 cloud_color : source_color =
    vec4(1.0, 1.0, 1.0, 1.0);

uniform float cloud_scale : hint_range(0.1, 5.0) = 1.0;
uniform float cloud_density : hint_range(0.0, 1.0) = 0.5;
uniform float cloud_softness : hint_range(0.01, 0.5) = 0.15;

uniform bool deterministic = false;
uniform float time = 0.0;

float get_time() {
	return deterministic ? time : TIME;
}

void fragment() {
    vec2 uv = UV * cloud_scale;

    uv += get_time() * cloud_direction;

    float noise = texture(TEXTURE, fract(uv)).r;

    float cloud_mask = smoothstep(
        cloud_density - cloud_softness,
        cloud_density + cloud_softness,
        noise
    );

    COLOR = vec4(
        cloud_color.rgb,
        cloud_mask * cloud_color.a
    );
}
