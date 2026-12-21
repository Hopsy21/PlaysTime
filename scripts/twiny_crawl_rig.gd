class_name TwinyCrawlRig
extends CharacterBody3D
## Zmrzačený Twiny – plazení: pravá ruka se natáhne, zatne a přitáhne tělo,
## pahýl levé ruky cuká, levá noha se vleče, hlavy se škubou.
var model: Node3D
var body: Node3D
var arm_sh: Node3D
var arm_el: Node3D
var stump: Node3D
var leg: Node3D
var head: Node3D
var t := 0.0
var move_k := 0.0     # 0 = stojí, 1 = plná rychlost
var stunned := 0.0
var pull := 0.0       # 0..1 fáze tahu – pro posun těla zvenku

func _init() -> void:
	collision_layer = 4; collision_mask = 1
	var cs := CollisionShape3D.new(); var bx := BoxShape3D.new(); bx.size = Vector3(0.7, 0.9, 1.6)
	cs.shape = bx; cs.position = Vector3(0, 0.45, 0); add_child(cs)
	body = Node3D.new(); add_child(body)
	model = load("res://assets/models/Twiny_Crawl_OneLeg.glb").instantiate()
	body.add_child(model); model.scale = Vector3.ONE * 0.62
	_rig()
	# posadit na zem: nejnižší bod modelu = 0
	var lo := INF
	for m in model.find_children("*", "MeshInstance3D", true, false):
		var tr := model.transform * _rel(m); var ab: AABB = m.get_aabb()
		for i in 8: lo = minf(lo, (tr * ab.get_endpoint(i)).y)
	if OS.has_environment("CRW"): print("CRAWL lo=", lo)
	model.position.y -= lo

func _part(prefix: String) -> MeshInstance3D:
	for n in model.find_children("*", "MeshInstance3D", true, false):
		if String(n.name).begins_with(prefix): return n
	return null

func _rel(n: Node3D) -> Transform3D:
	var tr := Transform3D.IDENTITY; var c: Node = n
	while c != model and c != null:
		tr = (c as Node3D).transform * tr; c = c.get_parent()
	return tr

func _pivot(parent: Node3D, pos: Vector3, prefixes: Array) -> Node3D:
	var pv := Node3D.new(); parent.add_child(pv)
	pv.position = _rel(parent).affine_inverse() * pos if parent != model else pos
	for p in prefixes:
		for n in model.find_children("*", "MeshInstance3D", true, false):
			if not String(n.name).begins_with(p) or n.get_parent() == pv: continue
			var mt := _rel(n); var pt := _rel(pv)
			n.get_parent().remove_child(n); pv.add_child(n); n.transform = pt.affine_inverse() * mt
	return pv

func _rig() -> void:
	arm_sh = _pivot(model, Vector3(0.2, 1.47, 0.75), ["upper_arm_R"])
	arm_el = _pivot(arm_sh, Vector3(0.24, 0.85, 0.85), ["forearm_R", "wrist_R", "hand_R"])
	stump = _pivot(model, Vector3(-0.2, 1.47, 0.75), ["upper_arm_L"])
	leg = _pivot(model, Vector3(-0.1, 1.4, 0.0), ["thigh_L", "shin_L", "foot_L", "dirt_splat_2", "dirt_splat_5", "dirt_splat_6", "dirt_splat_9", "dirt_splat_13", "dirt_splat_7"])
	head = _pivot(model, Vector3(0, 1.5, 0.75), ["head_L", "head_R", "neck"])

func _process(dt: float) -> void:
	t += dt
	var k := minf(dt * 12.0, 1.0)
	if stunned > 0.0:
		stunned -= dt
		# bolest: zmítání, hlavy dozadu, ruka se stáhne
		arm_sh.rotation.x = lerpf(arm_sh.rotation.x, 0.6 + sin(t * 30.0) * 0.15, k)
		arm_el.rotation.x = lerpf(arm_el.rotation.x, -0.5, k)
		head.rotation.x = lerpf(head.rotation.x, 0.5 + sin(t * 25.0) * 0.1, k)
		head.rotation.z = sin(t * 22.0) * 0.25
		stump.rotation.x = sin(t * 28.0) * 0.5
		body.rotation.z = sin(t * 26.0) * 0.12
		pull = 0.0
		return
	var ph := fmod(t * (1.1 + move_k * 0.9), 1.0)     # cyklus plazení
	# 0..0.45 natahuje ruku dopředu, 0.45..1 zatne a přitahuje tělo
	var reach := smoothstep(0.0, 0.45, ph) if ph < 0.45 else 1.0 - smoothstep(0.45, 1.0, ph)
	pull = (1.0 - absf(ph - 0.72) / 0.28) if ph > 0.45 else 0.0
	pull = clampf(pull, 0.0, 1.0)
	arm_sh.rotation.x = lerpf(arm_sh.rotation.x, lerpf(0.35, -1.1, reach), k)
	arm_el.rotation.x = lerpf(arm_el.rotation.x, lerpf(-0.6, 0.4, reach), k)
	arm_sh.rotation.z = lerpf(arm_sh.rotation.z, -0.15 * reach, k)
	# pahýl cuká
	stump.rotation.x = lerpf(stump.rotation.x, -0.4 + sin(t * 9.0) * 0.35 + reach * 0.3, k)
	stump.rotation.z = sin(t * 13.0) * 0.12
	# noha se vleče a kope
	leg.rotation.x = lerpf(leg.rotation.x, sin(ph * TAU) * 0.12 - pull * 0.15, k)
	leg.rotation.y = sin(t * 3.0) * 0.08
	# tělo: zvedne se při natažení, lurch při tahu, kroucení na stranu bez ruky
	body.position.y = lerpf(body.position.y, reach * 0.07, k)
	body.position.z = lerpf(body.position.z, pull * 0.08, k)
	body.rotation.z = lerpf(body.rotation.z, 0.1 * reach - 0.05, k)
	body.rotation.x = lerpf(body.rotation.x, -0.06 * reach, k)
	# hlavy – každá jinak, občas škubnutí
	var twitch := 0.3 if fmod(t, 2.7) < 0.08 else 0.0
	head.rotation.x = lerpf(head.rotation.x, -0.2 + sin(t * 2.3) * 0.08, k)
	head.rotation.z = lerpf(head.rotation.z, sin(t * 1.7) * 0.15 + twitch, k)
	head.rotation.y = lerpf(head.rotation.y, sin(t * 1.1) * 0.2, k)

func _ready() -> void:
	if not OS.has_environment("CRW"): return
	await get_tree().create_timer(1.0).timeout
	for m in model.find_children("*", "MeshInstance3D", true, false):
		var ab: AABB = m.global_transform * m.get_aabb()
		print("PART ", m.name, " ", ab.position.snapped(Vector3.ONE*0.01), " ", ab.end.snapped(Vector3.ONE*0.01), " vis=", m.is_visible_in_tree())
