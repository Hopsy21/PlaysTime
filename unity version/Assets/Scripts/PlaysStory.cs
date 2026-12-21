using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PlaysGame
{
    // ================= KAPITOLA 1 – THE MEOW =================
    void SetupChapter1()
    {
        LoadMarkers("chapter1_markers");
        LoadMap("Chapter1_merged.glb", false);
        // pódium spotlight
        var spGo = new GameObject("StageSpot");
        spGo.transform.SetParent(worldRoot, false);
        Vector3 meowSpawn = Mk("Meow_Spawn", G(0, 0.6f, 67));
        spGo.transform.position = meowSpawn + new Vector3(0, 7, 4);
        spGo.transform.LookAt(meowSpawn + Vector3.up * 1.2f);
        var sp = spGo.AddComponent<Light>();
        sp.type = LightType.Spot; sp.color = new Color(1f, 0.94f, 0.85f);
        sp.intensity = 26f; sp.range = 20f; sp.spotAngle = 56f; sp.shadows = LightShadows.None;
        meow = MakeCharacter("Meow-porcelain.glb", new Vector3(0, 0.6f, 67));
        meow.position = meowSpawn;
        FaceTowards(meow, meowSpawn + new Vector3(0, 0, 5));
        meowPose = "welcome";
        PlacePlayer(new Vector3(0, 0, -24), Mathf.PI);
        state = "intro";
        controlsOn = false;
        Objective("");
        // interakce
        AddInteract(Mk("Purple_Door_Interact", G(0, 1.2f, 13.2f)), "OPEN", () =>
        {
            OpenDoorUp("Purple_Door", PartsStarting("Purple_Door"), 3.4f);
        });
        AddInteract(Mk("Glass_Door_Interact", G(0, 1, -0.6f)), "OPEN", () =>
        {
            OpenDoorUp("Glass_Front", PartsStarting("Glass_Front"), 4.6f);
        });
        AddInteract(G(-35, 0.6f, 44), "TAKE ELECTRO", () => GiveElectro(true), 3.2f);
        AddInteract(Mk("Door_Interact", G(-33, 1.2f, 57.5f)), "OPEN", () =>
        {
            var dp = new System.Collections.Generic.List<GameObject>();
            dp.AddRange(PartsStarting("Door_HalfOpen"));
            dp.AddRange(PartsStarting("Door_Knob"));
            OpenDoorUp("Door_HalfOpen", dp, 3.2f);
        });
        AddInteract(G(-25.6f, 1.2f, 66), "CRAWL IN", () =>
        {
            SetCrouch(true);
            PlacePlayer(new Vector3(-24.1f, 0.6f, 66), -Mathf.PI / 2);
            Objective("Follow the vent.");
        }, 3f, false);
        AddInteract(G(-29, 0.8f, 38.7f), "PLAY TAPE", () => PlayTape1());
        AddInteract(G(-38.5f, 0.3f, 49), "PICK UP", () =>
        {
            if (!invItems.Contains("MEOW DOSSIER")) invItems.Add("MEOW DOSSIER");
            Toast("NEW ITEM:  MEOW DOSSIER");
            Subtitle("", "Meow dossier... \"never leave her alone in the dark.\"", 4f);
        }, 2.6f);
        foreach (var kv in mk)
        {
            if (kv.Key.StartsWith("FakeDoor_Locked_"))
            {
                var p = kv.Value + Vector3.up * 0.3f;
                AddInteract(p, "LOCKED", () => Subtitle("", "It's locked.", 1.5f), 2.4f, false);
            }
            if (kv.Key.StartsWith("Meow_Sign_Button"))
            {
                var p = kv.Value + Vector3.up * 0.2f;
                AddInteract(p, "PRESS", () => ToggleMeowMusic(), 2.6f, false);
            }
        }
        StartCoroutine(Intro1());
    }
    bool meowMusicOn;
    void ToggleMeowMusic()
    {
        meowMusicOn = !meowMusicOn;
        if (meowMusicOn)
        {
            var c = Clip("Music/meow_theme");
            if (c != null) { musicSrc.clip = c; musicSrc.volume = 0.85f; musicSrc.Play(); }
            Toast("♪ MEOW THEME");
        }
        else { musicSrc.Stop(); Toast("♪ STOP"); }
        shakeAmt = Mathf.Max(shakeAmt, 0.12f);
    }
    IEnumerator Intro1()
    {
        yield return new WaitForSeconds(0.6f);
        Subtitle("", "2006. +Plays Co. ... closed for years.", 3.5f, 0, "01-intro-hrac-1");
        yield return new WaitForSeconds(3.6f);
        Subtitle("", "I have to know what happened in there.", 3f, 0, "02-intro-hrac-2");
        yield return new WaitForSeconds(2.6f);
        controlsOn = true;
        Objective("Find out what happened here.");
        Toast("CHAPTER 1 – THE MEOW");
    }
    void PlayTape1()
    {
        Glitch(0.7f);
        PlaySfx("vhs_pustena", 0.9f);
        if (!invItems.Contains("VHS TAPE #1")) invItems.Add("VHS TAPE #1");
        Toast("▶ PLAY  –  TRAINING TAPE #3");
        Subtitle("TAPE", "Welcome to +Plays Co.! Meet Meow, the star of our stage... she loves new friends.", 5f, 0.4f, "13-kazeta-1");
        Subtitle("TAPE", "Remember: never leave Meow alone in the dark.", 4f, 5.8f, "14-kazeta-2");
    }

    // ================= KAPITOLA 2 – THE BROKEN TWINY =================
    Transform flarePickup;
    void SetupChapter2()
    {
        LoadMarkers("chapter2_markers");
        LoadMap("Chapter2_merged.glb", true);
        // schovat originální Flare MK z mapy (bere se z bedny na začátku)
        foreach (var go in PartsStarting("FlareMK_"))
            if (!go.name.StartsWith("FlareMK_Pedestal") && !go.name.StartsWith("FlareMK_Sign"))
                go.SetActive(false);
        GiveElectro(false);
        // bedna s Flare MK
        Vector3 fp = G(1.6f, 0, 7);
        Box(fp + Vector3.up * 0.45f, new Vector3(1f, 0.9f, 0.8f), new Color(0.42f, 0.29f, 0.16f));
        var fres = GlbLoader.Load("Models/W2_FlareMK.glb", worldRoot);
        flarePickup = fres.root.transform;
        flarePickup.position = fp + Vector3.up * 1.05f;
        flarePickup.rotation = Quaternion.Euler(0, 35, 70);
        flarePickup.localScale = Vector3.one * 2.2f;
        AddLight(fp + Vector3.up * 1.3f, new Color(1f, 0.48f, 0.16f), 8f, 3f);
        AddInteract(fp + Vector3.up * 1.1f, "TAKE FLARE MK", () =>
        {
            if (flarePickup != null) flarePickup.gameObject.SetActive(false);
            GiveFlare(true);
        }, 3.2f);
        for (int i = 1; i <= 3; i++)
        {
            int idx = i;
            if (mk.TryGetValue("FlareAmmo_" + i + "_Pickup", out var p))
                AddInteract(p + Vector3.up * 0.3f, "PICK UP", () =>
                {
                    HideParts("FlareAmmo_" + idx + "_");
                    flareAmmo += 2; UpdateAmmo(); Toast("+2 FLARE");
                }, 2.6f);
        }
        HideParts("Fuse_Item"); // žádná pojistková mechanika – dveře otevírá taser
        AddInteract(Mk("Fuse_Door_Interact", G(0, 1.5f, 139.4f)), "SHOOT WITH ELECTRO ⚡", () => Subtitle("", "Shoot the door with ELECTRO and it will slide up.", 2.5f), 3.2f, false);
        AddInteract(G(9, 0.85f, 97.3f), "PLAY TAPE", () =>
        {
            if (!invItems.Contains("VHS TAPE #2")) invItems.Add("VHS TAPE #2");
            Toast("▶ PLAY  –  TWINY TEST, 1990");
            Subtitle("TAPE", "Twiny test, 1990. Visitor group B. Twiny loves the kids... both heads agree, for once.", 5f);
            Subtitle("TAPE", "Note: do NOT let the Prototype near it. It keeps asking about Twiny.", 4.5f, 5.3f);
        });
        foreach (var kv in mk)
            if (kv.Key.StartsWith("FakeDoor_Locked_"))
            {
                var p = kv.Value + Vector3.up * 0.3f;
                AddInteract(p, "LOCKED", () => Subtitle("", "It's locked.", 1.5f), 2.4f, false);
            }
        // Twiny kamarád (skrytý do události)
        twinyFriend = MakeCharacter("Twiny_Classic.glb", new Vector3(-1.5f, 0, 14), 0.62f);
        twinyFriend.gameObject.SetActive(false);
        PlacePlayer(new Vector3(0.5f, 0, 4.6f), Mathf.PI + 0.35f);
        pitch = -0.18f;
        state = "start";
        controlsOn = true;
        Objective("Take the Flare MK.");
        Toast("CHAPTER 2 – THE BROKEN TWINY");
        Subtitle("", "The generators are running again... the door is open.", 3.5f, 0.3f, "18-ch2-01");
        Subtitle("", "Smells like burnt plastic in here.", 3f, 4.2f, "18-ch2-02");
    }
    void FuseBox()
    {
        if (fuseDone) return;
        // pojistka se nehledá – dveře otevírá taser
        fuseDone = true;
        invItems.Remove("FUSE");
        PlaySfx("vhs_zap", 1f);
        Sparks(Mk("Fuse_Box_Interact", G(4.6f, 1.5f, 139.4f)), new Color(1f, 0.88f, 0.29f), 30);
        shakeAmt = Mathf.Max(shakeAmt, 0.4f);
        OpenDoorUp("Fuse_Door", PartsStarting("Fuse_Door"), 3.4f);
        Objective("Reach the train station.");
        SaveCheckpoint("fuse");
    }
    void CloseShutter(int i)
    {
        string key = "ClosingDoor_" + i;
        if (closedDoors.Contains(key)) return;
        closedDoors.Add(key);
        var parts = new List<GameObject>();
        parts.AddRange(PartsStarting(key + "_Shutter"));
        parts.AddRange(PartsStarting(key + "_Stripe"));
        if (parts.Count == 0) return;
        float drop = 0;
        foreach (var p in parts)
            foreach (var r in p.GetComponentsInChildren<MeshRenderer>())
                drop = Mathf.Max(drop, r.bounds.min.y);
        PlaySfx("vhs_klik", 1f);
        StartCoroutine(ShutterCo(parts, drop));
    }
    IEnumerator ShutterCo(List<GameObject> parts, float drop)
    {
        yield return SlideParts(parts, Vector3.down * drop, 0.45f, false);
        PlaySfx("vhs_zap", 0.9f);
        shakeAmt = Mathf.Max(shakeAmt, 0.6f);
        Glitch(0.4f);
        Subtitle("", "The door slammed shut behind me!", 2.5f, 0.3f, "18-ch2-09");
    }

    // ================= update kapitol =================
    void UpdateChapter(float dt)
    {
        chapterTime += dt;
        shotCd = Mathf.Max(0, shotCd - dt);
        charT += dt;
        if (playerGo == null) return;
        Vector3 pp = playerGo.transform.position;
        float gz = -pp.z; // zpět do Godot Z
        if (mode == "ch1") UpdateCh1(dt, pp, gz);
        else if (mode == "ch2") UpdateCh2(dt, pp, gz);
        else if (mode == "roleplay" && roleChar != null)
        {
            roleChar.position = new Vector3(roleChar.position.x, Mathf.Abs(Mathf.Sin(charT * 2f)) * 0.05f, roleChar.position.z);
            FaceTowards(roleChar, pp);
        }
        AnimateCharacters(dt);
    }

    void UpdateCh1(float dt, Vector3 pp, float gz)
    {
        switch (state)
        {
            case "intro":
                if (Vector3.Distance(pp, Mk("Meow_Cutscene_Trigger", G(0, 0, 52))) < 7f)
                {
                    state = "stage";
                    PlaySfx("stinger", 0.9f); Glitch(0.4f);
                    Subtitle("", "That's... Meow. The star of the show.", 3f, 0, "03-podium-hrac");
                    Objective("Look around the factory.");
                }
                break;
            case "stage":
                if (Vector3.Distance(pp, Mk("Zone_Purple_Trigger", G(-33, 0, 30))) < 7f)
                {
                    state = "gone";
                    if (meow != null) meow.gameObject.SetActive(false);
                }
                break;
            case "gone":
                if (!visitedFar && Vector3.Distance(pp, Mk("Meow_Spawn", G(0, 0.6f, 67))) < 14f)
                {
                    visitedFar = true;
                    PlaySfx("stinger", 0.9f); Glitch(0.8f);
                    Subtitle("", "Wait... where did it go?", 3f, 0, "04-prazdne-podium-hrac");
                    Subtitle("MEOW", "(whisper) Where are you going, friend?", 3.5f, 3.4f, "05-meow-septani");
                }
                break;
            case "electro":
                {
                    Vector3 peek = Mk("Meow_Peek_Behind_Door", G(-33, 0, 59.5f));
                    if (Vector3.Distance(pp, peek) < 11f && gz < 57.5f && meow != null)
                    {
                        state = "peek"; peekT = 0;
                        meow.gameObject.SetActive(true);
                        meow.position = peek + new Vector3(0.9f, 0, -0.6f);
                        meowPose = "peek";
                        FaceTowards(meow, pp);
                        Subtitle("MEOW", "Peekaboo... I see you.", 3f, 0, "06-meow-vykukovani");
                    }
                }
                break;
            case "peek":
                peekT += dt;
                if (meow != null) FaceTowards(meow, pp);
                if (peekT > 3.5f || (meow != null && Vector3.Distance(pp, meow.position) < 5f))
                {
                    state = "after_peek";
                    PlaySfx("stinger", 0.9f); Glitch(0.5f);
                    if (meow != null) meow.gameObject.SetActive(false);
                    Subtitle("", "It moved. It's watching me...", 3f, 0, "07-hrac-sleduje");
                    Objective("Follow the vent.");
                }
                break;
            case "after_peek":
                if (Vector3.Distance(pp, Mk("Vent_Crawl_End", G(-16, 0.6f, 82.5f))) < 2.5f)
                {
                    state = "vent_done";
                    SetCrouch(false);
                    Objective("Find a way out.");
                    Subtitle("", "Too quiet. Way too quiet...", 3f, 0, "08-hrac-ventilace");
                    SaveCheckpoint("vent");
                }
                break;
            case "vent_done":
                if (Vector3.Distance(pp, Mk("BossFight_Trigger", G(-16, 0, 86))) < 4.5f) StartBoss1();
                break;
            case "boss":
                Boss1(dt, pp);
                break;
        }
    }
    void StartBoss1()
    {
        state = "boss"; hits = 0;
        if (crouch) SetCrouch(false);
        if (meow != null)
        {
            meow.gameObject.SetActive(true);
            meow.position = Mk("Boss_Spawn", G(-10, 0, 96));
            FaceTowards(meow, playerGo.transform.position);
        }
        meowPose = "stand"; stun = 1.6f;
        PlaySfx("stinger", 1f); Glitch(1f);
        Subtitle("MEOW", "You left me alone... in the dark.", 3f, 0, "09-meow-souboj-zacatek");
        Objective("Stun Meow with ELECTRO!  (0/3)");
    }
    void Boss1(float dt, Vector3 pp)
    {
        if (meow == null) return;
        if (stun > 0) { stun -= dt; if (stun <= 0) meowPose = "chase"; return; }
        Vector3 to = pp - meow.position; to.y = 0;
        FaceTowards(meow, pp);
        float spd = 2.5f + hits * 0.45f;
        meow.position += to.normalized * spd * dt;
        if (to.magnitude < 1.3f) { state = "dead"; DeathScreen("meow", 1); }
    }
    void HitMeow()
    {
        hits++;
        Sparks(meow.position + Vector3.up * 1.4f, new Color(0.37f, 0.86f, 0.94f), 40);
        FlashScreen(new Color(0.6f, 0.95f, 1f, 0.35f));
        PlaySfx("electro_crackle", 1f);
        Glitch(0.7f);
        if (hits >= 3) { WinChapter1(); return; }
        stun = 3f; meowPose = "stunned";
        Objective("Stun Meow with ELECTRO!  (" + hits + "/3)");
        Subtitle("MEOW", hits == 1 ? "Ow... that tickles!" : "STOP IT!", 2.2f, 0, hits == 1 ? "10-meow-zasah-1" : "11-meow-zasah-2");
    }
    void WinChapter1()
    {
        state = "end";
        meowPose = "defeated";
        shakeAmt = 1f;
        FlashScreen(new Color(0.85f, 0.97f, 1f, 0.8f));
        PlaySfx("meow_scream", 0.9f);
        Subtitle("MEOW", "I... can't... move...", 3.5f, 0, "12-meow-ztuhnuti");
        if (meow != null)
        {
            Sparks(meow.position + Vector3.up * 1.4f, new Color(0.75f, 0.95f, 1f), 60);
            MakeBolt(meow.position + Vector3.up * 2.6f, meow.position + Vector3.up * 0.4f, Color.white, 0.03f);
        }
        PlayerPrefs.SetInt("chapter1_done", 1); PlayerPrefs.Save();
        StartCoroutine(Win1Co());
    }
    IEnumerator Win1Co()
    {
        yield return new WaitForSeconds(3.6f);
        EndCard("CHAPTER 1", "THE MEOW", "To be continued in Chapter 2 – The Broken Twiny", () => StartChapter(2));
    }

    void UpdateCh2(float dt, Vector3 pp, float gz)
    {
        if (state == "flare" && hintDone && twinyFriend != null && !twinyFriend.gameObject.activeSelf)
            StartCoroutine(TwinyFriendCo());
        if (state == "twiny_gone" && gz > 142 && !burnDone)
        {
            burnDone = true;
            StartCoroutine(TwinyBurnCo());
        }
        if ((state == "twiny_gone" || state == "twiny_seen") && gz > 190) StartBoss2();
        for (int i = 1; i <= 3; i++)
        {
            string k = "ClosingDoor_" + i + "_Trigger";
            if (mk.TryGetValue(k, out var tp) && !closedDoors.Contains("ClosingDoor_" + i) &&
                Vector3.Distance(pp, tp) < 2.5f)
                CloseShutter(i);
        }
        if (state == "boss") Boss2(dt, pp);
    }
    IEnumerator TwinyFriendCo()
    {
        state = "twiny_seen";
        twinyFriend.gameObject.SetActive(true);
        twinyFriend.position = G(-1.5f, 0.05f, 14);
        FaceTowards(twinyFriend, playerGo.transform.position);
        AddLight(G(-1.5f, 2.5f, 15), new Color(1f, 0.6f, 0.85f), 14f, 7f);
        Glitch(0.5f);
        Subtitle("TWINY", "Wait... I know you! You were here before... in 1990!", 4f, 0, "18-ch2-03");
        Subtitle("TWINY", "Everyone else is gone. But you came back. I'll help you!", 4f, 4.2f, "18-ch2-04");
        Subtitle("TWINY", "The train at the station still works. Go, I'll meet you there!", 4f, 8.6f, "18-ch2-05");
        Objective("Reach the train station.");
        yield return new WaitForSeconds(12.5f);
        Vector3[] path = { G(-11, 0, 17), G(-11, 0, 24), G(0, 0, 36), G(0, 0, 41) };
        foreach (var target in path)
        {
            while (twinyFriend != null && Vector3.Distance(twinyFriend.position, target) > 0.4f)
            {
                FaceTowards(twinyFriend, target);
                twinyFriend.position = Vector3.MoveTowards(twinyFriend.position, target, 1.9f * Time.deltaTime);
                yield return null;
            }
        }
        if (twinyFriend != null) twinyFriend.gameObject.SetActive(false);
        if (state == "twiny_seen") state = "twiny_gone";
    }
    IEnumerator TwinyBurnCo()
    {
        PlaySfx("stinger", 1f); shakeAmt = 0.7f; Glitch(1f);
        var fl = AddLight(G(0, 3, 166), new Color(1f, 0.35f, 0.06f), 90f, 24f);
        StartCoroutine(FadeLight(fl, 3f));
        Subtitle("TWINY", "No... NO! Get away from me! Not the fire!", 3.2f, 0, "18-ch2-06");
        Subtitle("???", "You were never supposed to help it.", 3.5f, 3.4f, "18-ch2-07");
        Subtitle("", "Twiny?! I have to get to that train!", 3f, 7.4f, "18-ch2-08");
        yield return null;
    }
    void StartBoss2()
    {
        state = "boss"; twinyHits = 0;
        if (weapon != "flare") SwitchTo("flare", false);
        CloseShutter(3);
        twiny = MakeCharacter("Twiny_Crawl_OneLeg.glb", new Vector3(-14, 0, 194), 0.62f);
        twiny.position = G(-14, 0, 194);
        AddLight(twiny.position + Vector3.up, new Color(1f, 0.23f, 0.06f), 12f, 5f, twiny);
        twinyStun = 2.5f;
        PlaySfx("stinger", 1f); Glitch(1f); shakeAmt = 0.9f;
        Subtitle("TWINY", "You left me... He burned me... because of YOU!", 3.8f, 0, "18-ch2-11");
        Subtitle("TWINY", "Now we are both broken. Isn't that fun?", 3.2f, 4f, "18-ch2-12");
        flareAmmo = Mathf.Max(flareAmmo, 8); UpdateAmmo();
        Vector3 cratePos = G(8, 0, 192);
        Box(cratePos + Vector3.up * 0.4f, new Vector3(1.2f, 0.8f, 0.9f), new Color(0.63f, 0.23f, 0.09f));
        AddLight(cratePos + Vector3.up * 0.9f, new Color(1f, 0.54f, 0.16f), 10f, 4f);
        AddInteract(cratePos + Vector3.up * 0.8f, "TAKE FLARES", () =>
        {
            flareAmmo = Mathf.Min(flareAmmo + 6, 12); UpdateAmmo(); Toast("+6 FLARE");
        }, 2.8f, false);
        Objective("Hit Twiny with the FLARE MK!  (0/20)");
    }
    void Boss2(float dt, Vector3 pp)
    {
        if (twiny == null) return;
        if (twinyStun > 0) { twinyStun -= dt; return; }
        Vector3 to = pp - twiny.position; to.y = 0;
        FaceTowards(twiny, pp);
        float spd = 1.5f + twinyHits * 0.07f;
        Vector3 np = twiny.position + to.normalized * spd * dt;
        np.x = Mathf.Clamp(np.x, -24, 24);
        np.z = Mathf.Clamp(np.z, -198f, -187.5f);
        np.y = Mathf.Abs(Mathf.Sin(charT * 5f)) * 0.08f;
        twiny.position = np;
        if (to.magnitude < 1.4f) { state = "dead"; DeathScreen("twiny", 2); }
    }
    bool FlareHitCheck(Vector3 pos)
    {
        if (mode != "ch2" || state != "boss" || twiny == null || twinyStun > 0.6f) return false;
        if (Vector3.Distance(pos, twiny.position + Vector3.up * 0.6f) > 1.9f) return false;
        twinyHits++;
        twinyStun = 1.1f;
        Sparks(pos, new Color(1f, 0.69f, 0.38f), 30);
        Glitch(0.4f);
        string[] lines = { "AAAH! It burns again!", "Stop it! STOP IT!", "Why are you doing this?!", "I wanted to help you!" };
        if (twinyHits % 4 == 0)
        {
            int li = (twinyHits / 4) % lines.Length;
            Subtitle("TWINY", lines[li], 2.2f, 0, "18-ch2-" + (13 + li));
        }
        Objective("Hit Twiny with the FLARE MK!  (" + twinyHits + "/20)");
        if (twinyHits >= 20) WinChapter2();
        return true;
    }
    void WinChapter2()
    {
        state = "won";
        if (twiny != null)
        {
            twiny.rotation = Quaternion.Euler(0, twiny.rotation.eulerAngles.y, 80);
            Sparks(twiny.position + Vector3.up * 0.4f, new Color(0.6f, 0.6f, 0.65f), 36);
        }
        Subtitle("TWINY", "I... just... wanted... a friend...", 3.8f, 0, "18-ch2-17");
        StartCoroutine(Win2Co());
    }
    IEnumerator Win2Co()
    {
        yield return new WaitForSeconds(4f);
        state = "board";
        Objective("Board the train.");
        AddInteract(G(3.5f, 1.2f, 197.6f), "BOARD TRAIN", () => StartCoroutine(TrainEndingCo()), 4.2f);
        SaveCheckpoint("train");
    }
    IEnumerator TrainEndingCo()
    {
        state = "end";
        controlsOn = false;
        controlsRoot.SetActive(false);
        yield return FadeTo(1, 0.8f);
        // kabina + nekonečný tunel
        var cabin = new GameObject("Cabin").transform;
        cabin.SetParent(worldRoot, false);
        cabin.position = new Vector3(0, -400, 0);
        var matCol = new Color(0.29f, 0.23f, 0.19f);
        var seatCol = new Color(0.48f, 0.12f, 0.16f);
        Box(cabin.position + new Vector3(0, -0.1f, 0), new Vector3(14, 0.2f, 3.2f), matCol, cabin);
        Box(cabin.position + new Vector3(0, 3f, 0), new Vector3(14, 0.2f, 3.2f), matCol, cabin);
        foreach (float zz in new[] { -1.6f, 1.6f })
        {
            Box(cabin.position + new Vector3(0, 0.5f, zz), new Vector3(14, 1f, 0.1f), matCol, cabin);
            Box(cabin.position + new Vector3(0, 2.7f, zz), new Vector3(14, 0.6f, 0.1f), matCol, cabin);
            for (int x = -6; x <= 6; x += 3)
                Box(cabin.position + new Vector3(x, 0.45f, zz * 0.7f), new Vector3(1.2f, 0.5f, 0.6f), seatCol, cabin);
        }
        var cabinLamp = AddLight(cabin.position + new Vector3(0, 2.7f, 0), new Color(1f, 0.9f, 0.69f), 16f, 11f, cabin);
        var rings = new List<Transform>();
        for (int i = 0; i < 24; i++)
        {
            var r = new GameObject("Ring").transform;
            r.SetParent(worldRoot, false);
            r.position = cabin.position + new Vector3(-60 + i * 5f, 0, 0);
            foreach (int side in new[] { -1, 1 })
                Box(r.position + new Vector3(0, 1.8f, side * 3.2f), new Vector3(4.6f, 5, 0.4f), new Color(0.16f, 0.16f, 0.19f), r, 0, false);
            Box(r.position + new Vector3(0, 4.4f, 0), new Vector3(4.6f, 0.4f, 6.8f), new Color(0.16f, 0.16f, 0.19f), r, 0, false);
            if (i % 3 == 0)
                Box(r.position + new Vector3(0, 3.2f, 2.95f), new Vector3(0.6f, 0.15f, 0.15f), new Color(1f, 0.81f, 0.44f), r, 2.4f, false);
            rings.Add(r);
        }
        if (cc != null) cc.enabled = false;
        playerGo.transform.position = cabin.position + Vector3.up * 0.05f;
        yaw = Mathf.PI / 2; pitch = 0;
        if (gunCurrent != null) gunCurrent.SetActive(false);
        if (flashLight != null) flashLight.enabled = false;
        yield return FadeTo(0, 1f);
        Subtitle("", "It's moving... where does this tunnel even go?", 3.8f, 0.6f, "18-ch2-18");
        float speed = 0;
        float el = 0;
        bool saidFast = false, saidBrakes = false;
        while (el < 16f)
        {
            el += Time.deltaTime;
            speed = el < 5 ? Mathf.Lerp(0, 12, el / 5f) : el < 12 ? Mathf.Lerp(12, 45, (el - 5) / 7f) : Mathf.Lerp(45, 90, (el - 12) / 4f);
            if (el > 5 && !saidFast) { saidFast = true; Subtitle("", "It's going faster... too fast!", 3.2f, 0, "18-ch2-19"); }
            if (el > 12 && !saidBrakes) { saidBrakes = true; Subtitle("", "The brakes don't work! HOLD ON!", 2.8f, 0, "18-ch2-20"); }
            foreach (var r in rings)
            {
                r.position += Vector3.right * speed * Time.deltaTime;
                if (r.position.x > 60) r.position -= Vector3.right * 120f;
            }
            float s = speed / 90f;
            shakeAmt = s * 0.55f;
            if (UnityEngine.Random.value < s * 0.12f) cabinLamp.intensity = UnityEngine.Random.value * 14f;
            yield return null;
        }
        // vykolejení
        Glitch(1f);
        FlashScreen(new Color(1f, 0.85f, 0.6f, 0.9f));
        PlaySfx("vhs_zap", 1f); PlaySfx("stinger", 1f);
        shakeAmt = 1.6f;
        cabin.rotation = Quaternion.Euler(34, 0, 0);
        yield return new WaitForSeconds(0.5f);
        foreach (var r in rings) r.gameObject.SetActive(false);
        yield return FadeTo(1, 1.5f);
        PlayerPrefs.SetInt("chapter2_done", 1); PlayerPrefs.Save();
        EndCard("CHAPTER 2", "THE BROKEN TWINY", "To be continued in Chapter 3 – Sublevel Hopsy", () => ShowMenu());
        fadeImg.color = new Color(0, 0, 0, 0.35f);
    }

    // ---------- procedurální animace postav ----------
    void AnimateCharacters(float dt)
    {
        if (meow != null && meow.gameObject.activeSelf)
        {
            float bob = 0, lean = 0;
            if (meowPose == "chase") bob = Mathf.Abs(Mathf.Sin(charT * 9f)) * 0.07f;
            else if (meowPose == "welcome" || meowPose == "stand") bob = Mathf.Sin(charT * 1.7f) * 0.02f;
            else if (meowPose == "peek") lean = 14f;
            else if (meowPose == "stunned") lean = Mathf.Sin(charT * 47f) * 2.5f;
            float baseY = state == "stage" || state == "intro" ? Mk("Meow_Spawn", G(0, 0.6f, 67)).y : meow.position.y;
            if (meowPose != "defeated")
                meow.position = new Vector3(meow.position.x, (state == "boss" ? 0 : baseY) + bob, meow.position.z);
            var e = meow.rotation.eulerAngles;
            meow.rotation = Quaternion.Euler(meowPose == "defeated" ? 26f : 0, e.y, lean);
            if (meowPose == "welcome" && playerGo != null) FaceTowards(meow, playerGo.transform.position);
        }
        if (twinyFriend != null && twinyFriend.gameObject.activeSelf)
        {
            twinyFriend.position = new Vector3(twinyFriend.position.x, Mathf.Abs(Mathf.Sin(charT * 6f)) * 0.04f, twinyFriend.position.z);
        }
        if (flarePickup != null && flarePickup.gameObject.activeSelf)
        {
            flarePickup.Rotate(0, dt * 60f, 0, Space.World);
            flarePickup.position = G(1.6f, 1.05f + Mathf.Sin(charT * 2.4f) * 0.06f, 7);
        }
    }
}
