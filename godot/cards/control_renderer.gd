@tool
extends Node

@onready var face: Control = $FaceViewport/CardFace
@onready var cost_badge: Control = $CostBadgeViewport/CardBadge

func _on_card_definition_changed(definition: CardDefinition) -> void:
	if definition:
		if is_instance_valid(face):
			face.card_definition = definition
		if is_instance_valid(cost_badge):
			cost_badge.value = str(definition.BaseCost)
