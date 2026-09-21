extends Node2D

@onready var hand: Hand = $HandLayer/MarginContainer/Hand

var card_count := 0

func _add_card() -> void:
	var card_index := card_count
	card_count += 1
	var card_data := TestCardRepository.GetNextTestCard(card_index)

	var tween := hand.AddCard(card_data)
	if tween:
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
