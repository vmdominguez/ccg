@tool
extends Marker3D

var _card_glb_scene := preload("res://art/glb/card.glb")

@export var preview := false:
	set(value):
		preview = value
		var drawn_card := get_node_or_null("DrawnCard")
		if drawn_card:
			drawn_card.visible = value

func _ready() -> void:
	if Engine.is_editor_hint():
		var drawn_card := _card_glb_scene.instantiate()
		drawn_card.owner = null
		drawn_card.name = "DrawnCard"
		drawn_card.visible = preview
		add_child(drawn_card)
