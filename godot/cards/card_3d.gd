@tool
class_name Card3D
extends Node3D

@onready var card_renderer := $CardRenderer
@onready var card_glb := $Visuals/CardGLB as CardGLB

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
	# since we're using a PackedScene based on the glb for the card body,
	# we need to manually set the surface material override for the front
	var material := ShaderMaterial.new()
	material.shader = load("res://shaders/cel.gdshader")
	material.set_shader_parameter("albedo_texture", $CardRenderer/FaceViewport.get_texture())
	card_glb.body.set_surface_override_material(0, material)
	# set the shape of the interaction shape based on the mesh
	$Interaction/CollisionShape3D.shape.size = get_aabb().size

func get_aabb() -> AABB:
	return card_glb.get_aabb()


func _on_interaction_mouse_entered() -> void:
	hovered.emit(self)


func _on_interaction_mouse_exited() -> void:
	unhovered.emit(self)
