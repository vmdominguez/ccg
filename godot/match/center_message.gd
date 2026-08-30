class_name MatchCenterMessage
extends Label

@export var message_duration := 1.0
@export var message_fade_duration := 1.0

var _message_queue: Array[String] = []
var _processing_queue := false

func _ready() -> void:
	hide()

func _enqueue_message(msg: String) -> void:
	_message_queue.push_back(msg)
	
	if not _processing_queue:
		_processing_queue = true
		
		while _message_queue.size() > 0:
			text = _message_queue.pop_front()
			show()
			await get_tree().create_timer(message_duration).timeout
			
			var tween := create_tween()
			tween.tween_property(self, "modulate:a", 0.0, message_fade_duration)
			await tween.finished
			hide()
			modulate.a = 1.0
		
		_processing_queue = false


func _on_turn_started(_playerId: int, playerName: String, isPerspectivePlayer: bool) -> void:
	_enqueue_message("Your Turn" if isPerspectivePlayer else ("%s's Turn" % playerName))
