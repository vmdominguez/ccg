@tool
extends Control

@export var name_label: Label

func _on_card_definition_changed(definition: CardDefinition) -> void:
	name_label.set_and_fit_text(definition.Name)
