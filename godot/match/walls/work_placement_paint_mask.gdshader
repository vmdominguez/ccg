shader_type canvas_item;

// The brush stroke or noise texture used to rough up the edge
uniform sampler2D brush_texture : repeat_enable;
// Total number of horizontal rows to wipe across
uniform int num_rows = 5;
// Animation progress from 0.0 to 1.0
uniform float progress : hint_range(0.0, 1.0) = 0.0;
// How far the brush bristles extend out from the edge
uniform float brush_influence : hint_range(0.0, 0.5) = 0.5;

void fragment() {
    float y = UV.y;
    float x = UV.x;
    
    // 1. Calculate row positions
    float row_index = floor(y * float(num_rows));
    float row_progress_start = row_index / float(num_rows);
    float row_progress_end = (row_index + 1.0) / float(num_rows);
    
    // Normalize progress for this specific row (0.0 to 1.0)
    float row_t = clamp((progress - row_progress_start) / (row_progress_end - row_progress_start), 0.0, 1.0);
    
    // 2. Zigzag logic: Even rows left->right, Odd rows right->left
    bool is_even_row = mod(row_index, 2.0) == 0.0;
    float wipe_line = is_even_row ? row_t : (1.0 - row_t);
    
    // 3. Sample the brush texture 
    // We map the texture coordinates based on the row's local space so it stretches nicely
    vec2 brush_uv = vec2(x, fract(y * float(num_rows)));
    float brush_value = texture(brush_texture, brush_uv).r;
    
    // 4. Modify the wipe line using the brush shape
    // This pushes the edge back or forward depending on the texture's pixel value
    float modified_wipe = wipe_line + (brush_value - 0.5) * brush_influence;
    
    // 5. Calculate final paint mask visibility
    float mask = 0.0;
    if (is_even_row) {
        // Step creates a clean, pixel-perfect cut based on the modified line
        mask = step(x, modified_wipe);
    } else {
        mask = step(modified_wipe, x);
    }
    
    // Hard overrides to clean up artifacts at the absolute start/end of a row
    if (progress <= row_progress_start) mask = 0.0;
    if (progress >= row_progress_end) mask = 1.0;

    // Apply the brush-cut mask to Control Two
    COLOR = texture(TEXTURE, UV);
    COLOR.a *= mask;
}
