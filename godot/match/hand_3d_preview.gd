@tool
extends Node3D

@onready var hand: Hand3D = $Hand
@onready var cards: Node3D = $Cards

@export var max_width := 8.0:
	set(value):
		max_width = value
		if is_instance_valid(hand):
			hand.max_width = max_width

var card_count = 0


var _card_scene: PackedScene = preload("res://cards/card_3d.tscn")
var test_cards: Array[CardData] = [
	preload("res://testdata/samurai_no_bushi.tres"),
	preload("res://testdata/i_flowers.tres"),
	preload("res://testdata/long_name_card.tres"),
]

func _ready() -> void:
	if Engine.is_editor_hint():
		_update_preview()

func _reset():
	hand.clear_cards()
	card_count = 0
	for child in cards.get_children():
		if child is not MeshInstance3D:
			child.queue_free()

func _on_add_card_button_pressed() -> void:
	_add_card(true)

func _on_reset_button_pressed() -> void:
	_reset()

func _add_card(delay = false) -> void:
	var card_data: CardData
	if card_count < len(test_cards):
		card_data = test_cards[card_count]
	else:
		card_data = CardData.new()
		card_data.Name = "Card %s" % (card_count + 1)
		card_data.CurrentCost = card_count
	card_count += 1

	var card := _card_scene.instantiate() as Card3D
	card.card_data = card_data

	cards.add_child(card)

	if delay:
		await get_tree().create_timer(0.3).timeout
	hand.add_card(card)


func _update_preview() -> void:
	for i in range(test_cards.size()):
		_add_card(false)
