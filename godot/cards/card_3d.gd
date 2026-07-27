@tool
class_name Card3D
extends Node3D

@onready var card_renderer := $CardRenderer

signal hovered(card: Card3D)
signal unhovered(card: Card3D)

@export var definition: CardDefinition:
	set(value):
		definition = value
		if is_instance_valid(card_renderer):
			card_renderer.card_definition = definition

func _ready():
	if is_instance_valid(card_renderer):
		card_renderer.card_definition = definition
	# set the shape of the interaction shape based on the mesh
	$Interaction/CollisionShape3D.shape.size = get_aabb().size

func get_aabb() -> AABB:
	var mesh := $Visuals/CardMesh as MeshInstance3D
	return mesh.get_aabb() * mesh.transform


func _on_interaction_mouse_entered() -> void:
	hovered.emit(self)


func _on_interaction_mouse_exited() -> void:
	unhovered.emit(self)
