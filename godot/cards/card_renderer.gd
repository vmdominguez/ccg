@tool
extends Node

@export var face: Control:
	set(value):
		face = value
		_update_card_controls()

@export var badge_bindings: Array[BadgeBinding]:
	set(value):
		badge_bindings = value
		_update_card_controls()

@export var card_definition: CardDefinition:
	set(value):
		card_definition = value
		_update_card_controls()

func _ready() -> void:
	_update_card_controls()
	
	_update_preview()

func _update_card_controls(
	definition: CardDefinition = card_definition,
	f: Control = face,
	bdgs: Array[BadgeBinding] = badge_bindings
):
	if not definition:
		return
	if f:
		f.card_definition = definition
	for binding in bdgs:
		var badge = get_node(binding.badge)
		badge.value = str(definition.get(binding.property))

# Preview #

@export_category("Preview")
@export var preview_enabled := true:
	set(value):
		preview_enabled = value
		_update_preview()

@export var preview_card_definition := preload("res://testdata/samurai_no_bushi.tres"):
	set(value):
		preview_card_definition = value
		_update_preview()

var _preview: Node

func _update_preview() -> void:
	if not Engine.is_editor_hint():
		return
	
	if not preview_enabled:
		if _preview:
			_preview.queue_free()
			_preview = null
		return
	
	if not _preview:
		_preview = Node.new()
		_preview.name = "Preview"
		_preview.owner = null
		add_child(_preview, false, Node.INTERNAL_MODE_FRONT)
		
		var preview_card_face := (preload("res://cards/card_face.tscn")
			.instantiate()
		)
		preview_card_face.name = "CardFace"
		_preview.add_child(preview_card_face)
		
		var preview_cost_badge := (preload("res://cards/card_badge.tscn")
			.instantiate()
		)
		preview_cost_badge.name = "CostBadge"
		_preview.add_child(preview_cost_badge)
	
	_update_card_controls(
		preview_card_definition,
		_preview.get_node("CardFace"),
		[
			BadgeBinding.create("Preview/CostBadge", "BaseCost")
		]
	)
