class_name Visuals
extends RefCounted
## Levné vizuální vylepšení materiálů z GLB bez změny assetů a gameplaye.
## StandardMaterial3D z importu bývají ploché: kov je moc tmavý, textury se
## v dálce rozmazávají a postavy splývají s pozadím. Tady se materiály
## jednorázově zduplikují (cache podle zdroje, ať nevznikají stovky kopií)
## a doladí: anizotropní filtrování, rozumná drsnost/kovovost, jemný rim
## (fresnel) na postavách a zbraních a emissive na svítících dílech.
## Žádný nový shader ani světlo navíc – FPS na MEDIUM se nemění.

static func polish(root: Node, rim_amount: float, quality: int) -> void:
	if root == null:
		return
	var cache := {}
	for n in root.find_children("*", "MeshInstance3D", true, false):
		var mi := n as MeshInstance3D
		if mi.mesh == null:
			continue
		for surf in mi.mesh.get_surface_count():
			var src: Material = mi.get_active_material(surf)
			if src is StandardMaterial3D:
				mi.set_surface_override_material(surf, _polished(src as StandardMaterial3D, String(mi.name), rim_amount, quality, cache))

static func _polished(src: StandardMaterial3D, node_name: String, rim_amount: float, quality: int, cache: Dictionary) -> StandardMaterial3D:
	var key := str(src.get_instance_id()) + "|" + str(rim_amount) + "|" + str(quality)
	# Svítící díly se řeší podle jména uzlu, ty nesmí sdílet cache s nesvítícími.
	var glow := _is_glow(node_name, src)
	if glow:
		key += "|glow"
	if cache.has(key):
		return cache[key]
	var m := src.duplicate() as StandardMaterial3D
	# Textury: mipmapy vždy, anizotropie až od MEDIUM (v dálce ostřejší podlahy/koleje).
	m.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC if quality >= 1 \
		else BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS
	# Ploché GLB materiály: kov bez odrazů prostředí vypadá černě, proto
	# kovovost krotíme a přidáme trochu specularu jako plastová hračka.
	m.metallic = minf(m.metallic, 0.55)
	m.roughness = clampf(m.roughness, 0.32, 0.92)
	m.metallic_specular = 0.45
	# Jemný rim/fresnel – postava i zbraň se oddělí od tmavého pozadí.
	if rim_amount > 0.0:
		m.rim_enabled = true
		m.rim = rim_amount
		m.rim_tint = 0.65
	if glow:
		var c := m.albedo_color
		if m.emission_enabled and m.emission != Color.BLACK:
			c = m.emission
		m.emission_enabled = true
		m.emission = c
		m.emission_energy_multiplier = maxf(m.emission_energy_multiplier, 1.6)
	cache[key] = m
	return m

static func _is_glow(node_name: String, src: StandardMaterial3D) -> bool:
	var mat := src.resource_name.to_lower()
	if mat.begins_with("glow") or mat.contains("lamp") or mat.contains("bulb") or mat.contains("neon"):
		return true
	var n := node_name.to_lower()
	return n.contains("bulb") or n.contains("lamp_glass") or n.contains("lantern_glass") \
		or n.contains("sign_glow") or n.contains("eye_glow") or n.contains("flame")

## Prostředí kapitoly: filmový tón, barevná korekce a mlha s hloubkou.
## Glow (bloom) jen na HIGH – na MEDIUM by stál FPS jako dřív v menu.
static func chapter_environment(brightness: float, quality: int) -> Environment:
	var e := Environment.new()
	e.background_mode = Environment.BG_COLOR
	e.background_color = Color("#05060a")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color("#46507a")
	e.ambient_light_energy = 0.16
	e.reflected_light_source = Environment.REFLECTION_SOURCE_DISABLED
	e.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	e.tonemap_exposure = 1.12
	e.tonemap_white = 0.92
	e.fog_enabled = true
	e.fog_light_color = Color("#0d0f1a")
	e.fog_light_energy = 0.7
	e.fog_density = 0.016
	e.fog_depth_begin = 9.0
	e.fog_depth_end = 58.0
	e.fog_sky_affect = 0.4
	e.adjustment_enabled = true
	e.adjustment_brightness = brightness
	e.adjustment_contrast = 1.07
	e.adjustment_saturation = 1.12
	if quality >= 2:
		e.glow_enabled = true
		e.glow_intensity = 0.55
		e.glow_strength = 0.9
		e.glow_bloom = 0.08
		e.glow_hdr_threshold = 0.85
	return e

## VHS materiál s kvalitou podle nastavení (HIGH přidá barevné krvácení).
static func vhs_material(strength: float, quality: int) -> ShaderMaterial:
	var m := ShaderMaterial.new()
	m.shader = preload("res://shaders/vhs.gdshader")
	m.set_shader_parameter("strength", strength)
	m.set_shader_parameter("glitch", 0.0)
	m.set_shader_parameter("quality", clampi(quality, 0, 2))
	return m
