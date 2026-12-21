# PlaysTime Chapter 3 – v4

Podle Míši: výtahy ano, věznice ano, díra ne. Místo díry pokračuje velikánská jeskyně.
Hopsy věty řeší jiný úkol, tady nejsou.

## Nejdřív části, pak skládání
- `casti-prehled.png` – přehled malých GLB částí (20 náhledů), jednotlivě v `casti-nahledy/`:
  vlak karoserie/střecha/dveře/sedadlo/kolo/trosky, lab kapsle/postel+monitor/operační stůl/dveře taser,
  výtah fialová plošina/kabina/dveře, věznice cela+mříže/postel,
  jeskyně krápník/krystal/sloup/stín Prototype.
- `video-prehled.jpg` + `video-snimky/` – snímky z Míšova Uni videa (vlak HELP, kapsle, postele, fialové plošiny).

## Modely
- `modely/Chapter3_TrainPhysics.glb` – vlak rozpadlý na 134 oddělených dílů `PhysicsPart_*`
  (karoserie vozů, střechy, dveře, sedadla, kola, trosky), pivot v těžišti dílu.
  Godot: `scripts/train_physics.gd` díly obalí do RigidBody3D (zmrazené),
  `crash()` je uvolní a vlak se fyzikálně rozpadne.
- `modely/Chapter3_BigCave.glb` – velikánská jeskyně místo díry: koleje rovně skrz,
  krápníky, sloupy, krystaly, kaluže, stín Prototype na stěně, východ
  `Door_SlideUp_Taser_BigCaveExit`, nápis SUB-LEVEL 3 LABORATORY.
- `modely/Chapter3_Cave.glb` – běžná jeskyně, nově se stínem Prototype na stěně.
- `modely/Chapter3_Elevator.glb` – výtah schválený, přidané fialové plošiny jako v Uni videu.
- Věznice a laboratoř zůstávají z v3 beze změny.
- `Chapter3_CaveHole.glb` a náhled díry jsou z repa smazané – žádný pád dírou.

## Návaznost
Vlak (physics rozpad) → velikánská jeskyně (stín Prototype) → věznice → výtah → Sub-level 3 laboratory.
Dveře se vysunují nahoru taserem, žádné pojistkové dveře, žádné potvory.
