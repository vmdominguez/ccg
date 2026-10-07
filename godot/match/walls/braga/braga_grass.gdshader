shader_type canvas_item;

uniform float wind_amplitude = 0.005;
uniform float wind_speed = 1.5;
uniform float wind_frequency = 4.0;
// how strongly the broad wind affects the grass
uniform float broad_wind_strength = 0.7;
// how much individual blade variation affects the motion
uniform float local_wind_strength = 0.3;
// UV y positions within the texture where the grass actually is
uniform float grass_start_uv_y = 0.72;
uniform float grass_end_uv_y = 0.63;

varying float sprite_seed;
varying vec2 sprite_world_position;

uniform bool deterministic = false;
uniform float time = 0.0;

float get_time() {
	return deterministic ? time : TIME;
}

float rand(float x) {
    return fract(sin(x * 12.9898) * 43758.5453);
}

void vertex() {
    // MODEL_MATRIX is available in the vertex stage
    vec2 world_pos = (MODEL_MATRIX * vec4(0.0, 0.0, 0.0, 1.0)).xy;

    sprite_world_position = world_pos;

    // Bypass the position hash for reproducible snapshots.
    sprite_seed = deterministic ? 0.0 : rand(world_pos.x + world_pos.y * 37.17);
}

void fragment() {
    vec2 uv = UV;
    // per-sprite variation
    float phase = sprite_seed * 6.28318;

    float speed = deterministic ? 1.0 : mix(
        0.8,
        1.2,
        rand(sprite_seed + 17.3)
    );

    float strength = deterministic ? 1.0 : mix(
        0.7,
        1.3,
        rand(sprite_seed + 42.7)
    );

    // all grass responds to the same general
    // gust, but its phase varies across space
    float broad_wind = sin(
        get_time() * wind_speed +
        sprite_world_position.x * 0.03
    );

    float local_wind = sin(
        uv.y * wind_frequency +
        get_time() * wind_speed * speed +
        phase
    );

    // combine coherent wind with individual variation
    float wind =
        broad_wind * broad_wind_strength +
        local_wind * local_wind_strength;

    // stronger movement toward the top of the blade
    float height = smoothstep(
	    grass_start_uv_y,
	    grass_end_uv_y,
	    uv.y
	);

    float displacement =
        wind *
        wind_amplitude *
        strength *
        height;

    uv.x += displacement;

    COLOR = texture(TEXTURE, uv);
}
