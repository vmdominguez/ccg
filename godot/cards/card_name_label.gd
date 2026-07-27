@tool
extends Label

@export var min_font_size := 10
@export var root_control: Control

func _ready():
	fit_text()

func fit_text():
	if not (is_inside_tree() and root_control):
		return

	var available_width = root_control.size.x
	var font_size = theme.default_font_size
	
	while font_size > min_font_size:
		add_theme_font_size_override("font_size", font_size)
		
		if get_parent_control().get_minimum_size().x <= available_width:
			break
			
		font_size -= 1


func set_and_fit_text(value: String) -> void:
	text = value
	fit_text()
