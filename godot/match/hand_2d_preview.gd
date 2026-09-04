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
