extends Node3D
## Chapter 3: rozpadlý vlak z Chapter3_TrainPhysics.glb.
## Díly PhysicsPart_* se při načtení obalí do RigidBody3D (zmrazené),
## po triggeru nehody (crash()) se uvolní a fyzikálně spadnou/rozpadnou se.
## Použití: instance GLB jako dítě tohoto uzlu, pak zavolat crash().

@export var crash_impulse := 2.2
@export var part_mass_scale := 1.0
var _bodies: Array[RigidBody3D] = []
var _crashed := false

func _ready() -> void:
	_wrap_parts(self)

func _wrap_parts(node: Node) -> void:
	for child in node.get_children():
		if child is MeshInstance3D and child.name.begins_with("PhysicsPart_"):
			_make_body(child)
		else:
			_wrap_parts(child)

func _make_body(mesh: MeshInstance3D) -> void:
	var body := RigidBody3D.new()
	body.name = mesh.name + "_Body"
	body.freeze = true
	body.freeze_mode = RigidBody3D.FREEZE_MODE_STATIC
	var aabb := mesh.get_aabb()
	var volume := maxf(aabb.size.x * aabb.size.y * aabb.size.z, 0.05)
	body.mass = clampf(volume * 8.0 * part_mass_scale, 0.5, 4000.0)
	var shape := CollisionShape3D.new()
	var box := BoxShape3D.new()
	box.size = aabb.size
	shape.shape = box
	shape.position = aabb.get_center()
	var parent := mesh.get_parent()
	var xf := mesh.transform
	parent.remove_child(mesh)
	body.transform = xf
	mesh.transform = Transform3D.IDENTITY
	body.add_child(mesh)
	body.add_child(shape)
	parent.add_child(body)
	_bodies.append(body)

## Uvolní všechny díly – vlak se rozpadne. Volat při nehodě / vstupu do kapitoly.
func crash(direction := Vector3(0, 0, 1)) -> void:
	if _crashed:
		return
	_crashed = true
	for body in _bodies:
		body.freeze = false
		var kick := direction * crash_impulse * randf_range(0.4, 1.0)
		kick.y = randf_range(0.2, 1.0)
		body.apply_central_impulse(kick * body.mass * 0.12)
		body.apply_torque_impulse(Vector3(randf_range(-1, 1), randf_range(-1, 1), randf_range(-1, 1)) * body.mass * 0.05)
