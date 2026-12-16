# PlaysTime

🇬🇧 English · 🇨🇿 [Česky](README.cs.md)

A mobile horror game for Android (Godot 4.3) set in the **+Plays Co.** toy factory, founded in 1979. The player returns in 2006, long after the factory was shut down.

Credits: **SELESTIA** · ORIGINAL BY **UNI & CREATE AND BUILD (UnnicPlay)**

## Chapters
- **Chapter 1 – The Meow**
  - Entrance intro, Meow on the stage and peeking out of doors.
  - The Electro gun and a VHS tape played on an old TV.
  - A document about Meow, a 3-hit boss fight and a charred defeat.
  - A working stage button that plays Meow's theme.
- **Chapter 2 – The Broken Twiny**
  - Entry through the generator room and the Flare MK with weapon switching (⇄ SWITCH).
  - Twiny, who remembers the player from 1990.
  - Fuse puzzle, closing shutters and VHS tape #2.
  - Boss at the train: the crawling Twiny, 20 Flare MK hits.
  - A ride through an endless tunnel and a derailment.
- Chapter 3 – Sublevel Hopsy *(in development)*

## Features
- Languages: English (main), Czech, German, Russian, Spanish (`lang/translations.csv`).
- Retro controls: arcade joystick and VHS-style buttons, flashlight, jump, crouch, 3D item inspection and checkpoints.
- Footstep, jump and landing sounds (CC0, OpenGameArt).
- Death screen: a black screen where a character talks to you, with voices and subtitles.
- Holiday menu events (Halloween, Christmas, New Year's Eve, Easter), can be turned off in Settings → Graphics.
- `gl_compatibility` renderer so the game runs on weaker phones.

## Building the APK
Every push builds the APK on GitHub Actions (`.github/workflows/apk.yml`). Run it manually via **Actions → PlaysTime – APK → Run workflow** and download it from **Artifacts → playstime-apk**.

**Signing:** the keystore and password are not in the repository. In **Settings → Secrets and variables → Actions** set:
- `PLAYSTIME_KEYSTORE_BASE64`: `playstime_release.keystore` encoded as base64,
- `PLAYSTIME_KEYSTORE_USER`: `playstime`,
- `PLAYSTIME_KEYSTORE_PASSWORD`: the keystore password.

Without them the APK is signed with a temporary key and can't be installed over an older version.

## Opening in Godot
1. Install **Godot 4.3**.
2. Open `project.godot` via *Import*.
3. Press **F5** to run.
