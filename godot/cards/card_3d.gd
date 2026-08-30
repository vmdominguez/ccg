@tool
class_name Card3D
extends Node3D

@onready var card_renderer := $CardRenderer as CardRenderer
@onready var card_glb := $Visuals/CardGLB as CardGLB

signal hovered(card: Card3D)
signal unhovered(card: Card3D)

@export var card_data: CardData:
	set(value):
		card_data = value
		if is_node_ready() and is_instance_valid(card_renderer):
			card_renderer.card_data = card_data

@export var badge_bindings: Array[BadgeBinding3D]:
	set(value):
		badge_bindings = value
		if is_node_ready():
			card_renderer.badge_bindings = BadgeBinding3D.to_base_array(value, self, card_renderer)

func _ready():
	if is_instance_valid(card_renderer):
		card_renderer.badge_bindings = BadgeBinding3D.to_base_array(badge_bindings, self, card_renderer)
		card_renderer.card_data = card_data
	# since we're using a PackedScene based on the glb for the card body,
	# we need to manually set the surface material override for the front
	var material := ShaderMaterial.new()
	material.shader = load("res://shaders/cel.gdshader")
	material.set_shader_parameter("albedo_texture", $CardRenderer/FaceViewport.get_texture())
	card_glb.body.set_surface_override_material(0, material)
	# set the shape of the interaction shape based on the mesh
	$Interaction/CollisionShape3D.shape.size = get_aabb().size
	# do the same for the badge viewport
	for binding in badge_bindings:
		var badge_mesh := get_node(binding.badge_mesh) as MeshInstance3D
		var badge_material := badge_mesh.get_surface_override_material(0) as ShaderMaterial
		var badge_ui := get_node(binding.badge_ui)
		var badge_viewport := badge_ui.get_parent() as SubViewport
		badge_material.set_shader_parameter("albedo_texture", badge_viewport.get_texture())

func get_aabb() -> AABB:
	return card_glb.get_aabb()


func _on_interaction_mouse_entered() -> void:
	hovered.emit(self)


func _on_interaction_mouse_exited() -> void:
	unhovered.emit(self)
