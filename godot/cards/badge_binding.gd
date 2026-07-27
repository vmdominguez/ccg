extends Resource
class_name BadgeBinding

@export var badge: NodePath
@export var property: String

static func create(b: NodePath, p: String) -> BadgeBinding:
	var binding = BadgeBinding.new()
	binding.badge = b
	binding.property = p
	return binding
