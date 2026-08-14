@tool
class_name Hand
extends Node3D

@export var max_width := 10.0:
	set(value):
		max_width = value
		_position_bounds()

@export var gap := 0.1
@export var reposition_duration := 0.3
@export var hover_height := 2.0
@export var hover_scale := 2.0
@export var hover_duration := 0.3

# using Node3D instead of Card3D since the preview doesn't use real cards
var _cards: Array[Node3D] = []
var _hovered_card: Card3D

func _ready():
	_position_bounds()

	if Engine.is_editor_hint() and preview_enabled:
		_update_preview()
	else:
		_arrange_cards(reposition_duration)
		
func set_cards(cards: Array[Node3D]) -> void:
	while _cards.size() > 0:
		remove_card(0, false)
	for card in cards:
		add_card(card, false)
	_arrange_cards(reposition_duration)

func add_card(card: Card3D, arrange = true):
	_cards.push_back(card)
	if arrange:
		_arrange_cards(reposition_duration)
	card.hovered.connect(_on_card_hovered)
	card.unhovered.connect(_on_card_unhovered)

func remove_card(card_index: int, arrange = true):
	var card = _cards[card_index]
	card.unhovered.disconnect(_on_card_unhovered)
	card.hovered.disconnect(_on_card_hovered)
	_cards.remove_at(card_index)
	if arrange:
		_arrange_cards(reposition_duration)

func _position_bounds():
	if is_instance_valid($LeftBounds):
		$LeftBounds.position.x = -(max_width / 2.0)
	if is_instance_valid($RightBounds):
		$RightBounds.position.x = max_width / 2.0

func _arrange_cards(duration: float, unhovered_card: Card3D = null, cards: Array[Node3D] = _cards):
	if len(cards) == 0 or not is_inside_tree():
		return

	# determine the bounds of the cards widths + gaps
	var cards_width := 0.0
	var cards_height := 0.0
	for card in cards:
		var aabb = card.get_aabb()
		cards_width += aabb.size.x
		cards_height += aabb.size.y

	var effective_gap := 0.0
	if len(cards) > 1:
		effective_gap = min(gap, (max_width - cards_width) / (len(cards) - 1))

	var total_width := cards_width + (effective_gap * (len(cards) - 1))

	var current_left_bounds_x := -(total_width / 2.0)
	var y_index := 0.0

	for card in cards:
		var aabb = card.get_aabb()

		var new_offset = Vector3(
			current_left_bounds_x + (aabb.size.x / 2.0),
			y_index,
			0,
		)
		var new_scale = Vector3.ONE
		
		if card == _hovered_card:
			new_scale = Vector3(hover_scale, hover_scale, hover_scale)
			new_offset += (
				Vector3.FORWARD * hover_height +
				Vector3.UP * cards_height
			)
		var card_parent = card.get_parent()
		var new_position = card_parent.to_local(to_global(new_offset))

		# apply the scale transform immediately
		card.scale = new_scale
		if card == _hovered_card:
			# if hovered, move the card immediately just before its destination
			card.position = new_position - (Vector3.FORWARD * (hover_height * 0.2))
		if card == unhovered_card:
			# if the card was just unhovered, move it immediately just before its destination
			card.position = new_position + (Vector3.FORWARD * (hover_height * 0.2))

		var tween := (create_tween()
			.set_trans(Tween.TRANS_CUBIC)
			.set_ease(Tween.EASE_OUT))

		tween.parallel().tween_property(card, "position", new_position, duration)
		# ensure the card is facing UP relative to this node
		var new_basis: Basis = card_parent.global_transform.basis.inverse() * global_basis
		tween.parallel().tween_property(card, "rotation", new_basis.get_euler(), duration)

		current_left_bounds_x += aabb.size.x + effective_gap
		# if we're overlapping cards, the y-index needs to increase with each
		if effective_gap < 0:
			y_index += aabb.size.y

func _on_card_hovered(card: Card3D):
	_hovered_card = card
	_arrange_cards(hover_duration)

func _on_card_unhovered(card: Card3D):
	if card == _hovered_card:
		_hovered_card = null
		_arrange_cards(hover_duration, card)

# Preview

@export_group("Preview")
@export var preview_enabled := true:
	set(value):
		preview_enabled = value
		_update_preview()

@export_range(0, 20)
var preview_card_count := 5:
	set(value):
		preview_card_count = value
		_update_preview()

var _preview_card_scene := preload("res://art/glb/card.glb")
var _preview: Node3D
var _preview_cards: Array[Node3D] = []

func _update_preview() -> void:
	if not Engine.is_editor_hint():
		return

	if not preview_enabled:
		if _preview:
			_preview.queue_free()
		_preview = null
		_preview_cards = []
		return

	if not _preview:
		_preview = Node3D.new()
		_preview.owner = null
		add_child(_preview, false, Node.INTERNAL_MODE_FRONT)

	# grow
	while len(_preview_cards) < preview_card_count:
		var card = _preview_card_scene.instantiate()
		_preview.add_child(card)
		_preview_cards.append(card)

	# shrink
	while len(_preview_cards) > preview_card_count:
		var card = _preview_cards.pop_back()
		card.queue_free()

	_arrange_cards(reposition_duration, null, _preview_cards)
