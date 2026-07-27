@tool
extends Node3D

@export var max_width := 10.0:
	set(value):
		max_width = value
		_position_bounds()

@export var gap := 0.1
@export var reposition_duration := 0.3
@export var hover_height := 0.5
@export var hover_duration := 0.2

# using Node3D instead of Card3D since the preview doesn't use real cards
var _cards: Array[Node3D] = []
var _hovered_card: Card3D

func _ready():
	_position_bounds()

	if Engine.is_editor_hint():
		_update_preview()

func add_card(card: Card3D):
	_cards.push_back(card)
	_arrange_cards(reposition_duration)
	card.hovered.connect(_on_card_hovered)
	card.unhovered.connect(_on_card_unhovered)

func remove_card(card_index: int):
	var card = _cards[card_index]
	card.unhovered.disconnect(_on_card_unhovered)
	card.hovered.disconnect(_on_card_hovered)
	_cards.remove_at(card_index)
	_arrange_cards(reposition_duration)

func _position_bounds():
	if is_instance_valid($LeftBounds):
		$LeftBounds.position.x = -(max_width / 2.0)
	if is_instance_valid($RightBounds):
		$RightBounds.position.x = max_width / 2.0

func _arrange_cards(duration: float, cards: Array[Node3D] = _cards):
	if len(cards) == 0 or not is_inside_tree():
		return

	# determine the bounds of the cards widths + gaps
	var cards_width := 0.0
	for card in cards:
		var aabb = card.get_aabb()
		cards_width += aabb.size.x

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
		if card == _hovered_card:
			new_offset += Vector3.FORWARD * hover_height
		var card_parent = card.get_parent()
		var new_position = card_parent.to_local(to_global(new_offset))

		var tween = create_tween()

		tween.parallel().tween_property(card, "position", new_position, duration)
		# ensure the card is facing UP relative to this node
		var new_basis = card_parent.global_transform.basis.inverse() * global_basis
		tween.parallel().tween_property(card, "basis", new_basis, duration)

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
		_arrange_cards(hover_duration)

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

var _preview_card_mesh: ArrayMesh = preload("res://cards/card_mesh.tres")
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
		var card = MeshInstance3D.new()
		card.mesh = _preview_card_mesh
		_preview.add_child(card)
		_preview_cards.append(card)

	# shrink
	while len(_preview_cards) > preview_card_count:
		var card = _preview_cards.pop_back()
		card.queue_free()

	_arrange_cards(reposition_duration, _preview_cards)
