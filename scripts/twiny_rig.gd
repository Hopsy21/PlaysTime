class_name TwinyRig
extends CharacterBody3D
## Twiny – procedurální rig z dílů modelu Twiny_Classic.glb
## pózy: idle / wave / walk ; chůze po bodech s kolizí (move_and_slide)
var model: Node3D
var head: Node3D
var sh := {}     # side -> [shoulder pivot, elbow pivot]
var hip := {}    # side -> [hip pivot, knee pivot]
var pose := "idle"
var t := 0.0
var path: Array = []
var speed := 1.7
var done_walking := false
var walk_t := 0.0
var walk_phase := 0.0
var last_pos := Vector3.ZERO
signal arrived

func _init() -> void:
	collision_layer = 4; collision_mask = 1
	var cs := CollisionShape3D.new(); var cap := CapsuleShape3D.new(); cap.radius = 0.32; cap.height = 1.9
	cs.shape = cap; cs.position.y = 0.95; add_child(cs)
	model = load("res://assets/models/Twiny_Classic.glb").instantiate()
	add_child(model); model.rotation.y = PI; model.scale = Vector3.ONE * 0.62   # model kouká na +Z → dopředu (-Z)
	_rig()

func _part(prefix: String) -> MeshInstance3D:
	for n in model.find_children("*", "MeshInstance3D", true, false):
		if String(n.name).begins_with(prefix): return n
	return null

func _rel(n: Node3D) -> Transform3D:   # transform vůči kořeni modelu
	var tr := Transform3D.IDENTITY; var c: Node = n
	while c != model and c != null:
		tr = (c as Node3D).transform * tr; c = c.get_parent()
	return tr

func _attach(pv: Node3D, prefix: String) -> void:
	var m := _part(prefix)
	if m == null: return
	var mt := _rel(m); var pt := _rel(pv)
	m.get_parent().remove_child(m); pv.add_child(m); m.transform = pt.affine_inverse() * mt

func _pivot(parent: Node3D, pos: Vector3, prefixes: Array) -> Node3D:
	var pv := Node3D.new(); parent.add_child(pv)
	pv.position = _rel(parent).affine_inverse() * pos if parent != model else pos
	for p in prefixes: _attach(pv, p)
	return pv

func _rig() -> void:
	for side: float in [-1.0, 1.0]:
		var s := "L" if side < 0 else "R"
		var shp := _pivot(model, Vector3(side * 0.15, 2.6, 0), ["upper_arm_" + s])
		var elb := _pivot(shp, Vector3(side * 0.79, 2.6, 0), ["forearm_" + s, "wrist_" + s, "hand_" + s])
		sh[side] = [shp, elb]
		var hp := _pivot(model, Vector3(side * 0.095, 1.92, 0), ["thigh_" + s])
		var kn := _pivot(hp, Vector3(side * 0.095, 1.03, 0), ["shin_" + s, "foot_" + s])
		hip[side] = [hp, kn]
	head = _pivot(model, Vector3(0, 2.74, 0), ["head_L", "head_R", "neck"])

func walk_to(points: Array) -> void:
	path = points.duplicate(); pose = "walk"; done_walking = false

func _physics_process(dt: float) -> void:
	t += dt
	if pose == "walk":
		if path.is_empty():
			pose = "idle"; velocity = Vector3.ZERO; arrived.emit()
		else:
			walk_t += dt
			if walk_t > 20.0: path.clear(); return   # pojistka: zaseknutí
			var tgt: Vector3 = path[0]; var d := tgt - global_position; d.y = 0
			if d.length() < 0.35: path.pop_front()
			else:
				var dir := d.normalized()
				velocity.x = dir.x * speed; velocity.z = dir.z * speed
				rotation.y = lerp_angle(rotation.y, atan2(-dir.x, -dir.z), minf(dt * 6.0, 1.0))
	else:
		velocity.x = 0; velocity.z = 0
	velocity.y = 0.0 if is_on_floor() else velocity.y - 14.0 * dt
	move_and_slide()
	if OS.has_environment("TWDBG") and int(t*2) != int((t-dt)*2): print("TW ", pose, " ", global_position.snapped(Vector3.ONE*0.1))
	_animate(dt)

func _animate(dt: float) -> void:
	var k := minf(dt * 10.0, 1.0)
	var down := 1.35   # paže dolů z T-pózy
	for side: float in [-1.0, 1.0]:
		var shp: Node3D = sh[side][0]; var elb: Node3D = sh[side][1]
		var hp: Node3D = hip[side][0]; var kn: Node3D = hip[side][1]
		var az: float = -side * down; var ax := 0.0; var ez := 0.0; var hx := 0.0; var kx := 0.0
		match pose:
			"idle":
				az += side * sin(t * 1.6) * 0.04; ax = sin(t * 1.6 + side) * 0.05
			"wave":
				if side > 0:
					az = side * 1.25; ez = side * (0.6 + sin(t * 9.0) * 0.45)
				else: az += side * sin(t * 1.6) * 0.04
			"walk":
				var ph: float = walk_phase
				hx = sin(ph) * 0.55 * side; kx = maxf(0.0, -sin(ph) * side) * 0.9
				ax = -sin(ph) * 0.45 * side; ez = -side * 0.25
		shp.rotation.z = lerpf(shp.rotation.z, az, k); shp.rotation.x = lerpf(shp.rotation.x, ax, k)
		elb.rotation.z = lerpf(elb.rotation.z, ez, k)
		hp.rotation.x = lerpf(hp.rotation.x, hx, k); kn.rotation.x = lerpf(kn.rotation.x, kx, k)
	# kroky podle uražené vzdálenosti – nohy neskluzují po zemi
	var moved := (global_position - last_pos).length() if last_pos != Vector3.ZERO else 0.0
	last_pos = global_position
	if pose == "walk": walk_phase += moved * 3.4
	var bob: float = absf(cos(walk_phase)) * 0.045 if pose == "walk" else sin(t * 1.6) * 0.012
	model.position.y = lerpf(model.position.y, bob, k)
	# náklon dopředu + houpání při chůzi, dýchání v idle
	model.rotation.x = lerpf(model.rotation.x, 0.07 if pose == "walk" else sin(t * 1.6) * 0.015, k)
	model.rotation.z = lerpf(model.rotation.z, sin(walk_phase) * 0.04 if pose == "walk" else sin(t * 0.8) * 0.02, k)
	head.rotation.z = lerpf(head.rotation.z, sin(t * 0.9) * 0.08 + (0.15 if pose == "wave" else 0.0), k)
	head.rotation.x = lerpf(head.rotation.x, sin(t * 1.3) * 0.04, k)
