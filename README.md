<div align="center">

<img src="assets/ui/logo_plays.jpg" alt="Plays Time logo" width="220" />

<h1>🎬 Plays Time 📼</h1>

<h3><em>Analog horror z opuštěné továrny na hračky · Analog horror from an abandoned toy factory</em></h3>

<p>
  <img src="https://img.shields.io/badge/Godot-4.3-478CBF?style=for-the-badge&logo=godotengine&logoColor=white" alt="Godot 4.3" />
  <img src="https://img.shields.io/badge/Android-APK-3DDC84?style=for-the-badge&logo=android&logoColor=white" alt="Android APK" />
  <img src="https://img.shields.io/badge/Analog-Horror-8B0000?style=for-the-badge" alt="Analog Horror" />
  <img src="https://img.shields.io/badge/VHS-📼-4B0082?style=for-the-badge" alt="VHS" />
</p>

<p>
  <img src="https://img.shields.io/badge/🎄_Christmas-December-C41E3A?style=flat-square" alt="Christmas" />
  <img src="https://img.shields.io/badge/🎃_Halloween-October-FF7518?style=flat-square" alt="Halloween" />
  <img src="https://img.shields.io/badge/🎆_New_Year-January-1E90FF?style=flat-square" alt="New Year" />
  <img src="https://img.shields.io/badge/🐣_Easter-Spring-FFD93D?style=flat-square" alt="Easter" />
</p>

<p><strong>🇬🇧 <a href="#english">English</a> &nbsp;·&nbsp; 🇨🇿 <a href="#cesky">Česky</a> &nbsp;·&nbsp; 📄 <a href="README.cs.md">README.cs.md</a></strong></p>

<blockquote>
  <strong>„You are not alone. Something is learning from you.“</strong><br />
  <em>„Nejsi sám. Něco se od tebe učí.“</em>
</blockquote>

</div>

---

<a id="english"></a>

<h2 align="center">🇬🇧 English</h2>

### 🏭 Welcome back to +Plays

**Plays Time** is an **analog horror game** set in an abandoned toy factory where a mysterious incident occurred in **2006**. You return as a survivor, exploring the ruins of **+Plays** while uncovering the truth behind its living mascots and failed experiments.

The factory of **+Plays Co.** was founded in **1979**. Its toys were supposed to bring children joy — until the experiments began. The deeper you go, the more the factory changes: corridors no longer lead where they should, old VHS tapes show things that were never meant to be recorded, and the mascots remember you.

> 📼 **You are not alone. Something is learning from you.**

Inspired by *Poppy Playtime*, **Plays Time** focuses more on **experimental horror**, an **analog VHS atmosphere**, and **evolving AI-like entities** instead of simple mascots. Every chapter takes you deeper into the factory — and closer to whatever survived inside it.

### 📚 Chapters & modes

| Chapter | Name | Status | What waits inside |
| :---: | --- | :---: | --- |
| **1** | 🐱 **The Meow** | ✅ Playable | Entrance intro, Meow on the stage and peeking out of doors, the Electro gun, a VHS tape on an old TV, Meow's document and a 3-hit boss fight. |
| **2** | 🧸 **The Broken Twiny** | ✅ Playable | Entry through the generator room, the Flare MK with weapon switching (**⇄ SWITCH**), a fuse puzzle, closing shutters, VHS tape #2 and a boss at the train — the crawling Twiny. |
| **3** | 🐰 **Sub Level: Hopsy** | 🚧 In development | Deeper below the factory, where Hopsy is waiting. |
| **4** | ❓ **Coming Soon** | 🔒 Planned | The factory is not finished with you yet. |
| 🎭 | **Roleplay** | 🎮 Mode | Play as the original characters (OCs) of the Plays Time universe. |

### 👁️ Characters

| Character | Who are they? |
| --- | --- |
| 🐱 **Meow** | The porcelain cat of Chapter 1. She watches from the stage, peeks out of doors — and her theme still plays if you press the stage button. |
| 🧸 **Twiny** | The broken rubber mascot of Chapter 2. Twiny remembers the player from **1990**… and crawls after you when the lights go out. |
| 🐰 **Hopsy** | The plush rabbit waiting in the sub-levels of Chapter 3. A variant with an eye patch has already been seen. |
| ➕ **+Play** | The symbol of the factory itself — its logo, its promise, and possibly the thing that is learning from you. |
| 🧍 **The Survivor** | That's you. You escaped the incident of 2006 once. Coming back was your choice… wasn't it? |

### 🎄 The seasonal factory

The factory **changes with the seasons**. The main-menu factory model is replaced by a holiday version during seasonal events:

<div align="center">

| 🎃 Halloween | 🎄 Christmas | 🎆 New Year | 🐣 Easter |
| :---: | :---: | :---: | :---: |
| Pumpkins & spooky lights | Christmas tree & decorations | Fireworks & celebration | Eggs & spring colours |
| `Menu_Factory_Halloween.glb` | `Menu_Factory_Christmas.glb` | `Menu_Factory_NewYear.glb` | `Menu_Factory_Easter.glb` |

