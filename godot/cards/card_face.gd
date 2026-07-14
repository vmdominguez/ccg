@tool
extends Control

signal card_definition_changed(definition: CardDefinition)

@export var name_label: Label

func _on_card_definition_changed(definition: CardDefinition) -> void:
	name_label.text = definition.Name
	card_definition_changed.emit(definition)
