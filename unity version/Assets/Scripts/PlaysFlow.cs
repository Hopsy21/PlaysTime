using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class PlaysGame
{
    // ---------- MENU ----------
    Transform menuFactory, menuCar;
    float menuIntro;
    string menuSeason = "";
    List<Light> menuFlicker = new List<Light>();
    Text menuCounter;
    GameObject snowGo;

    string SeasonForDate()
    {
        var d = DateTime.Now;
        if ((d.Month == 12 && d.Day == 31) || (d.Month == 1 && d.Day == 1)) return "newyear";
        if (d.Month == 12) return "christmas";
        if (d.Month == 10) return "halloween";
        // Velikonoce (anonymní gregoriánský algoritmus)
        int y = d.Year;
        int a = y % 19, b = y / 100, c = y % 100, dd = b / 4, e = b % 4;
        int f = (b + 8) / 25, g = (b - f + 1) / 3, h = (19 * a + b - dd - g + 15) % 30;
        int i = c / 4, k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7;
        int mm = (a + 11 * h + 22 * l) / 451;
        int month = (h + l - 7 * mm + 114) / 31;
        int day = ((h + l - 7 * mm + 114) % 31) + 1;
        var easter = new DateTime(y, month, day);
        if (d.Date >= easter.AddDays(-7) && d.Date <= easter.AddDays(1)) return "easter";
        return "";
    }

    public void ShowMenu(string forceSeason = null)
    {
        mode = "menu";
        roleplayMode = false;
        ClearWorld();
        SetupEnvironment(true);
        hudRoot.SetActive(false);
        menuRoot.SetActive(true);
        panelRoot.SetActive(false);
        cam.transform.SetParent(null, false);
        menuSeason = forceSeason ?? SeasonForDate();
        var files = new Dictionary<string, string> {
            { "christmas", "Menu_Factory_Christmas.glb" }, { "halloween", "Menu_Factory_Halloween.glb" },
            { "newyear", "Menu_Factory_NewYear.glb" }, { "easter", "Menu_Factory_Easter.glb" } };
        string model = files.TryGetValue(menuSeason, out var mf) ? mf : "Menu_Factory_Preview.glb";
        var res = GlbLoader.Load("Models/" + model, worldRoot,
            name => name.StartsWith("Car_"),
            false,
            name => name.StartsWith("Smoke_Puff") || name.StartsWith("Smoke_FX"));
        menuFactory = res.root.transform;
        // auto z dílů Car_*
        menuCar = new GameObject("Car").transform;
        menuCar.SetParent(worldRoot, false);
        foreach (var kv in res.parts)
            if (kv.Key.StartsWith("Car_"))
                foreach (var go in kv.Value) go.transform.SetParent(menuCar, true);
        // světla menu
        var moon = new GameObject("Moon");
        moon.transform.SetParent(worldRoot, false);
        moon.transform.rotation = Quaternion.Euler(30, 160, 0);
        var dl = moon.AddComponent<Light>();
        dl.type = LightType.Directional; dl.color = new Color(0.56f, 0.66f, 1f); dl.intensity = 0.55f;
        dl.shadows = LightShadows.None;
        menuFlicker.Clear();
        // Godot menu: továrna kolem z=0, kamera z=-33 kouká na +Z; po převodu z -> -z
        AddLight(G(0, 3, -3), new Color(1f, 0.75f, 0.44f), 8f, 22f);
        AddLight(G(-9, 4, -6), new Color(1f, 0.88f, 0.75f), 12f, 18f);
        AddLight(G(9, 4, -6), new Color(1f, 0.88f, 0.75f), 12f, 18f);
        var spotGo = new GameObject("Spot");
        spotGo.transform.SetParent(worldRoot, false);
        spotGo.transform.position = G(0, 9, -9);
        spotGo.transform.LookAt(G(0, 1, 0));
        var spot = spotGo.AddComponent<Light>();
        spot.type = LightType.Spot; spot.color = new Color(1f, 0.38f, 0.25f);
        spot.intensity = 14f; spot.range = 26f; spot.spotAngle = 50f; spot.shadows = LightShadows.None;
        if (menuSeason == "christmas" || menuSeason == "newyear") MakeSnow();
        // hvězdy
        for (int i = 0; i < 90; i++)
        {
            var st = Box(new Vector3(UnityEngine.Random.Range(-70, 70), UnityEngine.Random.Range(16, 42), UnityEngine.Random.Range(18, 60)),
                Vector3.one * UnityEngine.Random.Range(0.06f, 0.16f), Color.white, worldRoot, 2.2f, false);
            st.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Unlit/Color")) { color = new Color(0.85f, 0.9f, 1f) };
        }
        cam.fieldOfView = 62f;
        cam.farClipPlane = 220f;
        menuIntro = 0;
        BuildMenuUI();
        var theme = Clip("Music/plays_theme");
        if (theme != null) { musicSrc.clip = theme; musicSrc.volume = 0.0f; musicSrc.Play(); }
        StartCoroutine(FadeTo(0, 1.2f));
        StartCoroutine(FadeMusic(0.8f, 3f));
    }
    IEnumerator FadeMusic(float target, float dur)
    {
        float start = musicSrc.volume; float el = 0;
        while (el < dur) { el += Time.deltaTime; musicSrc.volume = Mathf.Lerp(start, target, el / dur); yield return null; }
    }
    void MakeSnow()
    {
        snowGo = new GameObject("Snow");
        snowGo.transform.SetParent(worldRoot, false);
        snowGo.transform.position = new Vector3(0, 18, 14);
        var ps = snowGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true; main.startLifetime = 7f; main.startSpeed = 1.1f;
        main.startSize = 0.09f; main.maxParticles = 900;
        main.startColor = new Color(1, 1, 1, 0.9f);
        main.gravityModifier = 0.12f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = ps.emission; em.rateOverTime = 130f;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(55, 2, 45);
        var vel = ps.velocityOverLifetime; vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
        vel.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
        var rend = ps.GetComponent<ParticleSystemRenderer>();
        rend.material = new Material(Shader.Find("Particles/Standard Unlit")) { color = Color.white };
        ps.Play();
    }

    void BuildMenuUI()
    {
        foreach (Transform c in menuRoot.transform) Destroy(c.gameObject);
        // levý stín
        var shade = MkPanel(menuRoot.transform, new Vector2(0, 0), Vector2.zero, new Vector2(520, 720), new Color(0.03f, 0.02f, 0.06f, 0.62f));
        shade.rectTransform.anchorMin = new Vector2(0, 0); shade.rectTransform.anchorMax = new Vector2(0, 1);
        shade.rectTransform.offsetMin = Vector2.zero; shade.rectTransform.offsetMax = new Vector2(520, 0);
        shade.raycastTarget = false;
        // logo
        var logoTex = Resources.Load<Texture2D>("UI/logo_plays");
        if (logoTex != null)
        {
            var lgo = new GameObject("Logo");
            lgo.transform.SetParent(menuRoot.transform, false);
            var limg = lgo.AddComponent<RawImage>();
            limg.texture = logoTex; limg.raycastTarget = false;
            Place(lgo.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(85, -18), new Vector2(350, 150));
        }
        var title = MkText(menuRoot.transform, "PlaysTime", 58, new Color(1f, 0.82f, 0.25f), TextAnchor.MiddleCenter);
        Place(title.rectTransform, new Vector2(0, 1), new Vector2(70, -168), new Vector2(380, 62));
        var sub = MkText(menuRoot.transform, "+PLAYS CO.  •  UNITY", 20, new Color(0.75f, 0.8f, 0.95f), TextAnchor.MiddleCenter);
        Place(sub.rectTransform, new Vector2(0, 1), new Vector2(70, -228), new Vector2(380, 28));
        float y = -264;
        MkButton(menuRoot.transform, "PLAY", 40, new Color(1f, 0.9f, 0f), () => StartChapter(1), new Vector2(0, 1), new Vector2(95, y), new Vector2(330, 58)); y -= 68;
        MkButton(menuRoot.transform, "CHAPTERS", 32, new Color(0.96f, 0.95f, 0.92f), () => OpenChapters(), new Vector2(0, 1), new Vector2(95, y), new Vector2(330, 54)); y -= 64;
        MkButton(menuRoot.transform, "ROLEPLAY", 32, new Color(0.96f, 0.95f, 0.92f), () => OpenRoleplay(), new Vector2(0, 1), new Vector2(95, y), new Vector2(330, 54)); y -= 64;
        MkButton(menuRoot.transform, "SEASON: " + SeasonName(menuSeason), 26, new Color(0.6f, 0.95f, 0.75f), () => CycleSeason(), new Vector2(0, 1), new Vector2(95, y), new Vector2(330, 50)); y -= 60;
        MkButton(menuRoot.transform, "CREDITS", 32, new Color(0.96f, 0.95f, 0.92f), () => OpenCredits(), new Vector2(0, 1), new Vector2(95, y), new Vector2(330, 54)); y -= 64;
        MkButton(menuRoot.transform, "QUIT", 30, new Color(0.85f, 0.26f, 0.23f), () => Application.Quit(), new Vector2(0, 1), new Vector2(95, y), new Vector2(330, 56));
        var play = MkText(menuRoot.transform, "PLAY ▶", 30, Color.white, TextAnchor.MiddleRight);
        Place(play.rectTransform, new Vector2(1, 1), new Vector2(-36, -24), new Vector2(220, 40));
        menuCounter = MkText(menuRoot.transform, "", 22, Color.white, TextAnchor.MiddleRight);
        Place(menuCounter.rectTransform, new Vector2(1, 1), new Vector2(-36, -64), new Vector2(220, 34));
        var ver = MkText(menuRoot.transform, "Unity 1.0", 22, Color.white, TextAnchor.MiddleRight);
        Place(ver.rectTransform, new Vector2(1, 0), new Vector2(-30, 18), new Vector2(220, 32));
        var fps = MkText(menuRoot.transform, "", 20, new Color(0.7f, 0.9f, 0.7f));
        Place(fps.rectTransform, new Vector2(0, 0), new Vector2(18, 12), new Vector2(160, 30));
        StartCoroutine(MenuFps(fps));
    }
    IEnumerator MenuFps(Text tx)
    {
        while (mode == "menu" && tx != null)
        {
            tx.text = fpsLabel != null ? fpsLabel.text : "";
            yield return new WaitForSeconds(0.5f);
        }
    }
    string SeasonName(string s) => s == "christmas" ? "CHRISTMAS" : s == "halloween" ? "HALLOWEEN" : s == "newyear" ? "NEW YEAR" : s == "easter" ? "EASTER" : "NORMAL";
    void CycleSeason()
    {
        string[] order = { "", "christmas", "halloween", "newyear", "easter" };
        int i = Array.IndexOf(order, menuSeason);
        ShowMenu(order[(i + 1) % order.Length]);
    }
    void UpdateMenu(float dt)
    {
        menuIntro = Mathf.Min(menuIntro + dt / 4f, 1f);
        float k = 1f - Mathf.Pow(1f - menuIntro, 2.2f);
        Vector3 orbit = G(Mathf.Sin(t * 0.12f) * 16f, 3.2f + Mathf.Sin(t * 0.21f) * 0.8f, -33f + Mathf.Cos(t * 0.12f) * 3f);
        Vector3 start = G(-6, 14, -62);
        cam.transform.position = Vector3.Lerp(start, orbit, k);
        cam.transform.LookAt(G(Mathf.Sin(t * 0.09f) * 3f, 10.5f - (1f - k) * 2f, 6f));
        if (menuCar != null)
        {
            float x = Mathf.Repeat(t * 9f + 40f, 130f) - 65f;
            menuCar.position = new Vector3(x, 0, menuCar.position.z);
        }
        if (menuCounter != null) menuCounter.text = "SP  " + TimeSpan.FromSeconds(t).ToString(@"h\:mm\:ss");
    }

    void OpenPanel(string title, Action<Transform> build)
    {
        panelRoot.SetActive(true);
        foreach (Transform c in panelRoot.transform) Destroy(c.gameObject);
        var bg = MkPanel(panelRoot.transform, Vector2.zero, Vector2.zero, Vector2.zero, new Color(0.01f, 0.01f, 0.03f, 0.88f));
        Stretch(bg.gameObject);
        var head = MkText(panelRoot.transform, title, 40, new Color(1f, 0.82f, 0.25f), TextAnchor.MiddleCenter);
        Place(head.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(1000, 56));
        build(panelRoot.transform);
        MkButton(panelRoot.transform, "◀ BACK", 28, Color.white, () => panelRoot.SetActive(false), new Vector2(1, 0), new Vector2(-36, 30), new Vector2(220, 60));
    }
    void OpenChapters()
    {
        OpenPanel("— CHAPTERS —", root =>
        {
            ChapterCard(root, 0, "CHAPTER 1", "THE MEOW", "Meow-porcelain.glb", () => StartChapter(1));
            ChapterCard(root, 1, "CHAPTER 2", "THE BROKEN TWINY", "Menu_Ch2_Incinerator.glb", () => StartChapter(2));
            ChapterCard(root, 2, "CHAPTER 3", "SUB LEVEL: HOPSY", "Menu_Ch3_Lab.glb", () => ToastChapter("CHAPTER 3 – COMING SOON"));
            ChapterCard(root, 3, "CHAPTER 4", "COMING SOON", "Hopsy_Ch4_Broken.glb", () => ToastChapter("CHAPTER 4 – COMING SOON"));
        });
    }
    void ToastChapter(string s)
    {
        // toast v menu: použij panel nadpis dočasně přes titulkový text
        Glitch(0.5f);
        PlaySfx("stinger", 0.7f);
        var tx = MkText(panelRoot.transform, s, 34, new Color(1f, 0.5f, 0.5f), TextAnchor.MiddleCenter);
        Place(tx.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 120), new Vector2(900, 50));
        Destroy(tx.gameObject, 2.4f);
    }
    void ChapterCard(Transform root, int idx, string top, string name, string model, Action onClick)
    {
        float x = 70 + idx * 300;
        var card = MkPanel(root, new Vector2(0, 1), new Vector2(x, -150), new Vector2(270, 430), new Color(0.05f, 0.04f, 0.1f, 0.92f));
        var t1 = MkText(root, top, 24, new Color(0.6f, 0.9f, 1f), TextAnchor.MiddleCenter);
        Place(t1.rectTransform, new Vector2(0, 1), new Vector2(x, -166), new Vector2(270, 34));
        var t2 = MkText(root, name, 30, Color.white, TextAnchor.MiddleCenter);
        Place(t2.rectTransform, new Vector2(0, 1), new Vector2(x, -204), new Vector2(270, 76));
        bool locked = idx >= 2;
        MkButton(root, locked ? "COMING SOON" : "▶ PLAY", 28, locked ? new Color(0.6f, 0.6f, 0.65f) : new Color(1f, 0.9f, 0f), onClick,
            new Vector2(0, 1), new Vector2(x + 25, -500), new Vector2(220, 58));
    }
    void OpenRoleplay()
    {
        OpenPanel("— ROLEPLAY —  play as OCs", root =>
        {
            var info = MkText(root, "Vyber si postavu a projdi se po továrně +Plays.", 26, Color.white, TextAnchor.MiddleCenter);
            Place(info.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(1000, 40));
            string[,] chars = { { "MEOW", "Meow-porcelain.glb" }, { "TWINY", "Twinny-rubber.glb" }, { "HOPSY", "Hopsy-plushy.glb" }, { "BROKEN HOPSY", "Hopsy_Ch4_Broken.glb" } };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                MkButton(root, chars[i, 0], 30, new Color(0.85f, 0.6f, 1f), () => StartRoleplay(chars[idx, 0], chars[idx, 1]),
                    new Vector2(0, 1), new Vector2(110 + i * 285, -260), new Vector2(255, 90));
            }
        });
    }
    void OpenCredits()
    {
        OpenPanel("▶ PLAY        CREDITS.VHS", root =>
        {
            string txt = "+PLAYS CO.  PRESENTS\n\nP L A Y S T I M E\n\n— CHAPTERS —\nCHAPTER 1 – THE MEOW\nCHAPTER 2 – THE BROKEN TWINY\nCHAPTER 3 – SUBLEVEL HOPSY\nCHAPTER 4 – COMING SOON\n\n— MUSIC —\n+PLAYS THEME\n\n— SPECIAL THANKS —\nEVERYONE WHO PLAYED\nAND SUPPORTED THE GAME\n\nUNITY VERSION\n© 1979 +PLAYS CO.\nALL RIGHTS RESERVED\n\nTHANK YOU FOR PLAYING\n■ END OF TAPE";
            var tx = MkText(root, txt, 27, Color.white, TextAnchor.MiddleCenter);
            Place(tx.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(900, 560));
        });
    }
    void OpenPause()
    {
        if (mode == "menu") return;
        controlsOn = false;
        OpenPanel("II  PAUSED", root =>
        {
            var obj = MkText(root, "OBJECTIVE:  " + (objLabel != null ? objLabel.text.Replace("▸ ", "") : ""), 26, new Color(1f, 0.82f, 0.25f), TextAnchor.MiddleCenter);
            Place(obj.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -140), new Vector2(1050, 44));
            var inv = MkText(root, "ITEMS:  " + (invItems.Count > 0 ? string.Join("   •   ", invItems) : "—"), 26, Color.white, TextAnchor.MiddleCenter);
            Place(inv.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -200), new Vector2(1050, 44));
            MkButton(root, "▶ RESUME", 32, new Color(1f, 0.9f, 0f), () => { panelRoot.SetActive(false); controlsOn = true; },
                new Vector2(0.5f, 1), new Vector2(-170, -300), new Vector2(340, 66));
            MkButton(root, "⌂ MAIN MENU", 32, Color.white, () => ShowMenu(),
                new Vector2(0.5f, 1), new Vector2(-170, -386), new Vector2(340, 66));
        });
    }

    // ---------- start kapitol ----------
    void StartChapter(int ch)
    {
        StartCoroutine(StartChapterCo(ch));
    }
    IEnumerator StartChapterCo(int ch)
    {
        yield return FadeTo(1, 0.55f);
        mode = ch == 1 ? "ch1" : "ch2";
        roleplayMode = false;
        ClearWorld();
        SetupEnvironment(false);
        menuRoot.SetActive(false);
        panelRoot.SetActive(false);
        hudRoot.SetActive(true);
        controlsRoot.SetActive(true);
        chapterTime = 0;
        hasElectro = hasFlare = false; weapon = "electro"; flareAmmo = 0;
        hits = twinyHits = 0; shotCd = 0; stun = 0; twinyStun = 0;
        visitedFar = fuseDone = hasFuse = hintDone = burnDone = false;
        invItems.Clear(); closedDoors.Clear(); taserOpened.Clear();
        controlsOn = true; crouch = false; flashOn = true;
        BuildPlayer();
        if (ch == 1) SetupChapter1(); else SetupChapter2();
        StyleWeapon();
        yield return FadeTo(0, 1.1f);
    }
    void StartRoleplay(string name, string model)
    {
        StartCoroutine(RoleplayCo(name, model));
    }
    IEnumerator RoleplayCo(string name, string model)
    {
        yield return FadeTo(1, 0.55f);
        mode = "roleplay"; roleplayMode = true; roleName = name;
        ClearWorld();
        SetupEnvironment(false);
        menuRoot.SetActive(false); panelRoot.SetActive(false);
        hudRoot.SetActive(true); controlsRoot.SetActive(true);
        chapterTime = 0;
        hasElectro = hasFlare = false; invItems.Clear();
        controlsOn = true; crouch = false; flashOn = true;
        BuildPlayer();
        LoadMarkers("chapter1_markers");
        LoadMap("Chapter1_merged.glb", false);
        PlacePlayer(new Vector3(0, 0, -6), Mathf.PI);
        roleChar = MakeCharacter(model, new Vector3(2.2f, 0, 2), name.Contains("TWINY") ? 0.62f : 1f);
        FaceTowards(roleChar, playerGo.transform.position);
        AddLight(G(0, 5, 8), new Color(1f, 0.85f, 0.6f), 40f, 18f);
        Objective("Roleplay: " + name + "  •  projdi se po továrně");
        Toast("ROLEPLAY – " + name);
        StyleWeapon();
        fireBtn.gameObject.SetActive(false);
        switchBtn.gameObject.SetActive(false);
        yield return FadeTo(0, 1.1f);
    }

    void LoadMap(string model, bool chapter2)
    {
        mapRes = GlbLoader.Load("Models/" + model, worldRoot,
            name => name.StartsWith("Col_") || name.StartsWith("ClosingDoor_") || name.StartsWith("Fuse_Door") ||
                    name.StartsWith("Purple_Door") || name.StartsWith("Door_") ||
                    name.StartsWith("Glass_Front") || name.StartsWith("Taser_") || name.StartsWith("FlareMK_") ||
                    name.StartsWith("FlareAmmo_") || name.StartsWith("Fuse_Item") || name.StartsWith("Meow_Sign_Button"),
            true,
            null); // M_* jsou hlavní kusy mapy, nesmí se přeskakovat
        // Col_ = neviditelná kolize
        foreach (var go in PartsStarting("Col_"))
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>()) r.enabled = false;
        // lampy z markerů (jen část, kvůli FPS)
        for (int i = 0; i < lampPos.Count; i += 2)
        {
            var lp = lampPos[i];
            AddLight(G(lp[0], lp[1] - 0.6f, lp[2]), new Color(1f, 0.81f, 0.6f), 14f, 11f);
        }
        if (chapter2)
        {
            for (int z = 6; z < 216; z += 16)
                AddLight(G(0, 4.6f, z), z < 108 || z > 140 ? new Color(1f, 0.81f, 0.6f) : new Color(1f, 0.6f, 0.85f), 13f, 12f);
            AddLight(G(0, 2, 30), new Color(1f, 0.42f, 0.13f), 34f, 16f);
        }
    }

    void SaveCheckpoint(string cp)
    {
        PlayerPrefs.SetString(mode + "_checkpoint", cp);
        PlayerPrefs.Save();
        Toast("▣ CHECKPOINT SAVED", 1.8f);
    }
    void EndCard(string chapter, string name, string next, Action after)
    {
        controlsOn = false;
        controlsRoot.SetActive(false);
        Objective("");
        OpenPanel("", root =>
        {
            var a = MkText(root, chapter, 34, new Color(0.37f, 0.86f, 0.94f), TextAnchor.MiddleCenter);
            Place(a.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -190), new Vector2(900, 48));
            var b = MkText(root, name, 72, Color.white, TextAnchor.MiddleCenter);
            Place(b.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -248), new Vector2(1100, 96));
            var c = MkText(root, "— COMPLETE —", 32, new Color(1f, 0.88f, 0.29f), TextAnchor.MiddleCenter);
            Place(c.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -356), new Vector2(900, 48));
            var d = MkText(root, next, 25, new Color(0.75f, 0.8f, 0.95f), TextAnchor.MiddleCenter);
            Place(d.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -414), new Vector2(900, 40));
            MkButton(root, "▶ CONTINUE", 32, new Color(1f, 0.9f, 0f), () => { panelRoot.SetActive(false); after(); },
                new Vector2(0.5f, 1), new Vector2(-180, -500), new Vector2(360, 66));
        });
        PlaySfx("vhs_zap", 0.9f);
    }
    void DeathScreen(string killer, int retryChapter)
    {
        controlsOn = false;
        controlsRoot.SetActive(false);
        Glitch(1f);
        FlashScreen(new Color(0.7f, 0.05f, 0.05f, 0.55f));
        PlaySfx("meow_scream", 1f);
        StartCoroutine(DeathCo(killer, retryChapter));
    }
    IEnumerator DeathCo(string killer, int retryChapter)
    {
        yield return new WaitForSeconds(1.1f);
        yield return FadeTo(1, 0.7f);
        OpenPanel("", root =>
        {
            var a = MkText(root, killer == "twiny" ? "TWINY GOT YOU" : "MEOW GOT YOU", 76, new Color(0.9f, 0.12f, 0.12f), TextAnchor.MiddleCenter);
            Place(a.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -220), new Vector2(1100, 100));
            var b = MkText(root, "■ TAPE DAMAGED ■", 30, Color.white, TextAnchor.MiddleCenter);
            Place(b.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -340), new Vector2(900, 46));
            MkButton(root, "↻ RETRY", 34, new Color(1f, 0.9f, 0f), () => { panelRoot.SetActive(false); StartChapter(retryChapter); },
                new Vector2(0.5f, 1), new Vector2(-170, -440), new Vector2(340, 68));
            MkButton(root, "⌂ MAIN MENU", 30, Color.white, () => ShowMenu(),
                new Vector2(0.5f, 1), new Vector2(-170, -526), new Vector2(340, 62));
        });
        fadeImg.color = new Color(0, 0, 0, 0.55f);
    }
}
