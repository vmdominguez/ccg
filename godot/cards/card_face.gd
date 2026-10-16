@tool
class_name CardFace
extends Control

@onready var art: TextureRect = $VBoxContainer/AspectRatioContainer/Art
@onready var name_label: CardNameLabel = $VBoxContainer/AspectRatioContainer/Art/NamePlate/CenterContainer/MarginContainer/Name
@onready var description_container: AspectRatioContainer = $VBoxContainer/DescriptionContainer
@onready var description: Label = $VBoxContainer/DescriptionContainer/MarginContainer/Panel/MarginContainer/Description

@export var card_data: CardData:
	set(value):
		card_data = value
		if is_node_ready():
			_update_card_data_controls()

@export var max_name_font_size: int:
	set(value):
		max_name_font_size = value
		if is_node_ready():
			name_label.max_font_size = value
			
@export var description_font_size: int:
	set(value):
		description_font_size = value
		if is_node_ready():
			_update_description()

func _ready() -> void:
	name_label.max_font_size = max_name_font_size
	_update_card_data_controls()

func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED and is_instance_valid(name_label):
		_update_card_data_controls()

var description_container_margin_ratio := 24.0/900.0
var description_margin_ratio := 16.0/900.0

func _update_description() -> void:
	# update margins
	var effective_description_container_margin = max(2, int(size.x * description_container_margin_ratio))
	var effective_container_margin = max(8, int(size.x * description_margin_ratio))
	for dir in ["left", "right", "top", "bottom"]:
		description_container.get_node("MarginContainer").add_theme_constant_override("margin_%s" % dir, effective_description_container_margin)
		description_container.get_node("MarginContainer/Panel/MarginContainer").add_theme_constant_override("margin_%s" % dir, effective_container_margin)

	description.add_theme_font_size_override("font_size", description_font_size)
	if card_data:
		description_container.visible = not card_data.Description.is_empty()
		description.text = card_data.Description
	else:
		if Engine.is_editor_hint():
			description_container.visible = true
			description.text = "This is the card description."
		else:
			description_container.visible = false
			description.text = ""

func _update_card_data_controls() -> void:
	if card_data:
		name_label.set_and_fit_text(size.x, card_data.Name)
		art.texture = card_data.Art
	else:
		name_label.set_and_fit_text(size.x)
	_update_description()
