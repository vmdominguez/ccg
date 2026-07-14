@tool
extends Control

@export var name_label: Label

@export var card_definition: CardDefinition:
	set(value):
		if is_node_ready() and value != null:
			name_label.set_and_fit_text(value.Name)
