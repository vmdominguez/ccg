@tool
class_name CardNamePlate
extends Control

@export var height_ratio := 150.0 / 900.0
@onready var background_spray: NinePatchRect = $CenterContainer/BackgroundSpray
@onready var margin_container: MarginContainer = $CenterContainer/MarginContainer

func _on_margin_container_resized() -> void:
	if is_instance_valid(background_spray) and is_instance_valid(margin_container):
		background_spray.custom_minimum_size = margin_container.get_combined_minimum_size()
