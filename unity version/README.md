# PlaysTime – Unity version ⚡

Unity verze hry PlaysTime (Unity 6000.0.23f1, Android). Používá vlastní assety
z Godot verze v tomto repozitáři (mapy, postavy Meow/Twiny/Hopsy, sezónní
továrna, hlasy, zvuky, hudba, logo).

## Co obsahuje

- Hlavní menu se sezónní továrnou (Vánoce / Halloween / Nový rok / Velikonoce,
  přepínání tlačítkem SEASON, výchozí podle data), jedoucí auto, sníh, hvězdy
- Výběr kapitol: Chapter 1 The Meow a Chapter 2 The Broken Twiny hratelné,
  Chapter 3 Sub Level: Hopsy a Chapter 4 jako Coming Soon
- Roleplay výběr postavy (Meow / Twiny / Hopsy / Broken Hopsy)
- Zbraně Electro (taser) a Flare MK, přepínání zbraní (SWITCH), munice
- **Všechny dveře a rolety se vysunou nahoru, když na ně hráč střelí taserem
  (Electro). Žádná pojistková mechanika – pojistka se nehledá a nic
  neblokuje postup; i dveře na konci playroomu otevře taser.**
- HUD s cíli, titulky s hlasy, VHS REC overlay a VHS/analog post shader
  (tracking, RGB split, scanlines, šum, vinětace), mlha, světla, emissive
- Dotykové ovládání: joystick + rozhlížení, JUMP / CROUCH / LIGHT / FLARE,
  svítilna míří přesně podle kamery
- Checkpointy (PlayerPrefs), pause menu, death screen, end cardy

## Build

Otevřít složku `unity version` v Unity 6000.0.23f1 (Android modul).
Scéna se generuje kódem (`Assets/Editor/BuildPlays.cs` – `ExportAndroid`),
hra je celá v `Assets/Scripts/Plays*.cs`, modely se načítají za běhu
z `Assets/Resources/Models/*.glb.bytes` vlastním GLB loaderem.

APK: package `com.hoppyhopsy21.playstimeunity`, verze 1.0, minSdk 24,
landscape, armeabi-v7a (Mono).

## Známé limity (není 1:1 s Godot verzí)

- Postavy nemají kosterní animace (modely je nemají), pohybují se procedurálně
- Kapitola 2 začíná u bedny s Flare MK (bez úvodní cutscény v generátorovně)
- VHS kazety jsou titulky, ne video; inventář je jen seznam v pause menu
- Kapitoly 3 a 4 jsou Coming Soon, roleplay postava stojí u hráče
