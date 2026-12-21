using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// PlaysTime – Unity verze (převod z Godot verze Míši / +Plays Co.)
// Menu se sezónní továrnou, kapitola 1 The Meow, kapitola 2 The Broken Twiny,
// kapitola 3/4 Coming Soon, roleplay. VHS post efekt, mlha, svítilna podle kamery.
public partial class PlaysGame : MonoBehaviour
{
    public Camera cam;
    Transform worldRoot;
    string mode = "menu"; // menu, ch1, ch2, roleplay
    float t;
    Font font;

    // audio
    AudioSource musicSrc, voiceSrc, sfxSrc;
    Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    AudioClip Clip(string path)
    {
        if (clips.TryGetValue(path, out var c)) return c;
        c = Resources.Load<AudioClip>(path);
        clips[path] = c;
        return c;
    }
    void PlaySfx(string name, float vol = 1f)
    {
        var c = Clip("SFX/" + name);
        if (c != null && sfxSrc != null) sfxSrc.PlayOneShot(c, vol);
    }
    Coroutine subCo;
    void Subtitle(string who, string text, float dur = 3f, float delay = 0f, string voiceFile = null)
    {
        StartCoroutine(SubtitleCo(who, text, dur, delay, voiceFile));
    }
    IEnumerator SubtitleCo(string who, string text, float dur, float delay, string voiceFile)
    {
        if (delay > 0) yield return new WaitForSeconds(delay);
        if (subLabel != null) subLabel.text = (string.IsNullOrEmpty(who) ? "" : who + ":  ") + text;
        if (voiceFile != null)
        {
            var c = Clip("Voice/" + voiceFile);
            if (c != null) { voiceSrc.clip = c; voiceSrc.Play(); dur = Mathf.Max(dur, c.length + 0.3f); }
        }
        yield return new WaitForSeconds(dur);
        if (subLabel != null && subLabel.text.Contains(text)) subLabel.text = "";
    }

    // ---------- UI helpers ----------
    Canvas canvas;
    RectTransform uiRoot;
    Text objLabel, subLabel, recLabel, toastLabel, ammoLabel, fpsLabel;
    Image fadeImg, chargeImg, flashImg;
    GameObject hudRoot, menuRoot, panelRoot, controlsRoot;
    Button fireBtn, switchBtn, promptBtn, crouchBtn;
    float glitchAmt;
    Material vhsMat;

