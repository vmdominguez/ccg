@tool
extends Control

@export var value_label: Label

func _on_card_definition_changed(definition: CardDefinition) -> void:
	value_label.text = str(definition.BaseCost)
