using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class PlaysGame
{
    // ---------- společný stav kapitol ----------
    string state = "";
    Dictionary<string, Vector3> mk = new Dictionary<string, Vector3>();
    List<float[]> lampPos = new List<float[]>();
    class Interact { public Vector3 pos; public string text; public Action cb; public bool on = true; public float dist = 2.8f; public bool once = true; }
    List<Interact> interacts = new List<Interact>();
    Interact currentInteract;
    List<string> invItems = new List<string>();
    bool hasElectro, hasFlare;
    string weapon = "electro";
    int flareAmmo, hits, twinyHits;
    float shotCd, stun, twinyStun, peekT;
    bool visitedFar, fuseDone, hasFuse, hintDone, burnDone;
    GameObject gunElectro, gunFlare, gunCurrent;
    GlbLoader.Result mapRes;
    Transform meow, twiny, twinyFriend;
    string meowPose = "stand";
    float charT;
    bool roleplayMode;
    Transform roleChar;
    string roleName = "";
    HashSet<string> closedDoors = new HashSet<string>();
    HashSet<string> taserOpened = new HashSet<string>();
    List<GameObject> movingParts = new List<GameObject>();

    void LoadMarkers(string name)
    {
        mk.Clear(); lampPos.Clear();
        var ta = Resources.Load<TextAsset>("Models/" + name);
        if (ta == null) return;
        // jednoduché parsování "jméno": [x, y, z]
        string s = ta.text;
        int lampsIdx = s.IndexOf("\"lamps\"");
        string markersPart = lampsIdx > 0 ? s.Substring(0, lampsIdx) : s;
        var rx = new System.Text.RegularExpressions.Regex("\"([^\"]+)\"\\s*:\\s*\\[\\s*(-?[0-9.]+)\\s*,\\s*(-?[0-9.]+)\\s*,\\s*(-?[0-9.]+)\\s*\\]");
        foreach (System.Text.RegularExpressions.Match m in rx.Matches(markersPart))
        {
            float x = float.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
            float y = float.Parse(m.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture);
            float z = float.Parse(m.Groups[4].Value, System.Globalization.CultureInfo.InvariantCulture);
            mk[m.Groups[1].Value] = G(x, y, z);
        }
        if (lampsIdx > 0)
        {
            var rx2 = new System.Text.RegularExpressions.Regex("\\[\\s*(-?[0-9.]+)\\s*,\\s*(-?[0-9.]+)\\s*,\\s*(-?[0-9.]+)\\s*\\]");
            foreach (System.Text.RegularExpressions.Match m in rx2.Matches(s.Substring(lampsIdx)))
            {
                lampPos.Add(new[] {
                    float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(m.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture) });
            }
        }
    }
    Vector3 Mk(string n, Vector3 def) => mk.TryGetValue(n, out var v) ? v : def;

    void AddInteract(Vector3 pos, string text, Action cb, float dist = 2.8f, bool once = true)
    {
        interacts.Add(new Interact { pos = pos, text = text, cb = cb, dist = dist, once = once });
    }
    void UpdatePrompt()
    {
        currentInteract = null;
        if (!controlsOn || promptBtn == null || mode == "menu") { if (promptBtn != null) promptBtn.gameObject.SetActive(false); return; }
        float best = 0.82f;
        Vector3 fwd = cam.transform.forward;
        foreach (var it in interacts)
        {
            if (!it.on) continue;
            Vector3 d = it.pos - cam.transform.position;
            if (d.magnitude > it.dist) continue;
            float dot = Vector3.Dot(fwd, d.normalized);
            if (dot > best || d.magnitude < 1.1f) { best = dot; currentInteract = it; }
        }
        promptBtn.gameObject.SetActive(currentInteract != null);
        if (currentInteract != null) promptBtn.GetComponentInChildren<Text>().text = "◉ " + currentInteract.text;
    }
    void DoInteract()
    {
        if (currentInteract == null) return;
        var it = currentInteract;
        if (it.once) it.on = false;
        PlaySfx("vhs_klik", 0.6f);
        it.cb?.Invoke();
    }
    void DisableInteract(string text)
    {
        foreach (var it in interacts) if (it.text == text) it.on = false;
    }

    // ---------- zbraně ----------
    GameObject MakeGun(string model, float scale, Color glow)
    {
        var res = GlbLoader.Load("Models/" + model, cam.transform);
        var go = res.root;
        go.transform.localPosition = new Vector3(0.2f, -0.18f, 0.5f);
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one * scale;
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var lgo = new GameObject("GunGlow");
        lgo.transform.SetParent(go.transform, false);
        var l = lgo.AddComponent<Light>();
        l.type = LightType.Point; l.color = glow; l.intensity = 0.35f; l.range = 1.2f; l.shadows = LightShadows.None;
        return go;
    }
    void GiveElectro(bool announce)
    {
        hasElectro = true;
        HideParts("Taser_");
        if (gunElectro == null) gunElectro = MakeGun("W1_Electro.glb", 0.55f, new Color(0.37f, 0.86f, 0.94f));
        weapon = "electro";
        StyleWeapon();
        if (!invItems.Contains("ELECTRO")) invItems.Add("ELECTRO");
        if (announce)
        {
            Glitch(0.6f); Toast("NEW ITEM:  ELECTRO");
            Objective("Find a way deeper into the factory.");
            if (mode == "ch1") state = "electro";
            SaveCheckpoint(mode == "ch1" ? "electro" : "start");
        }
    }
    void GiveFlare(bool announce)
    {
        hasFlare = true;
        flareAmmo = Mathf.Max(flareAmmo, 4);
        if (gunFlare == null) gunFlare = MakeGun("W2_FlareMK.glb", 0.45f, new Color(1f, 0.48f, 0.16f));
        if (!invItems.Contains("FLARE MK")) invItems.Add("FLARE MK");
        DisableInteract("TAKE FLARE MK");
        SwitchTo("flare", true);
        if (announce)
        {
            Glitch(0.6f); Toast("NEW ITEM:  FLARE MK");
            state = "flare";
            Objective("Find a way deeper into the factory.");
            StartCoroutine(SwitchHint());
            SaveCheckpoint("flare");
        }
        StyleWeapon();
    }
    IEnumerator SwitchHint()
    {
        yield return new WaitForSeconds(1.2f);
        Toast("★ NEW!  2 weapons – tap ⇄ SWITCH", 5f);
        yield return new WaitForSeconds(5f);
        hintDone = true;
    }
    void SwitchWeapon()
    {
        if (!hasFlare) return;
        SwitchTo(weapon == "flare" ? "electro" : "flare", false);
    }
    bool switching;
    void SwitchTo(string w, bool instant)
    {
        if (w == "flare" && !hasFlare) return;
        weapon = w;
        if (gunElectro != null) gunElectro.SetActive(w == "electro");
        if (gunFlare != null) gunFlare.SetActive(w == "flare");
        gunCurrent = w == "flare" ? gunFlare : gunElectro;
        if (!instant) { PlaySfx("vhs_klik", 0.8f); kick = 0.05f; }
        StyleWeapon();
    }
    void StyleWeapon()
    {
        bool flare = weapon == "flare";
        if (fireBtn != null)
        {
            fireBtn.gameObject.SetActive(hasElectro || hasFlare);
            var tx = fireBtn.GetComponentInChildren<Text>();
            tx.text = flare ? "✹ FLARE" : "⚡ FIRE";
            tx.color = flare ? new Color(1f, 0.54f, 0.16f) : new Color(0.37f, 0.86f, 0.94f);
        }
        if (chargeImg != null) chargeImg.color = flare ? new Color(1f, 0.54f, 0.16f) : new Color(0.37f, 0.86f, 0.94f);
        if (switchBtn != null) switchBtn.gameObject.SetActive(hasFlare);
        UpdateAmmo();
    }
    void UpdateAmmo()
    {
        if (ammoLabel == null) return;
        ammoLabel.gameObject.SetActive(hasFlare && weapon == "flare");
        ammoLabel.text = "✹ × " + flareAmmo;
    }
    void UpdateGun(float dt, float hSpeed)
    {
        if (gunCurrent == null || !gunCurrent.activeSelf) return;
        float sway = Mathf.Sin(bobT * 2f) * 0.008f * Mathf.Clamp01(hSpeed);
        Vector3 basePos = new Vector3(0.2f + sway, -0.18f + Mathf.Abs(Mathf.Cos(bobT * 2f)) * 0.006f * Mathf.Clamp01(hSpeed), 0.5f);
        gunCurrent.transform.localPosition = Vector3.Lerp(gunCurrent.transform.localPosition, basePos, dt * 12f);
        gunCurrent.transform.localRotation = Quaternion.Euler(weapon == "flare" ? 7f : 0f, weapon == "flare" ? 197f : 180f, -3f);
        if (chargeImg != null)
        {
            float cd = weapon == "flare" ? 1f : 1.2f;
            chargeImg.rectTransform.sizeDelta = new Vector2(210f * Mathf.Clamp01(1f - shotCd / cd), 8f);
        }
    }

    class FlareProj { public GameObject go; public Light light; public Vector3 vel; public float ttl; public bool landed; }
    List<FlareProj> flares = new List<FlareProj>();
    class Bolt { public LineRenderer lr; public float ttl; }
    List<Bolt> bolts = new List<Bolt>();

    void Fire()
    {
        if (!controlsOn || mode == "menu" || shotCd > 0) return;
        if (weapon == "flare") FireFlare();
        else FireElectro();
    }
    void FireElectro()
    {
        if (!hasElectro) return;
        shotCd = 1.2f;
        PlaySfx("electro_shot", 1f);
        Vector3 from = cam.transform.position + cam.transform.TransformDirection(new Vector3(0.22f, -0.18f, 0.6f));
        Vector3 fwd = cam.transform.forward;
        Vector3 end = cam.transform.position + fwd * 22f;
        bool hitMeow = false;
        if (mode == "ch1" && state == "boss" && meow != null && meow.gameObject.activeSelf)
        {
            Vector3 mc = meow.position + Vector3.up * 1.3f;
            Vector3 d = mc - cam.transform.position;
            if (d.magnitude < 22f && Vector3.Dot(fwd, d.normalized) > 0.93f) { hitMeow = true; end = mc; }
        }
        if (!hitMeow && Physics.Raycast(cam.transform.position, fwd, out var hit, 22f))
        {
            end = hit.point;
            TaserDoorHit(hit);
        }
        MakeBolt(from, end, new Color(0.62f, 0.96f, 1f), 0.03f);
        MakeBolt(from, end, Color.white, 0.014f);
        Sparks(end, new Color(0.62f, 0.96f, 1f), hitMeow ? 26 : 14);
        kick = 0.06f; shakeAmt = Mathf.Max(shakeAmt, 0.3f);
        FlashLightAt(from, new Color(0.53f, 0.94f, 1f), 30f, 8f);
        if (hitMeow) HitMeow();
    }
    void FireFlare()
    {
        if (!hasFlare) return;
        if (flareAmmo <= 0) { Toast("NO FLARES"); return; }
        flareAmmo--; shotCd = 1f; UpdateAmmo();
        kick = 0.09f; shakeAmt = Mathf.Max(shakeAmt, 0.35f);
        PlaySfx("electro_shot", 0.7f);
        Vector3 from = cam.transform.position + cam.transform.TransformDirection(new Vector3(0.22f, -0.16f, 0.7f));
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.transform.SetParent(worldRoot, false);
        go.transform.position = from;
        go.transform.localScale = Vector3.one * 0.14f;
        Destroy(go.GetComponent<Collider>());
        var m = new Material(Shader.Find("Unlit/Color")); m.color = new Color(1f, 0.69f, 0.38f);
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        var l = AddLight(from, new Color(1f, 0.42f, 0.13f), 26f, 11f, go.transform);
        l.transform.localPosition = Vector3.zero;
        flares.Add(new FlareProj { go = go, light = l, vel = cam.transform.forward * 26f + Vector3.up * 2f, ttl = 9f });
        Sparks(from, new Color(1f, 0.69f, 0.38f), 10);
        FlashLightAt(from, new Color(1f, 0.54f, 0.16f), 26f, 7f);
    }
    void UpdateFlares(float dt)
    {
        for (int i = flares.Count - 1; i >= 0; i--)
        {
            var f = flares[i];
            f.ttl -= dt;
            if (!f.landed)
            {
                f.vel += Vector3.down * 9.8f * dt;
                Vector3 next = f.go.transform.position + f.vel * dt;
                if (Physics.Linecast(f.go.transform.position, next, out var hit))
                {
                    f.go.transform.position = hit.point + hit.normal * 0.07f;
                    f.landed = true;
                    Sparks(f.go.transform.position, new Color(1f, 0.69f, 0.38f), 14);
                }
                else f.go.transform.position = next;
                if (FlareHitCheck(f.go.transform.position)) { f.landed = true; f.ttl = Mathf.Min(f.ttl, 1.5f); }
            }
            if (f.light != null) f.light.intensity = (16f + UnityEngine.Random.value * 9f) * Mathf.Clamp01(f.ttl / 2f);
            if (f.ttl <= 0) { Destroy(f.go); flares.RemoveAt(i); }
        }
    }
    void MakeBolt(Vector3 a, Vector3 b, Color col, float width)
    {
        var go = new GameObject("Bolt");
        go.transform.SetParent(worldRoot, false);
        var lr = go.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Unlit/Color")) { color = col };
        lr.startWidth = width; lr.endWidth = width * 0.5f;
        int seg = 14;
        lr.positionCount = seg + 1;
        for (int i = 0; i <= seg; i++)
        {
            float k = i / (float)seg;
            Vector3 p = Vector3.Lerp(a, b, k);
            if (i > 0 && i < seg) p += UnityEngine.Random.insideUnitSphere * 0.09f;
            lr.SetPosition(i, p);
        }
        bolts.Add(new Bolt { lr = lr, ttl = 0.18f });
    }
    void UpdateBolts(float dt)
    {
        for (int i = bolts.Count - 1; i >= 0; i--)
        {
            bolts[i].ttl -= dt;
            if (bolts[i].ttl <= 0) { Destroy(bolts[i].lr.gameObject); bolts.RemoveAt(i); }
        }
    }
    void Sparks(Vector3 pos, Color col, int count)
    {
        var go = new GameObject("Sparks");
        go.transform.SetParent(worldRoot, false);
        go.transform.position = pos;
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 0.5f; main.loop = false; main.startLifetime = 0.55f;
        main.startSpeed = 2.4f; main.startSize = 0.035f; main.maxParticles = count * 2;
        main.startColor = col; main.gravityModifier = 0.6f;
        var em = ps.emission; em.rateOverTime = 0;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = 0.12f;
        var rend = ps.GetComponent<ParticleSystemRenderer>();
        rend.material = new Material(Shader.Find("Particles/Standard Unlit")) { color = col };
        ps.Play();
        Destroy(go, 1.4f);
    }
    void FlashLightAt(Vector3 pos, Color col, float intensity, float range)
    {
        var l = AddLight(pos, col, intensity, range);
        StartCoroutine(FadeLight(l, 0.25f));
    }
    IEnumerator FadeLight(Light l, float dur)
    {
        float start = l.intensity; float el = 0;
        while (el < dur && l != null) { el += Time.deltaTime; l.intensity = start * (1f - el / dur); yield return null; }
        if (l != null) Destroy(l.gameObject);
    }

    // ---------- mapa / díly ----------
    void HideParts(string prefix)
    {
        if (mapRes == null) return;
        foreach (var kv in mapRes.parts)
            if (kv.Key.StartsWith(prefix))
                foreach (var go in kv.Value) go.SetActive(false);
    }
    List<GameObject> PartsStarting(string prefix)
    {
        var r = new List<GameObject>();
        if (mapRes == null) return r;
        foreach (var kv in mapRes.parts)
            if (kv.Key.StartsWith(prefix)) r.AddRange(kv.Value);
        return r;
    }
    IEnumerator SlideParts(List<GameObject> parts, Vector3 offset, float dur, bool removeColliders = true)
    {
        var starts = new List<Vector3>();
        foreach (var p in parts)
        {
            starts.Add(p.transform.position);
            if (removeColliders)
                foreach (var c in p.GetComponentsInChildren<Collider>()) Destroy(c);
        }
        float el = 0;
        while (el < dur)
        {
            el += Time.deltaTime;
            float k = Mathf.SmoothStep(0, 1, el / dur);
            for (int i = 0; i < parts.Count; i++)
                if (parts[i] != null) parts[i].transform.position = starts[i] + offset * k;
            yield return null;
        }
    }
    void OpenDoorSlide(string prefix, Vector3 godotOffset)
    {
        var parts = PartsStarting(prefix);
        StartCoroutine(SlideParts(parts, G(godotOffset), 1.1f));
        PlaySfx("vhs_zap", 0.7f);
    }
    // Dveře/rolety se po zásahu taserem (Electro) vysunou nahoru.
    // Žádná pojistková mechanika: taser dveře vždy otevře.
    void OpenDoorUp(string key, List<GameObject> parts, float height = 3.4f)
    {
        if (parts.Count == 0 || taserOpened.Contains(key)) return;
        taserOpened.Add(key);
        PlaySfx("vhs_zap", 0.9f);
        PlaySfx("electro_crackle", 0.8f);
        Toast("⚡ DOOR OPEN");
        StartCoroutine(SlideParts(parts, Vector3.up * height, 1.1f));
    }
    void TaserDoorHit(RaycastHit hit)
    {
        if (mapRes == null || hit.collider == null) return;
        string n = hit.collider.gameObject.name;
        Transform t = hit.collider.transform;
        while (t != null) { if (mapRes.parts.ContainsKey(t.name)) { n = t.name; break; } t = t.parent; }
        if (n.StartsWith("ClosingDoor_"))
        {
            // roleta: vysunout nahoru (i když už spadla za hráčem)
            string key = n.Substring(0, "ClosingDoor_X".Length);
            var parts = new List<GameObject>();
            parts.AddRange(PartsStarting(key + "_Shutter"));
            parts.AddRange(PartsStarting(key + "_Stripe"));
            closedDoors.Add(key); // už znovu nespadne
            OpenDoorUp(key, parts, 3.6f);
        }
        else if (n.StartsWith("Fuse_Door"))
        {
            fuseDone = true; // žádné hledání pojistky, taser stačí
            Objective("Reach the train station.");
            SaveCheckpoint("fuse_door_taser");
            OpenDoorUp("Fuse_Door", PartsStarting("Fuse_Door"), 3.4f);
        }
        else if (n.StartsWith("Purple_Door"))
            OpenDoorUp("Purple_Door", PartsStarting("Purple_Door"), 3.4f);
        else if (n.StartsWith("Glass_Front"))
            OpenDoorUp("Glass_Front", PartsStarting("Glass_Front"), 4.6f);
        else if (n.StartsWith("Door_HalfOpen") || n.StartsWith("Door_Knob"))
        {
            var parts = new List<GameObject>();
            parts.AddRange(PartsStarting("Door_HalfOpen"));
            parts.AddRange(PartsStarting("Door_Knob"));
            OpenDoorUp("Door_HalfOpen", parts, 3.2f);
        }
    }

    Transform MakeCharacter(string model, Vector3 godotPos, float scale = 1f)
    {
        var res = GlbLoader.Load("Models/" + model, worldRoot);
        var go = res.root;
        go.transform.position = G(godotPos);
        go.transform.localScale = Vector3.one * scale;
        var colGo = new GameObject("CharCollider");
        colGo.transform.SetParent(go.transform, false);
        var cap = colGo.AddComponent<CapsuleCollider>();
        cap.radius = 0.42f; cap.height = 2.2f; cap.center = new Vector3(0, 1.1f, 0);
        return go.transform;
    }
    void FaceTowards(Transform tr, Vector3 target)
    {
        Vector3 d = target - tr.position; d.y = 0;
        if (d.sqrMagnitude > 0.01f)
            tr.rotation = Quaternion.Slerp(tr.rotation, Quaternion.LookRotation(-d.normalized), 1f);
    }
}