    Text MkText(Transform parent, string s, int size, Color col, TextAnchor anchor = TextAnchor.UpperLeft)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        var tx = go.AddComponent<Text>();
        tx.font = font; tx.text = s; tx.fontSize = size; tx.color = col; tx.alignment = anchor;
        tx.horizontalOverflow = HorizontalWrapMode.Overflow;
        tx.verticalOverflow = VerticalWrapMode.Overflow;
        var sh = go.AddComponent<Shadow>();
        sh.effectColor = new Color(0.25f, 0.05f, 0.4f, 0.9f); sh.effectDistance = new Vector2(2, -2);
        return tx;
    }
    void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = anchor;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
    }
    Button MkButton(Transform parent, string s, int size, Color col, Action onClick, Vector2 anchor, Vector2 pos, Vector2 sz)
    {
        var go = new GameObject("Btn_" + s);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.02f, 0.02f, 0.05f, 0.55f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var cols = btn.colors;
        cols.highlightedColor = new Color(0.2f, 0.15f, 0.35f, 0.8f);
        cols.pressedColor = new Color(0.45f, 0.3f, 0.7f, 0.9f);
        btn.colors = cols;
        btn.onClick.AddListener(() => { PlaySfx("vhs_klik", 0.7f); onClick(); });
        Place(go.GetComponent<RectTransform>(), anchor, pos, sz);
        var tx = MkText(go.transform, s, size, col, TextAnchor.MiddleCenter);
        Place(tx.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, sz);
        tx.rectTransform.anchorMin = Vector2.zero; tx.rectTransform.anchorMax = Vector2.one;
        tx.rectTransform.offsetMin = Vector2.zero; tx.rectTransform.offsetMax = Vector2.zero;
        // rámeček
        var frame = new GameObject("Frame");
        frame.transform.SetParent(go.transform, false);
        var fimg = frame.AddComponent<Image>();
        fimg.color = col; fimg.raycastTarget = false;
        var frt = frame.GetComponent<RectTransform>();
        frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
        frt.offsetMin = new Vector2(-2, -2); frt.offsetMax = new Vector2(2, 2);
        frame.transform.SetAsFirstSibling();
        var inner = new GameObject("Inner");
        inner.transform.SetParent(go.transform, false);
        var iimg = inner.AddComponent<Image>();
        iimg.color = new Color(0.02f, 0.02f, 0.05f, 0.75f); iimg.raycastTarget = false;
        var irt = inner.GetComponent<RectTransform>();
        irt.anchorMin = Vector2.zero; irt.anchorMax = Vector2.one;
        irt.offsetMin = Vector2.zero; irt.offsetMax = Vector2.zero;
        inner.transform.SetSiblingIndex(1);
        return btn;
    }

    void BuildUI()
    {
        font = Resources.Load<Font>("UI/VHSMono");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 24);
        var cgo = new GameObject("Canvas");
        canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = cgo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        cgo.AddComponent<GraphicRaycaster>();
        uiRoot = cgo.GetComponent<RectTransform>();
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
        // HUD
        hudRoot = new GameObject("HUD"); hudRoot.transform.SetParent(uiRoot, false);
        Stretch(hudRoot);
        recLabel = MkText(hudRoot.transform, "", 24, new Color(1f, 0.35f, 0.35f));
        Place(recLabel.rectTransform, new Vector2(0, 1), new Vector2(24, -18), new Vector2(420, 70));
        objLabel = MkText(hudRoot.transform, "", 26, new Color(1f, 0.82f, 0.25f));
        Place(objLabel.rectTransform, new Vector2(0, 1), new Vector2(24, -92), new Vector2(900, 40));
        subLabel = MkText(hudRoot.transform, "", 27, Color.white, TextAnchor.MiddleCenter);
        Place(subLabel.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 46), new Vector2(1100, 70));
        toastLabel = MkText(hudRoot.transform, "", 30, new Color(1f, 0.88f, 0.29f), TextAnchor.MiddleCenter);
        Place(toastLabel.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(900, 44));
        ammoLabel = MkText(hudRoot.transform, "", 26, new Color(1f, 0.54f, 0.16f), TextAnchor.MiddleRight);
        Place(ammoLabel.rectTransform, new Vector2(1, 0), new Vector2(-36, 196), new Vector2(220, 36));
        fpsLabel = MkText(hudRoot.transform, "", 20, new Color(0.7f, 0.9f, 0.7f));
        Place(fpsLabel.rectTransform, new Vector2(0, 0), new Vector2(18, 12), new Vector2(160, 30));

        controlsRoot = new GameObject("Controls"); controlsRoot.transform.SetParent(hudRoot.transform, false);
        Stretch(controlsRoot);
        // joystick vizuál
        joyBaseImg = MkPanel(controlsRoot.transform, new Vector2(0, 0), new Vector2(46, 46), new Vector2(190, 190), new Color(0.35f, 0.1f, 0.45f, 0.35f));
        joyKnobImg = MkPanel(controlsRoot.transform, new Vector2(0, 0), new Vector2(101, 101), new Vector2(80, 80), new Color(0.75f, 0.1f, 0.2f, 0.75f));
        fireBtn = MkButton(controlsRoot.transform, "⚡ FIRE", 30, new Color(0.37f, 0.86f, 0.94f), () => Fire(), new Vector2(1, 0), new Vector2(-36, 40), new Vector2(210, 92));
        var chargeBg = MkPanel(controlsRoot.transform, new Vector2(1, 0), new Vector2(-36, 30), new Vector2(210, 8), new Color(0, 0, 0, 0.6f));
        chargeImg = MkPanel(controlsRoot.transform, new Vector2(1, 0), new Vector2(-36, 30), new Vector2(210, 8), new Color(0.37f, 0.86f, 0.94f));
        chargeImg.rectTransform.pivot = new Vector2(1, 0);
        MkButton(controlsRoot.transform, "▲ JUMP", 24, Color.white, () => jumpReq = true, new Vector2(1, 0), new Vector2(-262, 40), new Vector2(150, 72));
        crouchBtn = MkButton(controlsRoot.transform, "CROUCH", 24, Color.white, () => SetCrouch(!crouch), new Vector2(1, 0), new Vector2(-36, 216), new Vector2(170, 64));
        MkButton(controlsRoot.transform, "✹ LIGHT", 24, new Color(1f, 0.9f, 0.4f), () => ToggleFlash(), new Vector2(1, 0), new Vector2(-36, 292), new Vector2(170, 64));
        switchBtn = MkButton(controlsRoot.transform, "⇄ SWITCH", 24, new Color(1f, 0.54f, 0.16f), () => SwitchWeapon(), new Vector2(1, 0), new Vector2(-262, 140), new Vector2(180, 64));
        promptBtn = MkButton(controlsRoot.transform, "◉ OPEN", 28, new Color(1f, 0.88f, 0.29f), () => DoInteract(), new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(320, 70));
        promptBtn.gameObject.SetActive(false); fireBtn.gameObject.SetActive(false); switchBtn.gameObject.SetActive(false);
        MkButton(hudRoot.transform, "II", 30, Color.white, () => OpenPause(), new Vector2(1, 1), new Vector2(-24, -18), new Vector2(76, 64));
        MkButton(hudRoot.transform, "≡", 30, new Color(1f, 0.88f, 0.29f), () => OpenPause(), new Vector2(1, 1), new Vector2(-112, -18), new Vector2(76, 64));

        flashImg = MkPanel(uiRoot, new Vector2(0, 0), Vector2.zero, Vector2.zero, new Color(1, 1, 1, 0));
        Stretch(flashImg.gameObject); flashImg.raycastTarget = false;
        fadeImg = MkPanel(uiRoot, new Vector2(0, 0), Vector2.zero, Vector2.zero, new Color(0, 0, 0, 1));
        Stretch(fadeImg.gameObject); fadeImg.raycastTarget = false;

        menuRoot = new GameObject("Menu"); menuRoot.transform.SetParent(uiRoot, false); Stretch(menuRoot);
        panelRoot = new GameObject("Panel"); panelRoot.transform.SetParent(uiRoot, false); Stretch(panelRoot);
        panelRoot.SetActive(false);
    }
    void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        if (rt == null) rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }
    Image MkPanel(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color col)
    {
        var go = new GameObject("Panel");
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = col;
        Place(go.GetComponent<RectTransform>(), anchor, pos, size);
        return img;
    }
    void Objective(string s) { if (objLabel != null) objLabel.text = string.IsNullOrEmpty(s) ? "" : "▸ " + s; }
    void Toast(string s, float dur = 2.6f)
    {
        if (toastLabel == null) return;
        toastLabel.text = s;
        StartCoroutine(ClearLater(() => { if (toastLabel.text == s) toastLabel.text = ""; }, dur));
    }
    IEnumerator ClearLater(Action a, float dur) { yield return new WaitForSeconds(dur); a(); }
    void Glitch(float amt = 0.6f) { glitchAmt = Mathf.Max(glitchAmt, amt); }
    void FlashScreen(Color c)
    {
        flashImg.color = c;
        StartCoroutine(FadeFlash());
    }
    IEnumerator FadeFlash()
    {
        float a = flashImg.color.a;
        while (a > 0) { a -= Time.deltaTime * 2.2f; var c = flashImg.color; c.a = Mathf.Max(a, 0); flashImg.color = c; yield return null; }
    }
    IEnumerator FadeTo(float target, float dur)
    {
        float start = fadeImg.color.a; float el = 0;
        while (el < dur)
        {
            el += Time.deltaTime;
            var c = fadeImg.color; c.a = Mathf.Lerp(start, target, el / dur); fadeImg.color = c;
            yield return null;
        }
    }

    // ---------- hráč ----------
    GameObject playerGo;
    CharacterController cc;
    Transform camHolder;
    Light flashLight;
    bool flashOn = true;
    float yaw, pitch, velY, bobT, shakeAmt, kick;
    bool crouch, jumpReq, controlsOn = true;
    Vector2 joyVec;
    Image joyBaseImg, joyKnobImg;
    int joyId = -1, lookId = -1;
    Vector2 joyStart, lookLast;
    float stepAcc;
    bool wasGrounded = true;

    void BuildPlayer()
    {
        playerGo = new GameObject("Player");
        playerGo.transform.SetParent(worldRoot, false);
        cc = playerGo.AddComponent<CharacterController>();
        cc.radius = 0.32f; cc.height = 1.7f; cc.center = new Vector3(0, 0.85f, 0);
        cc.stepOffset = 0.42f; cc.slopeLimit = 50f;
        camHolder = new GameObject("CamHolder").transform;
        camHolder.SetParent(playerGo.transform, false);
        camHolder.localPosition = new Vector3(0, 1.6f, 0);
        cam.transform.SetParent(camHolder, false);
        cam.transform.localPosition = Vector3.zero;
        cam.transform.localRotation = Quaternion.identity;
        cam.fieldOfView = 72f; cam.nearClipPlane = 0.03f; cam.farClipPlane = 160f;
        // svítilna přesně podle kamery (dítě kamery, míří dopředu)
        var fl = new GameObject("Flashlight");
        fl.transform.SetParent(cam.transform, false);
        fl.transform.localPosition = new Vector3(0.12f, -0.08f, 0.05f);
        fl.transform.localRotation = Quaternion.identity;
        flashLight = fl.AddComponent<Light>();
        flashLight.type = LightType.Spot;
        flashLight.color = new Color(1f, 0.96f, 0.86f);
        flashLight.intensity = 10f;
        flashLight.range = 26f;
        flashLight.spotAngle = 52f;
        flashLight.innerSpotAngle = 32f;
        flashLight.shadows = LightShadows.None;
        flashLight.enabled = flashOn;
    }
    void ToggleFlash()
    {
        flashOn = !flashOn;
        if (flashLight != null) flashLight.enabled = flashOn;
        PlaySfx("vhs_klik", 0.6f);
    }
    void PlacePlayer(Vector3 godotPos, float godotYaw)
    {
        // Godot (x,y,z) -> Unity (x,y,-z); Godot yaw PI = pohled do +Z = Unity pohled do -Z (yaw 0)
        Vector3 p = G(godotPos) + Vector3.up * 0.08f;
        if (cc != null) cc.enabled = false;
        playerGo.transform.position = p;
        if (cc != null) cc.enabled = true;
        yaw = -godotYaw;
        pitch = 0; velY = 0;
    }
    static Vector3 G(Vector3 v) => new Vector3(v.x, v.y, -v.z);
    static Vector3 G(float x, float y, float z) => new Vector3(x, y, -z);
    void SetCrouch(bool on)
    {
        crouch = on;
        if (cc != null)
        {
            cc.height = on ? 0.95f : 1.7f;
            cc.center = new Vector3(0, cc.height / 2f, 0);
        }
        if (crouchBtn != null) crouchBtn.GetComponentInChildren<Text>().text = on ? "STAND" : "CROUCH";
    }

    void UpdatePlayer(float dt)
    {
        if (playerGo == null || mode == "menu") return;
        // dotykové ovládání
        joyVec = Vector2.zero;
        for (int i = 0; i < Input.touchCount; i++)
        {
            var tc = Input.GetTouch(i);
            Vector2 sp = tc.position;
            float nx = sp.x / Screen.width, ny = sp.y / Screen.height;
            if (tc.phase == TouchPhase.Began)
            {
                if (nx < 0.42f && ny < 0.62f && joyId < 0) { joyId = tc.fingerId; joyStart = sp; }
                else if (nx > 0.35f && lookId < 0 && ny > 0.25f) { lookId = tc.fingerId; lookLast = sp; }
            }
            else if (tc.phase == TouchPhase.Moved || tc.phase == TouchPhase.Stationary)
            {
                if (tc.fingerId == joyId)
                {
                    Vector2 d = (sp - joyStart) / (Screen.height * 0.11f);
                    joyVec = Vector2.ClampMagnitude(d, 1f);
                }
                else if (tc.fingerId == lookId && controlsOn)
                {
                    Vector2 d = sp - lookLast;
                    yaw += d.x * 0.0038f;
                    pitch = Mathf.Clamp(pitch - d.y * 0.0038f, -1.25f, 1.25f);
                    lookLast = sp;
                }
            }
            else if (tc.phase == TouchPhase.Ended || tc.phase == TouchPhase.Canceled)
            {
                if (tc.fingerId == joyId) joyId = -1;
                if (tc.fingerId == lookId) lookId = -1;
            }
        }
        // klávesnice/myš (test v editoru)
        Vector2 kb = Vector2.zero;
        if (Input.GetKey(KeyCode.A)) kb.x -= 1;
        if (Input.GetKey(KeyCode.D)) kb.x += 1;
        if (Input.GetKey(KeyCode.W)) kb.y += 1;
        if (Input.GetKey(KeyCode.S)) kb.y -= 1;
        if (kb.sqrMagnitude > 0.01f) joyVec = Vector2.ClampMagnitude(kb, 1f);
        if (Input.GetMouseButton(1) && controlsOn)
        {
            yaw += Input.GetAxis("Mouse X") * 0.06f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 0.06f, -1.25f, 1.25f);
        }
        if (Input.GetKeyDown(KeyCode.Space)) jumpReq = true;
        if (Input.GetKeyDown(KeyCode.C)) SetCrouch(!crouch);
        if (Input.GetKeyDown(KeyCode.F)) ToggleFlash();
        if (Input.GetKeyDown(KeyCode.E)) DoInteract();
        if (Input.GetKeyDown(KeyCode.Q)) SwitchWeapon();
        if (Input.GetMouseButtonDown(0) && controlsOn && Input.mousePosition.x > Screen.width * 0.5f && Input.touchCount == 0) Fire();

        // joystick vizuál
        if (joyKnobImg != null)
        {
            var rt = joyKnobImg.rectTransform;
            rt.anchoredPosition = new Vector2(101, 101) + joyVec * 52f;
        }

        Vector3 move = Vector3.zero;
        if (controlsOn)
        {
            Vector3 fwd = new Vector3(Mathf.Sin(yaw), 0, Mathf.Cos(yaw));
            Vector3 right = new Vector3(Mathf.Cos(yaw), 0, -Mathf.Sin(yaw));
            // Unity: pohled -Z při yaw 0 -> forward = (sin? ) počítáme z kamery níže
            fwd = camHolder != null ? Vector3.ProjectOnPlane(Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0) * Vector3.forward, Vector3.up).normalized : fwd;
            right = Vector3.Cross(Vector3.up, fwd).normalized * -1f;
            right = Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0) * Vector3.right;
            float spd = crouch ? 1.6f : 3.7f;
            if (roleplayMode) spd = 4.2f;
            move = (fwd * joyVec.y + right * joyVec.x) * spd;
        }
        if (cc.isGrounded)
        {
            velY = -1.2f;
            if (jumpReq && !crouch && controlsOn) { velY = 4.6f; PlaySfx("jump", 0.8f); }
            if (!wasGrounded) PlaySfx("land", 0.7f);
        }
        else velY -= 14f * dt;
        wasGrounded = cc.isGrounded;
        jumpReq = false;
        move.y = velY;
        cc.Move(move * dt);

        // kroky + bob
        float hSpeed = new Vector2(move.x, move.z).magnitude;
        if (cc.isGrounded && hSpeed > 0.4f)
        {
            bobT += dt * hSpeed * 1.9f;
            stepAcc += hSpeed * dt;
            if (stepAcc > 2.1f)
            {
                stepAcc = 0;
                PlaySfx("step" + UnityEngine.Random.Range(1, 7), 0.35f);
            }
        }
        float targetH = crouch ? 0.78f : 1.6f;
        float bob = cc.isGrounded && hSpeed > 0.4f ? Mathf.Abs(Mathf.Sin(bobT)) * 0.045f : 0f;
        camHolder.localPosition = new Vector3(0, Mathf.Lerp(camHolder.localPosition.y, targetH + bob, dt * 10f), 0);
        playerGo.transform.rotation = Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0);
        shakeAmt = Mathf.Max(0, shakeAmt - dt * 2.2f);
        kick = Mathf.Max(0, kick - dt * 0.5f);
        Vector3 shakeOff = shakeAmt > 0 ? UnityEngine.Random.insideUnitSphere * shakeAmt * 0.05f : Vector3.zero;
        cam.transform.localPosition = shakeOff;
        cam.transform.localRotation = Quaternion.Euler(pitch * Mathf.Rad2Deg - kick * 60f, 0, shakeAmt > 0 ? UnityEngine.Random.Range(-1f, 1f) * shakeAmt * 1.5f : 0);
        UpdateGun(dt, hSpeed);
        UpdatePrompt();
    }

    // ---------- svět / prostředí ----------
    void SetupEnvironment(bool menu)
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = menu ? new Color(0.07f, 0.05f, 0.1f) : new Color(0.02f, 0.025f, 0.045f);
        RenderSettings.fogDensity = menu ? 0.006f : 0.015f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = menu ? new Color(0.22f, 0.2f, 0.32f) : new Color(0.24f, 0.26f, 0.38f);
        cam.backgroundColor = menu ? new Color(0.03f, 0.02f, 0.06f) : new Color(0.008f, 0.01f, 0.02f);
        cam.clearFlags = CameraClearFlags.SolidColor;
    }
    Light AddLight(Vector3 pos, Color col, float intensity, float range, Transform parent = null)
    {
        var go = new GameObject("Light");
        go.transform.SetParent(parent != null ? parent : worldRoot, false);
        go.transform.position = pos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point; l.color = col; l.intensity = intensity; l.range = range;
        l.shadows = LightShadows.None;
        return l;
    }
    GameObject Box(Vector3 pos, Vector3 size, Color col, Transform parent = null, float emissive = 0f, bool collide = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(parent != null ? parent : worldRoot, false);
        go.transform.position = pos;
        go.transform.localScale = size;
        var m = new Material(Shader.Find("Standard"));
        m.color = col;
        if (emissive > 0) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", col * emissive); }
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        go.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (!collide) Destroy(go.GetComponent<Collider>());
        return go;
    }
    void ClearWorld()
    {
        StopAllCoroutines();
        if (worldRoot != null) Destroy(worldRoot.gameObject);
        worldRoot = new GameObject("World").transform;
        interacts.Clear();
        currentInteract = null;
        flares.Clear();
        bolts.Clear();
        meow = null; twiny = null; twinyFriend = null;
        gunElectro = null; gunFlare = null; gunCurrent = null;
        menuFactory = null; menuCar = null; roleChar = null;
        state = "";
        if (subLabel != null) subLabel.text = ""; if (objLabel != null) objLabel.text = ""; if (toastLabel != null) toastLabel.text = "";
    }

    bool inited;
    void Awake()
    {
        if (inited) return;
        inited = true;
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        QualitySettings.shadowDistance = 0;
        QualitySettings.antiAliasing = 0;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        if (cam == null) cam = Camera.main;
        var vhs = cam.gameObject.AddComponent<VhsPost>();
        vhsMat = new Material(Resources.Load<Shader>("Shaders/VHS"));
        vhs.mat = vhsMat;
        musicSrc = gameObject.AddComponent<AudioSource>(); musicSrc.loop = true; musicSrc.volume = 0.85f;
        voiceSrc = gameObject.AddComponent<AudioSource>(); voiceSrc.volume = 1f;
        sfxSrc = gameObject.AddComponent<AudioSource>(); sfxSrc.volume = 0.95f;
        BuildUI();
        ShowMenu();
    }

    float fpsAcc; int fpsFrames; float fpsTimer;
    void Update()
    {
        float dt = Time.deltaTime;
        t += dt;
        if (vhsMat != null)
        {
            glitchAmt = Mathf.Max(0, glitchAmt - dt * 1.6f);
            vhsMat.SetFloat("_Strength", 0.45f);
            vhsMat.SetFloat("_Glitch", glitchAmt);
        }
        fpsAcc += dt; fpsFrames++; fpsTimer += dt;
        if (fpsTimer > 0.5f)
        {
            if (fpsLabel != null) fpsLabel.text = Mathf.RoundToInt(fpsFrames / fpsAcc) + " fps";
            fpsAcc = 0; fpsFrames = 0; fpsTimer = 0;
        }
        if (mode == "menu") UpdateMenu(dt);
        else
        {
            UpdatePlayer(dt);
            UpdateChapter(dt);
            float rec = chapterTime;
            if (recLabel != null)
                recLabel.text = "REC ● " + TimeSpan.FromSeconds(rec).ToString(@"hh\:mm\:ss") + "\nPLAY ▶   " + (mode == "ch2" ? "CH.2" : mode == "ch1" ? "CH.1" : "ROLEPLAY");
        }
        UpdateFlares(dt);
        UpdateBolts(dt);
    }
    float chapterTime;

    public void DebugPose(int ch)
    {
        Awake();
        mode = ch == 1 ? "ch1" : "ch2";
        ClearWorld();
        SetupEnvironment(false);
        menuRoot.SetActive(false); panelRoot.SetActive(false);
        hudRoot.SetActive(true); controlsRoot.SetActive(true);
        hasElectro = hasFlare = false; invItems.Clear(); closedDoors.Clear();
        controlsOn = true; flashOn = true;
        BuildPlayer();
        if (ch == 1) { SetupChapter1(); PlacePlayer(new Vector3(0, 0, 20), Mathf.PI); state = "stage"; }
        else { SetupChapter2(); GiveFlare(false); PlacePlayer(new Vector3(0, 0, 20), Mathf.PI); }
        StyleWeapon();
        playerGo.transform.rotation = Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0);
        cam.transform.localRotation = Quaternion.Euler(pitch * Mathf.Rad2Deg, 0, 0);
        if (promptBtn != null) promptBtn.gameObject.SetActive(false);
        fadeImg.color = new Color(0, 0, 0, 0);
        Debug.Log("DEBUGPOSE ch=" + ch + " cam=" + cam.transform.position + " renderers=" + FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length);
    }
    public void ScreenshotPose()
    {
        Awake();
        // pro editor screenshot: menu s vánoční továrnou
        ShowMenu("christmas");
        menuIntro = 1f;
        UpdateMenu(0.016f);
        fadeImg.color = new Color(0, 0, 0, 0);
        Debug.Log("SHOT cam=" + cam.transform.position + " rot=" + cam.transform.eulerAngles + " factory=" + (menuFactory != null) + " renderers=" + FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length);
    }
}

public class VhsPost : MonoBehaviour
{
    public Material mat;
    void OnRenderImage(RenderTexture src, RenderTexture dst)
    {
        if (mat == null) { Graphics.Blit(src, dst); return; }
        Graphics.Blit(src, dst, mat);
    }
}
