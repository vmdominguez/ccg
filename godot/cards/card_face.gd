@tool
extends Control

@onready var name_label: Label = $NamePlate/MarginContainer/Name

@export var card_definition: CardDefinition:
	set(value):
		if is_node_ready() and value != null:
			name_label.set_and_fit_text(value.Name)
