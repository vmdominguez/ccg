extends Node3D

@export var max_card_count_value: Label
@export var max_card_count_slider: HSlider
@export var card_count_value: Label
@export var card_count_slider: HSlider

@onready var instance: Deck3D = $Deck

var max_card_count := 50:
	set(value):
		max_card_count = value
		if instance:
			instance.max_card_count = value
		if is_instance_valid(max_card_count_value):
			max_card_count_value.text = str(value)
		if is_instance_valid(max_card_count_slider) and int(max_card_count_slider.value) != value:
			max_card_count_slider.value = value

		if max_card_count < card_count:
			card_count = max_card_count
		if is_instance_valid(card_count_slider):
			card_count_slider.max_value = value
		
var card_count := 50:
	set(value):
		card_count = value
		if instance:
			instance.card_count = value
		if is_instance_valid(card_count_value):
			card_count_value.text = str(value)
		if is_instance_valid(card_count_slider) and int(card_count_slider.value) != value:
			card_count_slider.value = value

func _ready():
	instance.max_card_count = max_card_count
	instance.card_count = card_count

func _on_card_count_slider_value_changed(value: float) -> void:
	card_count = int(value)

func _on_max_card_count_slider_value_changed(value: float) -> void:
	max_card_count = int(value)

func _on_reset_button_pressed() -> void:
	max_card_count = 50
	card_count = 50
