@tool
extends Node3D

signal card_definition_changed(definition: CardDefinition)

@export var definition: CardDefinition:
	set(value):
		definition = value
		if is_node_ready():
			card_definition_changed.emit(definition)

func _ready():
	card_definition_changed.emit(definition)
