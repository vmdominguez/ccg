@tool
extends Node3D

@onready var hand: Node3D = $HandMarker/Hand
@onready var deck: Node3D = $Deck
@onready var spawn_point: Marker3D = $HandMarker
@onready var cards: Node3D = $Cards

@export var card_scene: PackedScene
@export var hand_scene: PackedScene
@export var max_width := 8.0:
	set(value):
		max_width = value
		if is_instance_valid(hand):
			hand.max_width = max_width

var card_count = 0

var test_cards: Array[CardDefinition] = [
	preload("res://testdata/samurai_no_bushi.tres"),
	preload("res://testdata/i_flowers.tres"),
	preload("res://testdata/long_name_card.tres"),
]

func _reset():
	deck.card_count += card_count
	card_count = 0
	for child in cards.get_children():
		if child is not MeshInstance3D:
			child.queue_free()
	if hand:
		hand.queue_free()
	if hand_scene:
		hand = hand_scene.instantiate()
		hand.max_width = max_width
		spawn_point.add_child(hand)

func _on_add_card_button_pressed() -> void:
	var card_definition: CardDefinition
	if card_count < len(test_cards):
		card_definition = test_cards[card_count]
	else:
		card_definition = CardDefinition.new()
		card_definition.Name = "Card %s" % (card_count + 1)
		card_definition.BaseCost = card_count
	card_count += 1
	
	var card := card_scene.instantiate() as Node3D
	card.definition = card_definition
	
	# start the card on the deck
	var card_deck_offset = Vector3(0, deck.get_aabb().size.y, 0)
	# card starts facing down on top of the deck
	card.position = cards.to_local(deck.to_global(card_deck_offset))
	card.basis = ((cards.global_transform.affine_inverse() * deck.global_transform)
		.basis
		.rotated(Vector3.RIGHT, PI)
	)
	cards.add_child(card)
	
	# then show the card as if it's been "drawn"
	deck.card_count -= 1
	var tween = create_tween()
	tween.tween_property(card, "transform", Transform3D(Basis(), Vector3.ZERO), 0.3)
	tween.finished.connect(func():
		await get_tree().create_timer(0.3).timeout
		hand.add_card(card))


func _on_reset_button_pressed() -> void:
	_reset()
