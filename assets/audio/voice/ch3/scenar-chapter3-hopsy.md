# PlaysTime Chapter 3 – Sub Level: Hopsy (dialogy Hopsy)

Hlas: schválený Hopsy hlas (jasná veselá mladá králičí holka), anglicky, soubory `hlasy/ch3_hopsy_01.ogg` … `ch3_hopsy_23.ogg` + `ch3_hopsy_scream.ogg`.
Titulky česky i anglicky jsou v `titulky.json`.

## Scéna 1 – Probuzení u vraku vlaku
Hráč se probouzí u rozpadlého vlaku v jeskyni. Hopsy se ptá, jestli jsme v pořádku, a vysvětluje, co se stalo.

| Soubor | Anglicky (hlas) | Česky (titulky) |
|---|---|---|
| ch3_hopsy_01 | Hey... hey! Are you okay? Please, wake up! | Hej... hej! Jsi v pořádku? Prosím, probuď se! |
| ch3_hopsy_02 | Oh, thank goodness! You are alive! Hop hop! | Ach, díky bohu! Žiješ! Hop hop! |
| ch3_hopsy_03 | Are you hurt? Can you move? Slowly, slowly... | Jsi zraněný? Můžeš se hýbat? Pomalu, pomalu... |
| ch3_hopsy_04 | The train crashed. It just... stopped being a train. | Vlak naboural. Prostě... přestal být vlakem. |
| ch3_hopsy_05 | We were going down to Sub-level 3. The laboratory. | Jeli jsme dolů do Sub-level 3. Do laboratoře. |
| ch3_hopsy_06 | Something hit us in the tunnel. Something big. | Něco do nás v tunelu narazilo. Něco velkého. |
| ch3_hopsy_07 | Now we are in a cave, under the factory. It is so dark here. | Teď jsme v jeskyni pod továrnou. Je tu taková tma. |
| ch3_hopsy_08 | I saw a shadow... tall, with long arms. It was watching us. | Viděla jsem stín... vysoký, s dlouhýma rukama. Sledoval nás. |
| ch3_hopsy_09 | That was Prototype. I know it. He is down here with us. | To byl Prototype. Vím to. Je tady dole s námi. |
| ch3_hopsy_10 | We cannot stay here. The prison block is ahead. | Nemůžeme tu zůstat. Před námi je vězeňský blok. |
| ch3_hopsy_11 | Past the cells there is an elevator. It can take us down. | Za celami je výtah. Může nás vzít dolů. |
| ch3_hopsy_12 | Stay close to me, okay? Hop hop... we will be fine. Probably. | Drž se u mě, jo? Hop hop... budeme v pohodě. Asi. |

## Scéna 2 – Hopsy je naštvaná (myslí si, že jsme zabili Twinyho)
U stop / poškozeného Twinyho Hopsy obviní hráče.

| Soubor | Anglicky (hlas) | Česky (titulky) |
|---|---|---|
| ch3_hopsy_13 | Wait... Twiny. Where is Twiny?! | Počkej... Twiny. Kde je Twiny?! |
| ch3_hopsy_14 | You... you hurt him, did you not?! | Ty... ty jsi mu ublížil, že jo?! |
| ch3_hopsy_15 | He was my friend! How could you?! | Byl to můj kamarád! Jak jsi mohl?! |
| ch3_hopsy_16 | Stay back! Do not come closer! | Zůstaň zpátky! Nepřibližuj se! |

## Scéna 3 – Uvědomění: byl to Prototype
Hopsy si všimne stop a dojde jí, že to musel udělat Prototype. Omluví se.

| Soubor | Anglicky (hlas) | Česky (titulky) |
|---|---|---|
| ch3_hopsy_17 | Wait... those marks... that was not you. | Počkej... ty stopy... to jsi nebyl ty. |
| ch3_hopsy_18 | Long fingers. Deep cuts. Oh no... | Dlouhé prsty. Hluboké řezy. Ach ne... |
| ch3_hopsy_19 | Prototype did this. He was here before us. | Tohle udělal Prototype. Byl tu před námi. |
| ch3_hopsy_20 | I am sorry. I was so scared... hop hop. | Promiň. Tak jsem se bála... hop hop. |

## Scéna 4 – Závěr kapitoly: útěk výtahem
Prototype se blíží. Hopsy pošle hráče do výtahu, drží dveře. Výtah odjíždí dolů a už je slyšet jen její křik.

| Soubor | Anglicky (hlas) | Česky (titulky) |
|---|---|---|
| ch3_hopsy_21 | The elevator! Quick, get in! Now! | Výtah! Rychle, nastup! Hned! |
| ch3_hopsy_22 | Go! I will hold the door! Go! | Běž! Podržím dveře! Běž! |
| ch3_hopsy_23 | Do not look back! Just go down! | Neohlížej se! Prostě jeď dolů! |
| ch3_hopsy_scream | (scream, fading with echo) | (křik, slábne s ozvěnou, jak výtah odjíždí) |

## Poznámky pro implementaci v Godotu
- Pořadí: scéna 1 u vraku vlaku → scéna 2 u Twinyho stop → scéna 3 hned po ní → scéna 4 u výtahu na konci kapitoly.
- Křik pustit, až se dveře výtahu zavřou a kabina začne klesat; hlasitost dál snižovat podle vzdálenosti.
- Titulky: `titulky.json` (soubor, scéna, en, cs).
