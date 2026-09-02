@tool
class_name Deck3D
extends Node3D

var multimesh: MultiMesh:
	get:
		var mmi3d = get_node_or_null("MultiMeshInstance3D")
		if mmi3d:
			return mmi3d.multimesh
		else:
			return null

@export var max_card_count := 50: ## Number of cards to render.
	set(value):
		var prev_value = max_card_count
		max_card_count = value

		if value != prev_value:
			if value < card_count:
				card_count = value
			_reset()

@export var card_count := 50: ## Number of visible cards.
	set(value):
		if value > max_card_count:
			push_warning("Card Count cannot be greater than Max Card Count.")
			return
		
		card_count = value
		if multimesh:
			multimesh.visible_instance_count = value

var card_mesh_scene := preload("res://art/glb/card.glb")

func _ready():
	_reset()

func _reset() -> void:
	# remove existing MultiMeshInstance3D
	if get_node_or_null("MultiMeshInstance3D"):
		$MultiMeshInstance3D.free()
	
	# create new MultiMeshInstance3D
	var mmi3d = MultiMeshInstance3D.new()
	mmi3d.name = "MultiMeshInstance3D"
	mmi3d.owner = null
	mmi3d.multimesh = MultiMesh.new()
	mmi3d.multimesh.transform_format = MultiMesh.TRANSFORM_3D
	
	var card: CardGLB = card_mesh_scene.instantiate()
	mmi3d.multimesh.mesh = card.mesh

	mmi3d.multimesh.instance_count = max_card_count
	mmi3d.multimesh.visible_instance_count = card_count

	var aabb: AABB = mmi3d.multimesh.mesh.get_aabb()
	var thickness := aabb.size.y

	var current_offset := Vector3.ZERO

	for i in mmi3d.multimesh.instance_count:
		# rotate the card 180 degrees about the x axis so it's face-down
		var transform_basis := Basis(Vector3.RIGHT, PI)

		# tiny random rotations, increasing slightly toward the top
		var stack_factor := float(i) / float(mmi3d.multimesh.instance_count - 1)
		var rotation_amount := lerpf(0.002, 0.02, stack_factor)

		# tiny random rotations
		transform_basis = transform_basis.rotated(
			Vector3.UP,
			randf_range(-rotation_amount, rotation_amount),
		)

		# randomly shift the stack's x and z coordinates based on the previous card
		current_offset += Vector3(
			randf_range(-0.00005, 0.00005),
			0,
			randf_range(-0.00005, 0.00005)
		)

		var origin := Vector3(
			current_offset.x,
			# move each card up the y axis the thickness of the card
			i * thickness,
			current_offset.z,
		)

		mmi3d.multimesh.set_instance_transform(i, Transform3D(transform_basis, origin))

	add_child(mmi3d)

func get_aabb() -> AABB:
	return multimesh.mesh.get_aabb() * $MultiMeshInstance3D.transform
