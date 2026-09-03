@tool
class_name CardNameLabel
extends Label

@export var min_font_size := 10
@export var max_font_size: int
@export var margin_x_ratio := 30.0 / 900.0
@export var minimum_margin_x := 21
@export var margin_y_ratio := 20.0 / 900.0
@export var minimum_margin_y := 14

func fit_text(available_width: float):
	var parent_control := get_parent_control()
	if parent_control is MarginContainer:
		var margin_container := parent_control as MarginContainer
		var margin_x = max(int(available_width * margin_x_ratio), minimum_margin_x)
		var margin_y = max(int(available_width * margin_y_ratio), minimum_margin_y)
		margin_container.add_theme_constant_override("margin_left", margin_x)
		margin_container.add_theme_constant_override("margin_right", margin_x)
		margin_container.add_theme_constant_override("margin_top", margin_y)
		margin_container.add_theme_constant_override("margin_bottom", margin_y)
	
	var font_size: int
	if max_font_size > min_font_size:
		font_size = min(max_font_size, theme.default_font_size)
	else:
		font_size = theme.default_font_size
	
	while font_size > min_font_size:
		add_theme_font_size_override("font_size", font_size)
		
		if get_parent_control().get_minimum_size().x <= available_width:
			break
			
		font_size -= 1


func set_and_fit_text(available_width: float, value: Variant = null) -> void:
	if value:
		text = str(value)
	fit_text(available_width)
