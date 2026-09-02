@tool
class_name CardFace
extends Control

@onready var name_label: Label = $NamePlate/MarginContainer/Name

@export var card_data: CardData:
	set(value):
		if is_node_ready() and value != null:
			name_label.set_and_fit_text(value.Name)
