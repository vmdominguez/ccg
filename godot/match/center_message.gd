@tool
class_name MatchCenterMessage
extends Label

@export var message_duration := 1.0
@export var message_fade_duration := 1.0

signal message_displayed(id: int, message: String)
signal message_faded(id: int, message: String)

var _next_id := 0
var _message_queue: Array[Dictionary] = []
var _processing_queue := false
var _display_handlers: Dictionary[int,Callable] = {}

func _ready() -> void:
	hide()

func _enqueue_message(msg: String, fade: bool = true) -> int:
	var id := _next_id
	_next_id += 1
	_message_queue.push_back({
		"id": id,
		"message": msg,
		"fade": fade,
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

		if current["fade"]:
			# fade message out
			var tween := create_tween()
			tween.tween_property(self, "modulate:a", 0.0, message_fade_duration)
			await tween.finished
			hide()
			message_faded.emit(current["id"], current["message"])
			modulate.a = 1.0

	_processing_queue = false

func enqueue_message(
	message: String,
	barrier: TaskBarrier,
	fade: bool = true,
) -> int:
	barrier.Add()
	var msg_id := _enqueue_message(message, fade)
	var on_message_done := func(id: int, _message: String):
		if id != msg_id:
			return
		barrier.Done()
		var signal_handler := _display_handlers[msg_id]
		if message_displayed.is_connected(signal_handler):
			message_displayed.disconnect(signal_handler)
		_display_handlers.erase(msg_id)

	_display_handlers[msg_id] = on_message_done
	message_faded.connect(on_message_done)
	return msg_id
