# PlaysTime – Chapter 3: Sub-level 3 laboratory (díly mapy v3)

Creepy Chapter 3. Žádné potvory – jen postavy z PlaysTime (Meow, Twiny, Hopsy, Robo Dog, Prototype).
**Prototype je v Chapter 3 jen stín v jeskyni** – ve spodní cave po pádu dírou je na stěně vidět jen jeho stín, jako by prošel za světlem. To je první náznak Prototype; v laboratoři se neukazuje.

## Jak díly navazují
vlak (konec Chapter 2) → jeskyně (`Chapter3_Cave.glb`, koleje srovnané v ose tunelu, vrak vlaku na kolejích) → jeskyně s dírou (`Chapter3_CaveHole.glb`, hráč spadne propastí do spodní cave, bezpečný dopad do kaluže, stín Prototype na stěně) → věznice (`Chapter3_Prison.glb`, cely s mřížemi) → výtah (`Chapter3_Elevator.glb`, šachta + kabina + horní/dolní stanice + rozbitý výtah) → **Sub-level 3 laboratory** (`Chapter3_Lab.glb`, kapsle, operační stoly, monitory).

## Modely
- `modely/Chapter3_Cave.glb` – opravená jeskyně: rovné kolejnice přesně v ose, pražce kolmo a rovnoměrně, lokomotiva i vagón na kolejích, kabely podél stěn.
- `modely/Chapter3_Lab.glb` – opravená laboratoř: kabely podél stropu/stěn, operační lampy na stropních úchytech (ne na tyčích uprostřed), kapsle a stoly čisté, nic neplave ve vzduchu. Nápisy SUB-LEVEL 3 LABORATORY.
- `modely/Chapter3_CaveHole.glb` – horní podlaha s kolejemi a dírou (`FallZone_Marker_*`), propast, spodní cave, `SafeLanding_Puddle` + `SafeLanding_Marker_*`, `PrototypeShadow_*` na stěně, východ `Door_SlideUp_Taser_LowerCaveExit`.
- `modely/Chapter3_Prison.glb` – chodba, 10 cel (`Cell_W1..W5`, `Cell_E1..E5`) s mřížemi, některé otevřené/rozbité, zámky, postele, nápisy CELL BLOCK / NO ESCAPE, dveře `Door_SlideUp_Taser_PrisonEntrance/Exit`. V jedné cele silueta známé PlaysTime postavy.
- `modely/Chapter3_Elevator.glb` – šachta, `ElevatorCabin_*` kabina s tlačítky, dveře `Door_SlideUp_Taser_ElevatorCabin` + `ElevatorDoor_L/R` (animovat kabinu nahoru/dolů, dveře vysunout nahoru taserem), kabely, vodicí lišty, protizávaží, dolní/horní stanice, rozbitý výtah `BrokenElevator_*`.

Všechny dveře `Door_SlideUp_Taser_*` se ve hře vysouvají nahoru po zásahu taserem (Electro). Žádné pojistkové dveře.

## Použití v Godotu / Unity
- Godot: import GLB jako scénu, dílům přidej StaticBody3D kolize (podlahy, stěny, mříže), dveřím vlastní Area3D/raycast zásah taseru a animaci pozice Y nahoru. `FallZone_Marker_*` = oblast pádu (vypnout kolizi podlahy v díře, pád do `SafeLanding_Puddle`), checkpoint po dopadu. Výtah: kabinu animuj mezi dolní a horní stanicí, hráče parentuj ke kabině.
- Unity: import GLB (glTFast), MeshCollider na podlahy/stěny, dveře a kabina jako samostatné GameObjecty podle názvů, taser raycast na `Door_SlideUp_Taser_*`.
- Checkpointy doporučené: po vlaku, před dírou, po dopadu ve spodní cave, vstup do věznice, dolní stanice výtahu, vstup do Sub-level 3 laboratory.

## Náhledy
`nahledy/` – jeskyně, laboratoř, jeskyně s dírou, věznice, výtah.
