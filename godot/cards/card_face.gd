@tool
class_name CardFace
extends Control

@onready var name_label: CardNameLabel = $VBoxContainer/AspectRatioContainer/Art/NamePlate/CenterContainer/MarginContainer/Name

@export var card_data: CardData:
	set(value):
		if is_node_ready() and value != null:
			name_label.set_and_fit_text(size.x, value.Name)

@export var max_name_font_size: int:
	set(value):
		max_name_font_size = value
		if is_node_ready():
			name_label.max_font_size = value

func _ready() -> void:
	name_label.max_font_size = max_name_font_size
	_update_name_label()

func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED and is_instance_valid(name_label):
		_update_name_label()

func _update_name_label() -> void:
	if card_data:
		name_label.set_and_fit_text(size.x, card_data.Name)
	else:
		name_label.set_and_fit_text(size.x)
