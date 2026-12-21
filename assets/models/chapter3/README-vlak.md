# Chapter 3 – předek s vlakem (vyjmutý z poškozené mapy)

Soubor: `Chapter3_TrainFront.glb` (1,9 MB, 490 pojmenovaných uzlů, 470 meshů, ~7 000 trojúhelníků, 22 materiálů, 8 embedded textur)

## Co bylo poškozené na původní mapě
Původní `Chapter3_FULL.glb` (9,3 MB, 1848 uzlů, mapa dlouhá přes 360 m) má několik problémů:
- žádný mesh nemá normály (jen POSITION, část má UV) – osvětlení v Godotu pak vypadá ploše/černě,
- marker `Train_Arrival_Path_3` nemá žádnou transformaci,
- havarované vozy jsou silně natočené a částečně zapadlé pod podlahu/stěny haly (vrak je záměrně rozbitý, ale části vozu 1 sahají až 7,7 m pod podlahu),
- v přední hale plavou ve vzduchu skalní úlomky (Rock_Shard) a trosky,
- zbytek mapy (laboratoř, důl, útes, dvůr…) je jeden obří celek, který se špatně edituje a zatěžuje telefon.

## Co je vyjmuté
Jen přední část mapy (uzly 0–489, souřadnice z přibližně −40 až +36):
- příjezdový tunel (Arrival_Tunnel) s kolejemi – kolejnice rovně v ose x = ±0,7, 78 pražců srovnaných kolmo,
- hala s podlahou, stěnami, stropem a zářivkami,
- celý havarovaný vlak: 3 vozy `Crashed_Car_1/2/3` včetně sedadel, dveří, kol, madel a graffiti,
- trosky kolem vraku (rozbitá sedadla, panely, sklo, uvolněná kola, ohnuté kolejnice, utržené spřáhlo, suť a skalní úlomky),
- markery `Player_Spawn`, `Chapter3_Start_After_Crash`, `Train_Crash_Point`, `Train_Arrival_Path_1–4`, dveře a vnitřky vozů,
- drobnosti u startu: taser baterie, poznámka, hasicí přístroj, alarm.

Zbytek poškozené mapy (z > 36, další místnosti, laboratoř, důl, útes, dvůr, plakáty na konci) v souboru není.

## Opravy při vyjmutí
- Doplněny ploché normály ke všem meshům (lepší světlo v Godotu/Unity).
- Markeru `Train_Arrival_Path_3` doplněna chybějící transformace (pozice 0,0,0 mezi body 2 a 4).
- Názvy částí, pozice, materiály i textury zachovány beze změny; vlak zůstal jako vrak po nehodě, nic se nepřestavovalo.

## Použití v Godotu (Chapter 3)
1. Zkopíruj `Chapter3_TrainFront.glb` do `assets/models/chapter3/` (už tam je v repu).
2. Vlož ho do scény kapitoly 3 jako začátek po nehodě; hráč se objeví na `Player_Spawn` (4, 0, 6), cíl dál vede kolem vraku.
3. Kolize přidej v Godotu (StaticBody3D / trimesh jen na podlahu, stěny a vozy), markery použij pro spawn, triggery a příjezd vlaku.
4. Na předek navazují díly Chapter3_CaveHole / Cave / Prison / Elevator / Lab (Sub-level 3 laboratory) ze složky chapter3.

Náhledy: `vlak-predek-nahled.png` (hala bez stropu, vrak vlaku), `cela-mapa-nahled.png` (celá původní mapa pro srovnání).
