# PlaysTime Chapter 3 – laboratoř, jeskyně a skalní útvary v2

Upravené modely podle náhledů, které se Míšovi líbily. **Žádné nové potvory ani bytosti** – v Chapter 3 jsou jen známé PlaysTime postavy (Meow, Twiny, Hopsy, Robo Dog, Prototype). V kapslích laboratoře jsou siluety těchto postav, jeskynní útvary jsou jen skály, krápníky, krystaly a průchody.

## Modely
- `modely/Chapter3_Lab.glb` – creepy laboratoř Lab Level 3: 6 kapslí se siluetami známých postav (jedna rozbitá, stopy od ní), operační stoly, monitory s grafy, kabely, blikající/emissive světla, nápisy LAB LEVEL 3 a DO NOT OPEN, dveře `Door_SlideUp_Taser_Main` (vysunou se nahoru taserem, žádné pojistkové dveře).
- `modely/Chapter3_Cave.glb` – jeskynní tunel s kolejemi, vrakem vlaku, krápníky, kalužemi, krystalovými shluky, dřevěnými výztuhami a průchodem k laboratoři, dveře `Door_SlideUp_Taser_LabEntrance`.
- `modely/utvary/Utvar_KrapnikoveSloupy.glb` – krápníkové sloupy (stalagmity + stalaktity).
- `modely/utvary/Utvar_KamennyOblouk.glb` – kamenný oblouk / průchod.
- `modely/utvary/Utvar_KrystalovyShluk.glb` – svítící krystalový shluk s kaluží.
- `modely/utvary/Utvar_SkalniStenaPruchod.glb` – skalní stěna s úzkým průchodem a kolejemi.

Všechny části jsou pojmenované a editovatelné, poly count je nízký pro Android. Kotvy `Anchor_*` označují spawn/checkpointy/pickupy.

## Náhledy
Ve složce `nahledy/` jsou PNG náhledy laboratoře, jeskyně a každého útvaru zvlášť.

## Použití v Godotu
1. Zkopíruj GLB do `assets/models/chapter3/` (už jsou i v repozitáři PlaysTime).
2. Vlož scénu/model do Chapter 3 scény, přidej kolize (StaticBody3D + CollisionShape3D, u mapy trimesh jen tam, kde je potřeba).
3. Dveře `Door_SlideUp_Taser_*` napoj na taserovou logiku z kapitol 1–2 (zásah Electro = vysunutí nahoru).
4. Emissive materiály kapslí/krystalů/nápisů nech svítit, světla přidej vlastní (v GLB nejsou herní světla).

## Použití v Unity
1. Zkopíruj GLB do `Assets/Models/Chapter3/` a importuj přes glTF importér projektu.
2. Přidej MeshCollider na podlahy/stěny/dveře, dveře animuj posunem nahoru po zásahu taserem.
3. Emissive materiály nech, přidej bodová světla u kapslí a krystalů.

## Limity
Modely jsou stylový základ mapy, ne finální hratelná kapitola: kolize, checkpointy, skripty a animace postav se dodají při implementaci Chapter 3. Siluety v kapslích nejsou plné modely postav.
