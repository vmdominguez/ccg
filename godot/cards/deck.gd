@tool
extends Node3D

@onready var multimesh: MultiMesh = $MultiMeshInstance3D.multimesh

@export var card_count := 50:
	set(value):
		if is_instance_valid(multimesh):
			if value <= multimesh.instance_count:
				card_count = value
				multimesh.visible_instance_count = value
			else:
				push_warning("Card Count cannot be greater than initial value.")
				return
		else:
			card_count = value

var card_mesh_scene := preload("res://art/glb/card.glb")

func _ready():
	var card: CardGLB = card_mesh_scene.instantiate()
	multimesh.mesh = card.mesh

	multimesh.instance_count = card_count

	var aabb := multimesh.mesh.get_aabb()
	var thickness := aabb.size.y

	var current_offset := Vector3.ZERO

	for i in multimesh.instance_count:
		# rotate the card 180 degrees about the x axis so it's face-down
		var transform_basis := Basis(Vector3.RIGHT, PI)

		# tiny random rotations, increasing slightly toward the top
		var stack_factor := float(i) / float(card_count - 1)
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

		multimesh.set_instance_transform(i, Transform3D(transform_basis, origin))

func get_aabb() -> AABB:
	return multimesh.mesh.get_aabb() * $MultiMeshInstance3D.transform
