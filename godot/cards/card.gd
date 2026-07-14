@tool
extends Node3D

signal card_definition_changed(definition: CardDefinition)

@export var definition: CardDefinition:
	set(value):
		definition = value
		card_definition_changed.emit(definition)
