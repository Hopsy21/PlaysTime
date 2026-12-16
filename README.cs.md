# PlaysTime

🇬🇧 [English](README.md) · 🇨🇿 Česky

Mobilní hororová hra pro Android (Godot 4.3) z továrny na hračky **+Plays Co.**, která byla založená roku 1979. Hráč se do ní vrací v roce 2006, kdy už je továrna léta zavřená.

Autoři: **SELESTIA** · ORIGINAL BY **UNI & CREATE AND BUILD (UnnicPlay)**

## Kapitoly
- **Kapitola 1 – The Meow**
  - Intro při vstupu do budovy, Meow na pódiu a vykukující ze dveří.
  - Zbraň Electro a VHS kazeta pouštěná na staré televizi.
  - Dokument o Meow, boss fight na 3 zásahy a porážka, kdy Meow zčerná a kouří se z něj.
- **Kapitola 2 – The Broken Twiny**
  - Vstup přes generátorovnu a Flare MK s přepínáním dvou zbraní (⇄ SWITCH).
  - Twiny, který si hráče pamatuje z roku 1990.
  - Pojistkový puzzle, zavírací rolety a VHS kazeta #2.
  - Boss u vlaku: lezoucí Twiny, 20 zásahů Flare MK.
  - Jízda nekonečným tunelem a vykolejení.
- Kapitola 3 – Sublevel Hopsy *(připravuje se)*

## Co hra umí
- Jazyky: angličtina, čeština, němčina, ruština, španělština (`lang/translations.csv`).
- Retro ovládání: arkádový joystick a tlačítka ve stylu VHS. Dále baterka, skok, přikrčení, inventář s prohlídkou předmětů ve 3D a checkpointy.
- Death screen: černá obrazovka, kde k hráči mluví postava, s hlasy a titulky.
- Renderer `gl_compatibility`, aby hra běžela i na slabších telefonech.

## Sestavení APK
Po každé změně se APK sestaví automaticky na GitHub Actions (workflow `.github/workflows/apk.yml`). Ručně ho spustíš přes **Actions → PlaysTime – APK → Run workflow**. Hotové APK stáhneš z běhu v části **Artifacts → playstime-apk**.

**Podpis:** podpisový klíč ani heslo v repozitáři nejsou. Ve **Settings → Secrets and variables → Actions** nastav:
- `PLAYSTIME_KEYSTORE_BASE64`: soubor `playstime_release.keystore` převedený do base64,
- `PLAYSTIME_KEYSTORE_USER`: `playstime`,
- `PLAYSTIME_KEYSTORE_PASSWORD`: heslo ke klíči.

Bez nich se APK podepíše dočasným klíčem a nepůjde nainstalovat přes starší verzi hry.

## Otevření v Godotu
1. Nainstaluj **Godot 4.3**.
2. Přes *Import* otevři `project.godot`.
3. Hru spustíš klávesou **F5**.
