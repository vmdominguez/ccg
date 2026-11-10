@tool
class_name Badge
extends Control

@onready var background_spray: TextureRect = $BackgroundSpray
@onready var icon: TextureRect = $MarginContainer/Icon
@onready var value_label: Label = $Value

@export_category("Background Spray")

@export var background_spray_texture: Texture2D:
	set(value):
		background_spray_texture = value
		if is_node_ready():
			background_spray.texture = value

@export var background_spray_color: Color:
	set(value):
		background_spray_color = value
		if is_node_ready():
			background_spray.self_modulate = value

@export_category("Icon")

@export var icon_texture: Texture2D:
	set(value):
		icon_texture = value
		if is_node_ready():
			icon.texture = value

@export var icon_color: Color:
	set(value):
		icon_color = value
		if is_node_ready():
			icon.self_modulate = value

@export var icon_drop_shadow := false:
	set(value):
		icon_drop_shadow = value
		if is_node_ready():
			_update_icon_drop_shadow()

@export var icon_drop_shadow_color: Color:
	set(value):
		icon_drop_shadow_color = value
		if is_node_ready():
			_update_icon_drop_shadow()

@export_category("Value")

var vector_character_spacing := -1

@export var value: Variant = "0":
	set(val):
		value = val
		if is_node_ready():
			_update_value_label()

@export var value_color: Color = Color.WHITE:
	set(value):
		value_color = value
		if is_node_ready():
			_update_value_label()
			
@export var vector_separator: String = "×":
	set(value):
		vector_separator = value
		if is_node_ready():
			_update_value_label()
		
@export_category("Appearance")

@export var margin: int = 5:
	set(value):
		margin = value
		if is_node_ready():
			_update_margin()

@export var font_size: int = 24:
	set(value):
		font_size = value
		if is_node_ready():
			value_label.add_theme_font_size_override("font_size", value)

func _ready() -> void:
	background_spray_texture = background_spray_texture
	background_spray.self_modulate = background_spray_color
	icon.texture = icon_texture
	icon.self_modulate = icon_color
	_update_icon_drop_shadow()
	_update_value_label()
	value_label.add_theme_font_size_override("font_size", font_size)
	_update_margin()
	
func _update_value_label() -> void:
	var valStr: String
	match typeof(value):
		TYPE_VECTOR2I:
			valStr = "%d%s%d" % [value.x, vector_separator, value.y]
		_:
			valStr = str(value)
	value_label.text = valStr
	
	value_label.add_theme_color_override("font_color", value_color)
	
	
func _update_margin() -> void:
	var margin_container: MarginContainer = $MarginContainer
	for dir in ["left", "top", "right", "bottom"]:
		var prop := "margin_%s" % dir
		if margin == 0:
			if margin_container.has_theme_constant_override(prop):
				margin_container.remove_theme_constant_override(prop)
		else:
			margin_container.add_theme_constant_override(prop, margin)

func _update_icon_drop_shadow() -> void:
	if icon_drop_shadow:
		if icon.material is not ShaderMaterial:
			var mat := ShaderMaterial.new()
			mat.shader = load("res://shaders/drop_shadow.gdshader")
			icon.material = mat
		var shader_material := icon.material as ShaderMaterial
		shader_material.set_shader_parameter("shadow_color", icon_drop_shadow_color)
	else:
		icon.material = null