</div>

The seasonal models live in [`assets/models/season/`](assets/models/season/). Holiday events can be turned off in **Settings → Graphics**.

### 🎮 Controls (Android)

| Control | Action |
| :---: | --- |
| 🕹️ Retro joystick | Move |
| 👆 Drag on screen | Look around |
| 📼 VHS buttons | Interact / use |
| 🔦 Flashlight button | Turn the flashlight on/off |
| ⬆️ Jump button | Jump |
| ⬇️ Crouch button | Crouch |
| ⇄ **SWITCH** | Switch weapon (Electro ⇄ Flare MK) |
| 🔍 3D inspection | Rotate and examine documents and items |

Progress is saved at **checkpoints** — if a mascot catches you, you return to the last one.

### ✨ Features

- 📼 Analog VHS atmosphere, old TVs and playable tapes
- 🏭 A toy factory that changes the deeper you go
- 👁️ Living mascots and evolving AI-like entities
- 🔫 Two weapons: the **Electro** gun and the **Flare MK**
- 🎄 Seasonal menu factory: Halloween, Christmas, New Year and Easter
- 🌍 Languages: 🇨🇿 Czech · 🇬🇧 English · 🇩🇪 German · 🇪🇸 Spanish · 🇷🇺 Russian
- 📱 Built for Android with **Godot 4.3** (Mobile renderer, 1280×720)

### 📥 Download & build

The Android APK is built automatically by **GitHub Actions** ([`.github/workflows/apk.yml`](.github/workflows/apk.yml)) on every push to `main` (except documentation-only changes) and can also be started manually from the **Actions** tab. The finished APK is available as a build artifact; signed builds use the repository secrets `PLAYSTIME_KEYSTORE_BASE64`, `PLAYSTIME_KEYSTORE_USER` and `PLAYSTIME_KEYSTORE_PASSWORD`.

To open the project locally, use **Godot 4.3** and open [`project.godot`](project.godot). The Android export preset is in [`export_presets.cfg`](export_presets.cfg) (arm64).

---

<a id="cesky"></a>

<h2 align="center">🇨🇿 Česky</h2>

### 🏭 Vítej zpět v +Plays

**Plays Time** je **analogová hororová hra** z opuštěné továrny na hračky, kde v roce **2006** došlo k záhadnému incidentu. Vracíš se jako přeživší a prozkoumáváš ruiny **+Plays**, zatímco odhaluješ pravdu o jejích živých maskotech a nepovedených experimentech.

Továrnu **+Plays Co.** založili v roce **1979**. Její hračky měly dětem přinášet radost — dokud nezačaly experimenty. Čím hlouběji jdeš, tím víc se továrna mění: chodby už nevedou tam, kam by měly, staré VHS kazety ukazují věci, které nikdy neměly být natočeny, a maskoti si tě pamatují.

> 📼 **Nejsi sám. Něco se od tebe učí.**

Hra je inspirovaná *Poppy Playtime*, ale **Plays Time** se víc zaměřuje na **experimentální horor**, **analogovou VHS atmosféru** a **vyvíjející se entity podobné umělé inteligenci** místo obyčejných maskotů. Každá kapitola tě zavede hlouběji do továrny — a blíž k tomu, co v ní přežilo.

### 📚 Kapitoly a režimy

| Kapitola | Název | Stav | Co tě uvnitř čeká |
| :---: | --- | :---: | --- |
| **1** | 🐱 **The Meow** | ✅ Hratelná | Úvod u vstupu, Meow na pódiu a vykukující ze dveří, zbraň Electro, VHS kazeta na staré televizi, dokument o Meow a boss fight na 3 zásahy. |
| **2** | 🧸 **The Broken Twiny** | ✅ Hratelná | Vstup přes generátorovnu, Flare MK s přepínáním zbraní (**⇄ SWITCH**), pojistková hádanka, zavírající se rolety, VHS kazeta č. 2 a boss u vlaku — plazící se Twiny. |
| **3** | 🐰 **Sub Level: Hopsy** | 🚧 Ve vývoji | Hlouběji pod továrnou, kde čeká Hopsy. |
| **4** | ❓ **Coming Soon** | 🔒 Plánovaná | Továrna s tebou ještě neskončila. |
| 🎭 | **Roleplay** | 🎮 Režim | Hraj za originální postavy (OC) ze světa Plays Time. |

### 👁️ Postavy

