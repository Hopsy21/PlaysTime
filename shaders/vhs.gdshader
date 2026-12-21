shader_type canvas_item;
// VHS / analog efekt přes celou obrazovku.
// LOW/MEDIUM: 3 vzorky obrazovky (RGB split), HIGH: +2 vzorky na barevné krvácení.
// Vzhled je bohatší (tracking, head-switching šum dole, aperture grille,
// jemná soudková deformace CRT), ale počet vzorků na MEDIUM zůstává stejný
// jako dřív, aby FPS opravy z b58b8c4 zůstaly zachované.
uniform sampler2D screen_tex : hint_screen_texture, filter_linear_mipmap;
uniform float strength : hint_range(0.0, 2.0) = 0.4;
uniform float glitch : hint_range(0.0, 1.0) = 0.0;
uniform int quality : hint_range(0, 2) = 1; // 0 LOW, 1 MEDIUM, 2 HIGH

float rand(vec2 co) { vec3 p = fract(vec3(co.xyx) * 0.1031); p += dot(p, p.yzx + 33.33); return fract((p.x + p.y) * p.z); }

void fragment() {
	vec2 uv = SCREEN_UV;
	vec2 centered = uv - 0.5;
	float t = TIME;
	float s = strength;

	// Jemná soudková deformace jako stará CRT obrazovka (jen na okrajích).
	float r2 = dot(centered, centered);
	uv += centered * r2 * 0.055 * s;

	// Tracking pruh putující obrazovkou + vlnění řádků.
	float band_y = fract(t * 0.055);
	float band_dist = abs(uv.y - band_y);
	float band = smoothstep(0.045, 0.0, band_dist);
	float band_core = smoothstep(0.006, 0.0, band_dist);
	float line_noise = rand(vec2(floor(uv.y * 110.0), floor(t * 18.0)));
	float wob = sin(uv.y * 170.0 + t * 6.0) * 0.00055 * s;
	wob += band * (0.004 + line_noise * 0.006) * s;
	wob += (line_noise - 0.5) * 0.035 * glitch;
	// Občasný vodorovný trhanec celého řádku při glitchi.
	float tear = step(0.985, rand(vec2(floor(uv.y * 60.0), floor(t * 9.0))));
	wob += tear * 0.02 * glitch;
	uv.x += wob;

	// Head-switching šum u spodního okraje kazety.
	float head = smoothstep(0.965, 1.0, SCREEN_UV.y);
	uv.x += head * (rand(vec2(floor(uv.y * 240.0), floor(t * 24.0))) - 0.5) * 0.012 * s;

	// Rozjetí RGB – silnější směrem k okrajům (chromatická aberace CRT).
	float ca = (0.0011 + r2 * 0.0035) * s + 0.006 * glitch;
	vec3 col;
	col.r = texture(screen_tex, uv + vec2(ca, 0.0)).r;
	col.g = texture(screen_tex, uv).g;
	col.b = texture(screen_tex, uv - vec2(ca, 0.0)).b;

	if (quality >= 2) {
		// HIGH: barevné krvácení do stran + měkká fosforová záře.
		float bleed = 0.0022 * s + 0.004 * glitch;
		vec3 side = texture(screen_tex, uv + vec2(bleed, 0.0)).rgb
			+ texture(screen_tex, uv - vec2(bleed, 0.0)).rgb;
		col = mix(col, side * 0.5, 0.18 * s);
		col += col * col * 0.10 * s;
	}

	// Scanlines + jemná aperture grille (svislé RGB proužky).
	float scan = step(0.5, fract(SCREEN_UV.y / SCREEN_PIXEL_SIZE.y * 0.5));
	col *= 1.0 - 0.085 * s * scan;
	if (quality >= 1) {
		float grille = fract(SCREEN_UV.x / SCREEN_PIXEL_SIZE.x / 3.0);
		vec3 mask = vec3(
			0.94 + 0.06 * step(grille, 0.333),
			0.94 + 0.06 * step(0.333, grille) * step(grille, 0.666),
			0.94 + 0.06 * step(0.666, grille));
		col *= mix(vec3(1.0), mask, 0.55 * s);
	}

	// Šum: jemné zrno + hrubší v tracking pruhu a dole.
	float n = rand(SCREEN_UV * vec2(1.3, 0.7) + fract(t * 3.1));
	float n2 = rand(SCREEN_UV * vec2(4.0, 1.0) - fract(t * 7.7));
	col += (n - 0.5) * 0.055 * s;
	col += band * (n2 - 0.35) * 0.14 * s + band_core * 0.05 * s;
	col += head * (n2 - 0.5) * 0.22 * s;
	col += glitch * (n - 0.5) * 0.25;

	// Vybledlé, lehce teplé VHS barvy, ale s o něco lepším kontrastem,
	// aby scéna nevypadala ploše jako v Unity verzi.
	float luma = dot(col, vec3(0.3, 0.59, 0.11));
	col = mix(col, vec3(luma), 0.10 * s);
	col = (col - 0.5) * (1.0 + 0.07 * s) + 0.5;
	col *= vec3(1.025, 1.0, 0.955);
	col += vec3(0.004, 0.002, 0.008) * s; // lehce zvednuté stíny do modra

	// Měkká vinětace.
	float vig = smoothstep(0.95, 0.25, r2 * 2.2);
	col *= mix(1.0, vig, 0.38 * s);

	COLOR = vec4(clamp(col, 0.0, 1.0), 1.0);
}
