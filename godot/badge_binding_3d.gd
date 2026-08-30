class_name BadgeBinding3D
extends BadgeBinding

@export var badge_mesh: NodePath

static func to_base_array(arr: Array[BadgeBinding3D], from: Node, to: Node) -> Array[BadgeBinding]:
	var result: Array[BadgeBinding] = []
	for binding in arr:
		var badge := from.get_node(binding.badge_ui)
		var relative_path := to.get_path_to(badge)
		var relative_binding := BadgeBinding.new()
		relative_binding.badge_ui = relative_path
		relative_binding.property = binding.property
		result.append(relative_binding)
	return result
