@tool
class_name CardRenderer
extends Node

@export var face: CardFace:
	set(value):
		face = value
		if is_node_ready():
			_update_card_controls()

@export var badge_bindings: Array[BadgeBinding]:
	set(value):
		badge_bindings = value
		if is_node_ready():
			_update_card_controls()

@export var card_data: CardData:
	set(value):
		card_data = value
		if is_node_ready():
			_update_card_controls()

func _ready() -> void:
	_update_card_controls()

func _update_card_controls():
	if not card_data:
		return
	if face:
		face.card_data = card_data
	for binding in badge_bindings:
		var badge = get_node(binding.badge_ui) as Badge
		badge.value = int(card_data.get(binding.property))
