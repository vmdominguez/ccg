extends Node2D

@onready var hand: Hand2D = $HandLayer/MarginContainer/Hand2D

var card_count := 0
var test_cards: Array[CardData] = [
	preload("res://testdata/samurai_no_bushi.tres"),
	preload("res://testdata/i_flowers.tres"),
	preload("res://testdata/long_name_card.tres"),
]

func _add_card() -> void:
	var card_data: CardData
	if card_count < len(test_cards):
		card_data = test_cards[card_count]
	else:
		card_data = CardData.new()
		card_data.Name = "Card %s" % (card_count + 1)
		card_data.BaseCost = card_count
	var card_index := card_count
	card_count += 1
	
	var tween := hand.AddCard(card_data)
	tween.finished.connect(
		func():
			print("card %s added" % card_index),
		CONNECT_ONE_SHOT
	)

@onready var decrement_player_ap_button: Button = $UI/VBoxContainer/HBoxContainer/DecrementAPButton
@onready var increment_player_ap_button: Button = $UI/VBoxContainer/HBoxContainer/IncrementAPButton
@onready var player_ap_label: Label = $UI/VBoxContainer/HBoxContainer/APLabel

var player_ap := 0:
	set(value):
		player_ap = value
		if is_instance_valid(player_ap_label):
			player_ap_label.text = str(value)
		
		if value == 0:
			if is_instance_valid(decrement_player_ap_button):
				decrement_player_ap_button.disabled = true
		else:
			if is_instance_valid(decrement_player_ap_button):
				decrement_player_ap_button.disabled = false
		
		if is_instance_valid(hand):
			hand.PlayerAP = player_ap


func _on_decrement_ap_button_pressed() -> void:
	player_ap -= 1


func _on_increment_ap_button_pressed() -> void:
	player_ap += 1
