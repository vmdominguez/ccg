@tool
extends Control

@onready var background_spray: TextureRect = $BackgroundSpray
@onready var icon: TextureRect = $MarginContainer/Icon
@onready var value_label: Label = $Value

@export var background_spray_color := Color.BLACK:
	set(value):
		background_spray_color = value
		if is_node_ready():
			_update_background()

@export var icon_texture: Texture2D:
	set(value):
		icon_texture = value
		if icon_texture and is_node_ready():
			icon.texture = icon_texture

@export var value := "0":
	set(val):
		value = val
		if is_node_ready():
			value_label.text = value

func _ready() -> void:
	_update_background()
	
func _update_background():
	if background_spray_color != null:
		background_spray.self_modulate = background_spray_color
