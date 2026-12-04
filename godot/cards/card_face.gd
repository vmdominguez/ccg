@tool
class_name CardFace
extends Control

@onready var art_rect: TextureRect = $VBoxContainer/AspectRatioContainer/Art
@onready var name_label: CardNameLabel = $VBoxContainer/AspectRatioContainer/Art/NamePlate/CenterContainer/MarginContainer/Name
@onready var description_container: AspectRatioContainer = $VBoxContainer/DescriptionContainer
@onready var keywords_label: Label = $VBoxContainer/DescriptionContainer/MarginContainer/Panel/MarginContainer/VBoxContainer/KeywordsLabel
@onready var description_label: Label = $VBoxContainer/DescriptionContainer/MarginContainer/Panel/MarginContainer/VBoxContainer/DescriptionLabel

@export var card_name: String:
	set(value):
		card_name = value
		if is_node_ready():
			name_label.set_and_fit_text(size.x, card_name)

@export var keywords: Array[String]:
	set(value):
		keywords = value
		if is_node_ready():
			_update_description()

@export var description: String:
	set(value):
		description = value
		if is_node_ready():
			_update_description()

@export var art: Texture2D:
	set(value):
		art = value
		if is_node_ready() and is_instance_valid(art_rect):
			art_rect.texture = art
			if !art and Engine.is_editor_hint():
				art_rect.texture = load("res://art/img/card-art-placeholder-01.png")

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
	name_label.set_and_fit_text(size.x, card_name)
	art_rect.texture = art
	_update_description()

func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED and is_instance_valid(name_label):
		name_label.set_and_fit_text(size.x, card_name)
		_update_description()

var description_container_margin_ratio := 24.0/900.0
var description_margin_ratio := 16.0/900.0

func _update_description() -> void:
	# update margins
	var effective_description_container_margin = max(2, int(size.x * description_container_margin_ratio))
	var effective_container_margin = max(8, int(size.x * description_margin_ratio))
	for dir in ["left", "right", "top", "bottom"]:
		description_container.get_node("MarginContainer").add_theme_constant_override("margin_%s" % dir, effective_description_container_margin)
		description_container.get_node("MarginContainer/Panel/MarginContainer").add_theme_constant_override("margin_%s" % dir, effective_container_margin)

	description_label.add_theme_font_size_override("font_size", description_font_size)
	description_container.visible = (keywords and !keywords.is_empty()) or (description and !description.is_empty())
	if keywords and !keywords.is_empty():
		keywords_label.visible = true
		keywords_label.text = ", ".join(keywords)
	else:
		keywords_label.visible = false
		keywords_label.text = ""
	if description and !description.is_empty():
		description_label.visible = true
		description_label.text = description
	else:
		description_label.visible = false
		description_label.text = ""
