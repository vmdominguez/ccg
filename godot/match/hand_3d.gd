@tool
class_name Hand3D
extends Node3D

signal card_added(card: Card3D)

@export var max_width := 10.0:
	set(value):
		max_width = value
		_position_bounds()

@export var gap := 0.1
@export var reposition_duration := 0.3
@export var hover_height := 2.0
@export var hover_scale := 2.0
@export var hover_duration := 0.3

@export var interactive := true:
	set(value):
		interactive = value
		for card in cards:
			if value:
				if not card.hovered.is_connected(_on_card_hovered):
					card.hovered.connect(_on_card_hovered)
				if not card.unhovered.is_connected(_on_card_unhovered):
					card.unhovered.connect(_on_card_unhovered)
			else:
				if card.unhovered.is_connected(_on_card_unhovered):
					card.unhovered.disconnect(_on_card_unhovered)
				if card.hovered.is_connected(_on_card_hovered):
					card.hovered.disconnect(_on_card_hovered)

@export_category("Drawn Cards")
@export var drawn_cards_marker: Node3D
@export var draw_duration := 2.0

@export_category("Bounds")
@export var left_bounds: Marker3D ## Optional left-hand marker for help visualizing hand boundary
@export var right_bounds: Marker3D ## Optional right-hand marker for help visualizing hand boundary

var _cards: Array[Card3D] = []
var _hovered_card: Card3D

var cards: Array[Card3D]:
	get:
		return _cards

func _ready():
	_position_bounds()
	_arrange_cards(reposition_duration)

func set_cards(c: Array[Node3D]) -> Array[Card3D]:
	var cleared := clear_cards(false)
	for card in c:
		add_card(card, false)
	_arrange_cards(reposition_duration)
	return cleared

func add_card(card: Card3D, arrange = true):
	add_cards([card] as Array[Node3D], arrange)

func add_cards(c: Array[Node3D], arrange = true):
	for card in c:
		cards.push_back(card)
	if arrange:
		if drawn_cards_marker:
			_arrange_cards(reposition_duration, null, drawn_cards_marker, false)
			await get_tree().create_timer(draw_duration).timeout
		_arrange_cards(reposition_duration)
	if interactive:
		for card in c:
			card.hovered.connect(_on_card_hovered)
			card.unhovered.connect(_on_card_unhovered)

func remove_card(card_index: int, arrange = true) -> Card3D:
	var card = cards[card_index]
	if card.unhovered.is_connected(_on_card_unhovered):
		card.unhovered.disconnect(_on_card_unhovered)
	if card.hovered.is_connected(_on_card_hovered):
		card.hovered.disconnect(_on_card_hovered)
	cards.remove_at(card_index)
	if arrange:
		_arrange_cards(reposition_duration)
	return card

func clear_cards(arrange = true) -> Array[Card3D]:
	var cleared: Array[Card3D] = []
	while cards.size() > 0:
		cleared.push_back(remove_card(0, false))
	if arrange:
		_arrange_cards(reposition_duration)
	return cleared

func arrange_cards() -> void:
	_arrange_cards(reposition_duration)

func _position_bounds():
	if is_instance_valid(left_bounds):
		left_bounds.position.x = -(max_width / 2.0)
	if is_instance_valid(right_bounds):
		right_bounds.position.x = max_width / 2.0

func _arrange_cards(
	duration: float,
	unhovered_card: Card3D = null,
	anchor: Node3D = self,
	emit: bool = true
):
	if len(cards) == 0 or not is_inside_tree():
		return

	# ensure all cards are ready
	for card in cards:
		if not is_instance_valid(card) or not card.is_node_ready():
			call_deferred("_arrange_cards", duration, unhovered_card)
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
		var card_parent := card.get_parent_node_3d()
		var new_position := card_parent.to_local(anchor.to_global(new_offset))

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
		var new_basis: Basis = card_parent.global_transform.basis.inverse() * anchor.global_basis
		tween.parallel().tween_property(card, "rotation", new_basis.get_euler(), duration)
		
		if emit:
			tween.finished.connect(
				func ():
					card_added.emit(card)
			, CONNECT_ONE_SHOT)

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
