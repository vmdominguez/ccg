@tool
extends Node3D

@export var card_count_value: Label
@export var slider: HSlider
@export var deck_scene: PackedScene
@onready var deck_spawn_point: Marker3D = $DeckSpawnPoint

var instance: Node

var card_count := 50:
	set(value):
		card_count = value
		if instance:
			instance.card_count = value
		if is_instance_valid(card_count_value):
			card_count_value.text = str(value)
		if is_instance_valid(slider) and int(slider.value) != value:
			slider.value = value

func _ready():
	_reset()

func _reset():
	card_count = 50
	if instance:
		instance.queue_free()
	if deck_scene:
		instance = deck_scene.instantiate()
		instance.card_count = card_count
		instance.global_transform = deck_spawn_point.global_transform
		deck_spawn_point.add_child(instance)

func _on_card_count_slider_value_changed(value: float) -> void:
	card_count = int(value)


func _on_reset_button_pressed() -> void:
	_reset()
