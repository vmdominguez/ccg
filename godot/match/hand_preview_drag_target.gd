extends ColorRect

@onready var label: Label = $CenterContainer/DragFeedbackLabel

func _can_drop_data(_at_position: Vector2, _data: Variant) -> bool:
	return true

func _drop_data(_at_position: Vector2, data: Variant) -> void:
	var card_index = data["card_index"]
	label.text = "dropped card %s!" % card_index
	var timer := get_tree().create_timer(1)
	timer.timeout.connect(func ():
		label.text = "Drag cards here", CONNECT_ONE_SHOT)
