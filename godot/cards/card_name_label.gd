@tool
extends Label

@export var min_font_size := 10

func _ready():
	fit_text()

func fit_text():
	if not is_inside_tree():
		return

	var available_width = get_viewport_rect().size.x
	var font_size = theme.default_font_size
	
	while font_size > min_font_size:
		add_theme_font_size_override("font_size", font_size)
		
		if get_parent_control().get_minimum_size().x <= available_width:
			break
			
		font_size -= 1


func _on_card_definition_changed(definition: CardDefinition) -> void:
	fit_text()
