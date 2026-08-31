class_name MatchCenterMessage
extends Label

@export var message_duration := 1.0
@export var message_fade_duration := 1.0

signal message_displayed(id: int, message: String)

var _next_id := 0
var _message_queue: Array[Dictionary] = []
var _processing_queue := false
var _display_handlers: Dictionary[int,Callable] = {}

func _ready() -> void:
	hide()

func enqueue_message(msg: String) -> int:
	var id := _next_id
	_next_id += 1
	_message_queue.push_back({
		"id": id,
		"message": msg
	})

	if not _processing_queue:
		_processing_queue = true
		call_deferred("_process_queue")

	return id

func _process_queue() -> void:
	while _message_queue.size() > 0:
		var current := _message_queue.pop_front() as Dictionary
		
		# show the message
		text = current["message"]
		show()
		message_displayed.emit(current["id"], current["message"])
		
		# wait message_duration
		await get_tree().create_timer(message_duration).timeout

		# fade message out
		var tween := create_tween()
		tween.tween_property(self, "modulate:a", 0.0, message_fade_duration)
		await tween.finished
		hide()
		modulate.a = 1.0

	_processing_queue = false

func _on_turn_started(
	_playerId: int,
	playerName: String,
	isPerspectivePlayer: bool,
	barrier: TaskBarrier
) -> void:
	barrier.Add()
	var msg_id := enqueue_message("Your Turn" if isPerspectivePlayer else ("%s's Turn" % playerName))
	var on_message_displayed := func(id: int, _message: String):
		if id != msg_id:
			return
		barrier.Done()
		var signal_handler := _display_handlers[msg_id]
		if message_displayed.is_connected(signal_handler):
			message_displayed.disconnect(signal_handler)
		_display_handlers.erase(msg_id)

	_display_handlers[msg_id] = on_message_displayed
	message_displayed.connect(on_message_displayed)
