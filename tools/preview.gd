extends Node3D
# godot --path . res://tools/preview.tscn -- --model=res://... --shot=out.png
func _ready() -> void:
	var model := ""; var shot := ""
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--model="): model = a.substr(8)
		if a.begins_with("--shot="): shot = a.substr(7)
	var env := WorldEnvironment.new(); var e := Environment.new(); e.background_mode = Environment.BG_COLOR; e.background_color = Color("#20222a")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR; e.ambient_light_color = Color(0.6, 0.6, 0.65); env.environment = e; add_child(env)
	var sun := DirectionalLight3D.new(); sun.rotation_degrees = Vector3(-35, 30, 0); add_child(sun)
	var vp := 0
	for ang in [0.0, 0.6, -0.6]:
		pass
	var m: Node3D = load(model).instantiate(); add_child(m)
	var cam := Camera3D.new(); add_child(cam); cam.position = Vector3(0.0, 2.3, 2.2); cam.look_at(Vector3(0, 1.9, 0)); cam.make_current()
	await get_tree().create_timer(0.5).timeout
	var img1 := get_viewport().get_texture().get_image()
	cam.position = Vector3(0.25, 1.85, 1.0); cam.look_at(Vector3(0.1, 1.82, 0)); await get_tree().process_frame; await get_tree().process_frame
	var img2 := get_viewport().get_texture().get_image()
	var out := Image.create(img1.get_width() * 2, img1.get_height(), false, img1.get_format())
	out.blit_rect(img1, Rect2i(Vector2i.ZERO, img1.get_size()), Vector2i.ZERO); out.blit_rect(img2, Rect2i(Vector2i.ZERO, img2.get_size()), Vector2i(img1.get_width(), 0))
	out.save_png(shot); get_tree().quit()