| Postava | Kdo to je? |
| --- | --- |
| 🐱 **Meow** | Porcelánová kočka z kapitoly 1. Sleduje tě z pódia, vykukuje ze dveří — a její melodie pořád hraje, když stiskneš tlačítko na pódiu. |
| 🧸 **Twiny** | Rozbitý gumový maskot z kapitoly 2. Twiny si hráče pamatuje z roku **1990**… a když zhasnou světla, plazí se za tebou. |
| 🐰 **Hopsy** | Plyšový králík, který čeká v podzemních patrech kapitoly 3. Už byla vidět i jeho varianta s páskou přes oko. |
| ➕ **+Play** | Symbol samotné továrny — její logo, její slib a možná i to, co se od tebe učí. |
| 🧍 **Přeživší** | To jsi ty. Incident v roce 2006 jsi jednou přežil. Vrátit se bylo tvoje rozhodnutí… nebo ne? |

### 🎄 Sezónní továrna

Továrna se **mění podle ročního období**. Model továrny v hlavním menu se během svátků vymění za sváteční verzi:

<div align="center">

| 🎃 Halloween | 🎄 Vánoce | 🎆 Nový rok | 🐣 Velikonoce |
| :---: | :---: | :---: | :---: |
| Dýně a strašidelná světla | Vánoční stromek a výzdoba | Ohňostroj a oslavy | Vajíčka a jarní barvy |
| `Menu_Factory_Halloween.glb` | `Menu_Factory_Christmas.glb` | `Menu_Factory_NewYear.glb` | `Menu_Factory_Easter.glb` |

</div>

Sezónní modely najdeš ve složce [`assets/models/season/`](assets/models/season/). Sváteční události jdou vypnout v **Nastavení → Grafika**.

### 🎮 Ovládání (Android)

| Ovládání | Akce |
| :---: | --- |
| 🕹️ Retro joystick | Pohyb |
| 👆 Tažení po obrazovce | Rozhlížení |
| 📼 VHS tlačítka | Interakce / použití |
| 🔦 Tlačítko baterky | Zapnout/vypnout baterku |
| ⬆️ Tlačítko skoku | Skok |
| ⬇️ Tlačítko skrčení | Skrčení |
| ⇄ **SWITCH** | Přepnutí zbraně (Electro ⇄ Flare MK) |
| 🔍 3D prohlížení | Otáčení a prohlížení dokumentů a předmětů |

Postup se ukládá na **checkpointech** — když tě maskot chytí, vrátíš se k poslednímu z nich.

### ✨ Funkce

- 📼 Analogová VHS atmosféra, staré televize a přehrávatelné kazety
- 🏭 Továrna na hračky, která se mění, čím hlouběji jdeš
- 👁️ Živí maskoti a vyvíjející se entity podobné umělé inteligenci
- 🔫 Dvě zbraně: **Electro** a **Flare MK**
- 🎄 Sezónní továrna v menu: Halloween, Vánoce, Nový rok a Velikonoce
- 🌍 Jazyky: 🇨🇿 čeština · 🇬🇧 angličtina · 🇩🇪 němčina · 🇪🇸 španělština · 🇷🇺 ruština
- 📱 Vytvořeno pro Android v **Godot 4.3** (Mobile renderer, 1280×720)

### 📥 Stažení a sestavení

Android APK se sestavuje automaticky přes **GitHub Actions** ([`.github/workflows/apk.yml`](.github/workflows/apk.yml)) při každém pushi na `main` (kromě změn jen v dokumentaci) a jde spustit i ručně v záložce **Actions**. Hotové APK najdeš jako artifact buildu; podepsané buildy používají repository secrets `PLAYSTIME_KEYSTORE_BASE64`, `PLAYSTIME_KEYSTORE_USER` a `PLAYSTIME_KEYSTORE_PASSWORD`.

Projekt lokálně otevřeš v **Godot 4.3** přes soubor [`project.godot`](project.godot). Exportní preset pro Android je v [`export_presets.cfg`](export_presets.cfg) (arm64).

---

<div align="center">

<h2>🎬 Credits 📼</h2>

<p><strong>SELESTIA</strong> · ORIGINAL BY <strong>UNI &amp; CREATE AND BUILD (UnnicPlay)</strong></p>

<p>🌱 <em>Plays Time vzniklo z nápadu a světa <strong>Uni</strong> — originální postavy, továrna +Plays a její příběh pocházejí z Uniho tvorby (Create and Build / UnnicPlay). Tato hra ten svět převádí do hratelné podoby.</em></p>

<p>🌱 <em>Plays Time was born from the idea and world of <strong>Uni</strong> — the original characters, the +Plays factory and its story come from Uni's work (Create and Build / UnnicPlay). This game brings that world to life in playable form.</em></p>

<p>
  <img src="https://img.shields.io/badge/Fanmade-Unofficial-FF69B4?style=for-the-badge" alt="Fanmade" />
  <img src="https://img.shields.io/badge/Inspired_by-Poppy_Playtime-9400D3?style=for-the-badge" alt="Inspired by Poppy Playtime" />
</p>

<p><sub>Fanmade, unofficial project inspired by Poppy Playtime. Not affiliated with Mob Entertainment.</sub></p>

<h3>📼 <em>See you in the factory…</em> 🏭</h3>

</div>
