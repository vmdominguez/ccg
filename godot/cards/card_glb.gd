@tool
class_name CardGLB
extends Node3D

@onready var body: MeshInstance3D = $body

var mesh: Mesh:
	get:
		# using get_node here instead of the body var as this needs to be
		# available even outside of a scene tree
		return get_node("body").mesh

func get_aabb() -> AABB:
	return body.get_aabb()
