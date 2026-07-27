@tool
extends Node3D

signal card_definition_changed(definition: CardDefinition)
signal hovered(card: Node3D)
signal unhovered(card: Node3D)

@export var definition: CardDefinition:
	set(value):
		definition = value
		if is_node_ready():
			card_definition_changed.emit(definition)

func _ready():
	card_definition_changed.emit(definition)
	# set the shape of the interaction shape based on the mesh
	$Interaction/CollisionShape3D.shape.size = get_aabb().size

func get_aabb() -> AABB:
	var mesh := $Visuals/CardMesh as MeshInstance3D
	return mesh.get_aabb() * mesh.transform


func _on_interaction_mouse_entered() -> void:
	hovered.emit(self)


func _on_interaction_mouse_exited() -> void:
	unhovered.emit(self)
