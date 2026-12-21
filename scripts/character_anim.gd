class_name CharacterAnim
extends RefCounted
## Sdílené procedurální animace postav (GLB nemají kosterní animace).
## Levné: jen transformace + transparency meshe, žádná nová světla.
## vanish()  – glitch/VHS zmizení: blikání, trhání do stran, zmenšení do tmy
## appear()  – obráceně: postava se „naladí" jako VHS signál
## lunge()   – jumpscare přískok s třesem
## is_looked_at() – dívá se hráč na postavu? (zmizení při pohledu jinam)

static func _meshes(node: Node) -> Array:
	return node.find_children("*", "MeshInstance3D", true, false)

static func _set_transparency(node: Node, v: float) -> void:
	for m in _meshes(node):
		(m as GeometryInstance3D).transparency = v

## Zmizení postavy. on_done se zavolá po skončení (skrytí/odpojení řeší volající).
static func vanish(node: Node3D, dur := 0.7, on_done := Callable()) -> void:
	if not is_instance_valid(node) or not node.is_inside_tree():
		if on_done.is_valid(): on_done.call()
		return
	var base_pos := node.position
	var base_scale := node.scale
	var tw := node.create_tween()
	var steps := 9
	for i in steps:
		var k := float(i + 1) / steps
		tw.tween_callback(func():
			if not is_instance_valid(node): return
			# trhání do stran + blikání viditelnosti jako rozbitý VHS signál
			node.position = base_pos + Vector3(randf_range(-0.09, 0.09) * k, randf_range(-0.03, 0.03), randf_range(-0.09, 0.09) * k)
			node.visible = randf() > k * 0.55
			node.scale = base_scale * Vector3(1.0 + sin(k * 22.0) * 0.05, 1.0 - k * 0.35, 1.0)
			_set_transparency(node, k * 0.92))
		tw.tween_interval(dur / steps)
	tw.tween_callback(func():
		if is_instance_valid(node):
			node.visible = false
			node.position = base_pos
			node.scale = base_scale
			_set_transparency(node, 0.0)
		if on_done.is_valid(): on_done.call())

## Objevení postavy – VHS „naladění": blikne, srovná se, zviditelní.
static func appear(node: Node3D, dur := 0.55) -> void:
	if not is_instance_valid(node) or not node.is_inside_tree(): return
	var base_pos := node.position
	var base_scale := node.scale
	node.visible = true
	_set_transparency(node, 0.92)
	var tw := node.create_tween()
	var steps := 8
	for i in steps:
		var k := float(i + 1) / steps
		tw.tween_callback(func():
			if not is_instance_valid(node): return
			node.position = base_pos + Vector3(randf_range(-0.07, 0.07) * (1.0 - k), 0, randf_range(-0.07, 0.07) * (1.0 - k))
			node.visible = randf() > (1.0 - k) * 0.5
			node.scale = base_scale * Vector3(1.0 + sin(k * 18.0) * 0.04 * (1.0 - k), 0.75 + k * 0.25, 1.0)
			_set_transparency(node, (1.0 - k) * 0.92))
		tw.tween_interval(dur / steps)
	tw.tween_callback(func():
		if is_instance_valid(node):
			node.visible = true
			node.position = base_pos
			node.scale = base_scale
			_set_transparency(node, 0.0))

## Jumpscare přískok: rychlý skok k cíli + třes na místě.
static func lunge(node: Node3D, to: Vector3, dur := 0.16) -> void:
	if not is_instance_valid(node) or not node.is_inside_tree(): return
	var tw := node.create_tween()
	tw.tween_property(node, "global_position", to, dur).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
	for i in 10:
		tw.tween_callback(func():
			if is_instance_valid(node):
				node.rotation.z = randf_range(-0.09, 0.09)
				node.position.y += randf_range(-0.03, 0.03))
		tw.tween_interval(0.06)

## Dívá se kamera na postavu? Pro horror zmizení „když se nedíváš".
static func is_looked_at(cam: Camera3D, node: Node3D, fov_dot := 0.55) -> bool:
	if cam == null or not is_instance_valid(node): return false
	var to := node.global_position + Vector3(0, 1.2, 0) - cam.global_position
	if to.length() < 0.5: return true
	return (-cam.global_transform.basis.z).dot(to.normalized()) > fov_dot

## Jemné idle houpání celého modelu (pro postavy bez vlastního rigu:
## Hopsy / Robo Dog / Prototype v menu, roleplay a Chapter 3).
## Vrací Dictionary se stavem, update_idle() volej každý frame.
static func idle_state(node: Node3D, phase := 0.0) -> Dictionary:
	return {"node": node, "base_y": node.position.y, "base_rot_y": node.rotation.y,
		"t": phase, "twitch_t": randf_range(2.0, 5.0), "twitch": 0.0}

static func update_idle(st: Dictionary, dt: float, breathe := 1.0) -> void:
	var node: Node3D = st.node
	if not is_instance_valid(node) or not node.visible: return
	st.t += dt
	var t: float = st.t
	# dýchání + houpání ze strany na stranu
	node.position.y = st.base_y + sin(t * 1.7) * 0.02 * breathe
	node.rotation.z = sin(t * 0.9) * 0.025
	node.rotation.y = st.base_rot_y + sin(t * 0.45) * 0.08
	# občasné creepy cuknutí
	st.twitch_t -= dt
	if st.twitch_t <= 0.0:
		st.twitch_t = randf_range(2.5, 6.0)
		st.twitch = randf_range(-0.22, 0.22)
	st.twitch = lerpf(st.twitch, 0.0, minf(dt * 6.0, 1.0))
	node.rotation.y += st.twitch
