@tool
extends NinePatchRect

@onready var margin = $MarginContainer

func _ready():
	update_width()

func update_width():
	if not (is_inside_tree() and is_instance_valid(margin)):
		return
	
	var available_width = get_viewport_rect().size.x
	custom_minimum_size.x = min(margin.get_combined_minimum_size().x, available_width)


func _on_name_minimum_size_changed() -> void:
	update_width()
