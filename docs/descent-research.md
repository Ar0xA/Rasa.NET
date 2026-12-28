# Valverde Descent client inventory · 27 December 2026

First pass for the [implementation plan](descent-plan.md). Read directly from the 1.16.5.0 game.zip generated/client tables via pyo24.py. Selected IDs come from mission-crossref.json plus the candidates described in the plan. Section is the catalog label, which can be wrong. World shows the enabled revision in the local data/rasaworld.db, read only. Recheck on the migrated branch.

The five text columns are missionconversation types 1, 2, 3, 4 and 6. Objectives are missionobjective keys, including hidden steps. Packages come from objectiveconversation keys. A package alone establishes neither the giver nor the receiver. A dash means no matching row found. These client values have confidence 1.0 and say nothing about server timing, ordering or placement.

| ID | Client title | Section | Title | Log | Offer | Finish | Reminder | Objectives | Packages | World |
|---|---|---|---|---|---|---|---|---|---|---|
| 1348 | Take a Flying Leap | Descent | 10992 | 10993 | 10994 | 10995 | 10996 | 1, 2, 3, 4, 5, 6, 7 | 1465 | - |
| 1351 | The General's Daughter | Descent | 11040 | 11041 | 11042 | 11043 | 11044 | 1, 3, 4, 5 | 1461, 1545 | - |
| 1359 | The Skeletons in your Closet | Descent | 11178 | 11179 | 11180 | 11181 | 11182 | 1, 2, 3 | - | - |
| 1405 | Thieves in the Night | Unknown zone | 12086 | 12087 | 12088 | 12089 | 12090 | 1 | - | - |
| 1406 | Just the Artifacts, Man | Unknown zone | 12091 | 12092 | 12093 | 12094 | 12095 | 1, 2 | 1656 | - |
| 1461 | Raging Inferno | Descent | 13010 | 13011 | 13012 | 13013 | 13014 | 2, 3, 5, 6 | 1753 | - |
| 1462 | Defender of the Weak | Descent | 13023 | 13024 | 13025 | 13026 | 13027 | 1, 2 | 1772 | - |
| 1463 | Pieces of History | Unknown zone | 13028 | 13029 | 13030 | 13031 | 13032 | 1 | - | - |
| 1464 | Special Deliveries | Descent | 13033 | 13034 | 13035 | 13036 | 13037 | 1, 2, 3 | 1456, 1782 | - |
| 1465 | Fortuna Smiles | Descent | 13038 | 13039 | 13040 | 13041 | 13042 | 1 | 1460 | - |
| 1466 | Betrayal of Fortuna | Descent | 13043 | 13044 | 13045 | 13046 | 13047 | 1, 2 | 1460 | - |
| 1467 | Beacon in the Night | Descent | 13048 | 13049 | 13050 | 13051 | 13052 | 1 | - | - |
| 1468 | Drill Instructors | Descent | 13053 | 13054 | 13055 | 13056 | 13057 | 1, 2, 3, 4 | - | - |
| 1470 | Take it or Leave it | Descent | 13067 | 13068 | 13069 | 13070 | 13071 | 1 | 1777 | - |
| 1471 | Eloh Down and Dirty | Descent | 13072 | 13073 | 13074 | 13075 | 13076 | 1 | - | - |
| 1488 | Seismic Situation | Descent | 13287 | 13288 | 13289 | 13290 | 13291 | 1, 2, 3 | 1774, 1775, 1776 | - |
| 1489 | Operation Wolves Den | Descent | 13301 | 13302 | 13303 | 13304 | 13305 | 1 | 1778 | - |
| 1490 | Operation Wolves Den | Descent | 13306 | 13307 | 13308 | 13309 | 13310 | 1 | 1778 | - |
| 1496 | Filling the Duty Roster | Unknown zone | 13347 | 13348 | 13349 | 13350 | 13351 | 1, 2, 3, 4 | 1782, 1783, 1784, 1785 | - |
| 1502 | Power Grab | Descent | 13415 | 13416 | 13417 | 13418 | 13419 | 1, 2, 3, 4 | - | - |
| 1503 | Interception | Descent | 13423 | 13424 | 13425 | 13426 | 13427 | 1 | - | - |
| 1504 | Betrayal | Descent | 13430 | 13431 | 13432 | 13433 | 13434 | 1 | 1790 | - |
| 1505 | Tenacity | Descent | 13435 | 13436 | 13437 | 13438 | 13439 | 1, 2, 3 | - | - |
| 1528 | Inferno at the Outpost | Descent | 13635 | 13636 | 13637 | 13638 | 13639 | 1, 2 | 1791 | - |
| 1539 | Mox-a-million | Descent | 13894 | 13895 | 13896 | 13897 | 13898 | 1, 2 | - | - |
| 1542 | Treebacteria | Descent | 13952 | 13953 | 13954 | 13955 | 13956 | 1, 2, 3 | 1942 | - |
| 1550 | Seismic Situation | Descent | 14034 | 14035 | 14036 | 14037 | 14038 | 1, 2, 3 | 1774, 1775, 1776 | - |
| 1552 | Race to the Finish | The Refuge | 14086 | 14087 | 14088 | 14089 | 14090 | 1 | 1940 | - |
| 1553 | Into the Refuge | Descent | 14091 | 14092 | 14093 | 14094 | 14095 | 1 | 1938 | - |
| 1554 | Choosing Sides | The Refuge | 14096 | 14097 | 14098 | 14099 | 14100 | 1, 2, 3 | 1487, 1792 | - |
| 1556 | Holding Point | The Refuge | 14106 | 14107 | 14108 | 14109 | 14110 | 1, 2, 3, 4 | 1938 | - |
| 1557 | Pretty Distraction | The Refuge | 14111 | 14112 | 14113 | 14114 | 14115 | 1 | - | - |
| 1558 | Into the Refuge | Descent | 14133 | 14134 | 14135 | 14136 | 14137 | 1 | 1938 | - |
| 1561 | Merrick and his Mercenaries | Descent | 14181 | 14182 | 14183 | 14184 | 14185 | 1, 2 | 1457 | - |
| 1563 | Destroying Dystopia | Unknown zone | 14261 | 14262 | 14263 | 14264 | 14265 | 1 | - | - |
| 1631 | Descent Targets of Opportunity | Descent | 15563 | 15564 | 15565 | 15566 | 15567 | 1, 5, 6, 40, 55, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 83 | - | targets_1 |
| 1770 | Il Spiritu Sanctus Grotto | Descent | 17653 | 17654 | 17655 | 17656 | 17657 | 1, 2 | - | - |
| 1771 | Baneful Excavations | Descent | 17658 | 17659 | 17660 | 17661 | 17662 | 1, 2, 3, 4, 5, 6 | - | - |
| 1772 | The Secret of Sanctus Grotto | Descent | 17663 | 17664 | 17665 | 17666 | 17667 | 1, 2, 3, 4, 5, 6, 7, 8 | - | - |
| 1773 | Nothing But Nests | Divide | 17668 | 17669 | 17670 | 17671 | 17672 | 1, 2, 3 | - | - |
| 1913 | Head for the Hills | Descent | 19890 | 19891 | 19892 | 19893 | 19894 | 1, 2, 3 | 2394 | - |

## Branch evidence

The key order below is mission, objective, package, variant and conversation type. Types 4 and 5 give player replies. Type 1 is completion dialogue. Resolve all outcome flags separately before writing prerequisites.

| Key | Text ID | English text excerpt |
|---|---|---|
| (1464, 1, 1456, 1, 4) | 14149 | But that's traitorous! Here, take the package. |
| (1464, 1, 1456, 1, 5) | 14150 | I'm sure you're overreacting. And I've got a mission to complete. |
| (1464, 3, 1782, 1, 4) | 14165 | Yes sir! Orders are orders, and I'm ready to follow wherever Montefell leads! |
| (1464, 3, 1782, 1, 5) | 14166 | This all seems a little shady to me. I'm going to think about it for a bit. |
| (1470, 1, 1777, 1, 4) | 13232 | I have the armor and last note for you right here. |
| (1470, 1, 1777, 1, 5) | 13233 | I found a note, but there was nothing else on the body. |
| (1554, 1, 1487, 1, 1) | 14281 | Eloh source genetic material?!?! This is amazing. We must quickly begin to study this. |
| (1554, 2, 1792, 1, 1) | 14282 | You've retrieved the genetic material of the Eloh. We never dreamed we'd obtain a pure specimen |

## Discrepancies and decisions

Sources checked on 27 December 2026 include the client tables, server seeds and local World, period web guides and cached TaRapedia and Wayback pages. Confidence applies per fact. A catalog match is a search lead. An inferred game rule remains an ESTIMATE even if its inputs are certain.

### Map ownership and travel

Client gamecontext and uimapmarker.maplinkmarkers[2047] settle the zone assignment. Coordinates below are client marker centres in XYZ rounded to centimetres (1.0). They do not prove trigger radii, usable landings or return routes. World map_link and MapLinkPreloader agree on Inferno.

| Destination | Level | Marker on Descent | Server path and next check |
|---|---|---|---|
| Descent 2047 | 46–48 | Home map | Check wormhole 406 to Fort Virgil waypoint 186 on foot. |
| Outpost Inferno 2163 | 46–48 | 26.93, 444.50, -317.12 | Links 107 and 129 and reverse client marker. Test round trip with squad. |
| The Refuge 2156 | 47–48 | 251.49, 146.29, 224.75 | No map_link pair or reverse client marker found. Check pit fall, landing, entry condition, escape and re-entry. |
| Sanctus Grotto 1823 | 50 | -570.35, 629.93, 718.40 | No map_link pair or reverse client marker found. Scout both ends, including recovery after death. |

All three destinations are squad maps in MapChannelManager.SquadInstances.cs. Its Plateau comment and the 1823 asset name conflict with the client description and explicit Descent entrance. [TaRapedia's Descent list](https://tabularasa.fandom.com/wiki/Descent) and a [player account](https://web.archive.org/web/20110209005021/http://tabularasa.gangrel.me.uk/index.php?topic=1485.0) corroborate access. Include 1773 with 1770–72. Its finish text names Sanctus Grotto and [period patch notes](https://web.archive.org/web/20071201203306/http://eu.rgtr.com:80/en/news_article/patch_notes_and_known_issues_29th_november_2007) group the missions. Discard the catalog's inferred Divide level for 1773. Verify individual level requirements separately.

1913 names Pilot Engalls on Descent. Client gamecontext 2200 is Runi Valley, level 50, with a placeholder description and a marker back to 2051. No matching World map_info name or MapTemplates entry found. An [archived developer Q&A](https://web.archive.org/web/20090306185735/http://tabularasa.gangrel.me.uk:80/index.php?topic=2440.0) reports work paused for Earth. Defer until a playable destination and departure are demonstrated. Do not expose a dead-end offer.

### Which four resonators?

1553 and 1558 objective texts 14269 and 14272 both specify four. The [mission page](https://tabularasa.fandom.com/wiki/Into_the_Refuge) agrees. Five CONTROL_POINT markers exist in the client and five rows in World. The independent [GiddyGamer zone list, page 2](https://www.giddygamer.com/tabula/content/basics/zones.pdf#page=2) lists four named CPs. The [Descent wiki](https://tabularasa.fandom.com/wiki/Descent) also lists Phi Resonator 2. Compare [Drill Instructors](https://tabularasa.fandom.com/wiki/Drill_Instructors) for four technicians.

| Server CP | Client label ID | Name | World waypoint |
|---|---|---|---|
| 34 | 573 | Phi Resonator 2 | none identified |
| 35 | 787 | Virgil's | 299 |
| 36 | 791 | Mal Dys Upper | 301 |
| 37 | 795 | Mal Dys Lower | 303 |
| 38 | 799 | Drill | 305 |

**ESTIMATE ≤0.3** Use 35–38 as the leading hypothesis. Preserve 34. No source found that explicitly identifies the quest's four IDs, says whether ownership must be simultaneous, or establishes a universal entry lock. Check client map objects, retail reports and the runtime before deciding. Test each named point missing while 34 is held, all four without 34, loss during transit, existing AFS ownership, squad members with different progress and exit after loss. Keep 1467's single-console interaction independent.

### Choices and duplicate titles

- 1464 has two decisions, including an option to reconsider. [Fortuna](https://tabularasa.fandom.com/wiki/Fortuna_Corman) and [Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick) both lead to the Refuge depending on the earlier choice (wiki 0.5). 1558's opening matches the wiki briefing, which credits both. 1553's opening differs. Both end with package 1938. Verify which ID follows each survivor. The wiki header alone cannot establish that. Check [1466's reported 30-second failure and retry](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna) against the client and distinguish the first offer from a retry.
- 1470 offers returning the armor or withholding it. Only 1550's opening adds a lucky charm and the [Seismic Situation walkthrough](https://tabularasa.fandom.com/wiki/Seismic_Situation) includes it. Returning armor leading to 1550 is an ESTIMATE ≤0.3. 1488 and 1550 use the same three console packages. 1489 and 1490 share package 1778 and identical offer and finish wording. The extra trailing D in 1490's log is insufficient to map branches. Never assign by ID order.
- The Seismic walkthrough supports an immediate radio follow-up. [Operation Wolves Den](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den) gives ten minutes (wiki 0.5). The [area index](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list) associates it with Crowley. Prefer the detailed radio account pending verification. The old missing-mechanic note is stale for the general feature. AshenSaveTheQueenV1 already uses MissionOfferSourceDefinition.MissionRewarded. Check each predecessor, timeout, retry and teleport recovery.
- [Interception (Descent)](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29) describes the same scientist and location as 1503. Treat as corroboration, no additional mission. For 1554 the two client packages and [Choosing Sides](https://tabularasa.fandom.com/wiki/Choosing_Sides) support alternate turn-ins on Howling Maw. Test one reward and exclusion of the other endpoint.
- Unknown-zone candidates have varying support. 1496 names Fort Virgil, 1563 names Mal Dys and Crowley, 1406 links Montefell to Daro, and 1463 mentions Beatrice Lake. 1405 shares the dig and Light Bender theme with 1463, a weaker ESTIMATE. Confirm its NPC and map before inclusion. Reconcile Lake, Falls and Pool by markers and NPC packages.

## Set 1 decisions · 27 December 2026

**Research policy** Search the client, local archives and web first. For gaps choose the most likely supported behavior, mark the reconstruction ESTIMATE ≤0.3 and test it. The user approved this for future sets on 27 December. Two explicit decisions were the 1496 arrival offer with a second chance near the wormhole and 1542's ten pickups before one Lerch interaction with control item verification.

| ID | Evidence and implementation |
|---|---|
| 1496 | Client opening 13349 and replies 13406, 13354, 13357, 13360 establish 4 → 1 → 2 → 3 → General Montefell. Existing packages 1784, 1785, 1783, 1782. Keep Chen by the armor vendor. Move Arvis underground, Reynolds by medical services and North toward HQ. Montefell name 9329. The original hub 363 has Z +642.95703. The underground crafting stations are at negative Z near -643 on the same floor. ESTIMATE use -642.95703 with existing 384 as a two-way local pair. |
| 1539 | Client 13895 and objective counters 13946 and 13949 distinguish ten Altered Mox from Maximillian. Client class 10854, name 9736 and patrol marker 255. [Official patch archive](https://web.archive.org/web/20071021093415/http://rgtr.com:80/news/patch_notes/bugfix_patch_notes_1018.html) uses the Moxamillion spelling. [Antaeus list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list) supports Burr as giver. ESTIMATE Burr also receives, fixed boss near the two packs east of Fortuna, attacks based on Marshes Mox. |
| 1542 | Client 13953 specifies Burr, name 9739 resolves the typo in 14216. Lerch 9754 has a single conversation on objective 2 using package 1942. Objective 3 tracks its completion privately. Class 9750 Altered Treeback. Template 111193 maps to class 26450, template 111194 to 26451. The first is a guaranteed personal corpse pickup, the second is issued per assignment. Burr takes ten and one respectively. ESTIMATE location, drop chance and retry behavior. |

**ESTIMATE** All three are level 46. Use 60000 XP and 3450 credits for induction, 130000 XP and 6900 credits per hunt. Armor choices follow 1340, weapons follow 1509. The initial Mox location blocked 214 of 251 short sight lines. The initial Treeback return crossed a 60-degree slope. Relocating the encounters east of Fortuna brought the combined blocked share near the stops from 28.4% to 11.6% and cleared all eleven route checks.

## Set 2 leads

Client 1351 starts the initiation. Sara Montefell (9330, package 1461) and Base Guard Bernstein (9430, package 1545) have replies on steps 5 and 3. Preserve hidden acquisition step 4 and escort to Private Murray (9442). Confirm distraction and detection with a prototype. 1348 gives the Telechute (client class 25538, World template 97498). Cannell (9345, package 1465) offers continue or stop on 2 and 4, then a bonus and removal on 7. A [period bug report](https://forum.gamer.com.tw/Co.php?bPage=0&bsn=9231&sn=155&subbsn=1) describes the third jump stalling. Test every exit and use the client's successful third reply. 1359 finishes the initiation at three sites. Investigate the action required at each and identify the club armor before scripting.

For 1359 the English objective titles 11318, 11320 and 11322 name the arrival point, armor shop and hospital. The descriptions are blank and there are no objectiveconversation rows. Log 11179 calls for reporting at the locations. **ESTIMATE** 0.3 use area entry at each site. No specific emote is established. Finish 11181 promises armor. A search for Officer's Club and club armor in itemtemplatelanguage did not identify a unique template.

For 1351 text 11042 sends Sara into the tunnels, 13414 starts movement and 11128 has Bernstein investigate a noise in the bushes. Text 11129 says to acquire the escort. No inventory item is indicated. Finish 11043 sends the player back to Cannell. **ESTIMATE** 0.3 use Cannell as giver, Murray as receiver, with 1351 → 1348 → 1359. No matching seeded creature by name ID on the migrated World. Use the existing Connection Hub from upper Fort Virgil to the tunnels. Check the follower on both floors. The server's PlayerDetected event requires combat acquisition, so it cannot stand in for a friendly guard seeing an escort. Prototype a personal area trigger while the distraction is incomplete. Keep the guard friendly and verify two simultaneous escorts.

For 1348 use the dropship pad 266 near (-335, 737, -618). Client texts 11002, 11019 and 11027 specify the same landing pad. The first two Cannell replies describe malfunction, despite the promise in 10994. Preserve both stop choices and check the hidden 11032 step before 7. The final reward text for 1359 does not identify a particular armor class.

### Officer's Club prototype results

On the scratch World, a test with substitute contacts exercised both transitions of objective 3. Crossing the upper hub area before distraction failed it. After distraction, the same crossing left it complete and entry into the lower tunnel finished objective 1. No hostile guard was required. Two tests passed. These checks cover progress rules only. Follow movement, actual NPCs, dialogue, reset and two simultaneous escorts remain to be tested.

**ESTIMATE** 0.3 use Cannell (-327, 737.24, -619), Sara (-282, 737.2, -655), Bernstein (-351.6, 737.8, -663.6) and Murray (-347.44, 714.60, -694.44). Client-floor probes passed between these points on their respective floors. Reject (-333, 714, -693) for Murray because it has no walkable surface. The two regions connect via hub 384 → 363. If the follower cannot traverse, replace the personal actor at the destination using the AbyssTampeiiV1 escort pattern.

The landing pad sits at about Y 737.66. The initial floor grid near (-345, -600) stopped at Y 740. A higher probe and client movement found rock blocking the apparent drop. The client stood at Y 737.49 near (-335, -611) and peaked at 739.50 during a jump. The arrival point in 1359 might mean the dropship or the wormhole. Check both in the client before choosing.

### Set 2 implementation decisions

**ESTIMATE** 0.3 use level 46 and the 1340 armor choices throughout. 1351 pays 90000 XP and 5100 credits for an escort between the two floors. 1348 and 1359 each pay 60000 XP and 3450 credits as in 1496. A third jump adds another 3450 credits. Contact models use the seeded Fort officers. Migration 20271227000300_Descent_club_routes supersedes the first fall trigger. It checks Y 738.25 to 741.75 within 4 m of (-335, -611) and moves the three jump markers to the lip. This detects a jump in place as well as a running leap. It returns the player to Cannell's side of the pad. Both early exits qualify for the next initiation. The hidden outcome on 6 prevents claiming a reward while another jump is pending. The 1359 first stop uses the dropship arrival from Cannell's preceding briefing. No Descent-specific named indicators matched the contacts in missionobjectiveindicatorlanguage.

**ESTIMATE** 0.3 use a personal escort handoff through the Connection Hub. The player reached the tunnel while Sara remained at Y 737. After distraction, hidden step 1001 watches the lower exit near (-328, 714, -653). Sequence 23 removes the upper follower and starts the tunnel follower at (-324, 714, -648). Arrival removes either follower. The client observed Sara descend to Y 710 and climb to Murray at Y 714.5.

**ESTIMATE** 0.3 use a 3 m radius for the first 1359 site and its marker. The telechute returns to (-330, 737.49, -619), only 5.1 m from the landing pad marker. MissionAreaService requires movement from outside to inside. The original 6 m circle missed the first approach after accepting there. Leaving and re-entering gave credit. The other sites retain 6 m.

## Set 3 leads

- 1406 texts 12092 and 12093 disagree on Lake versus Falls. Daro (9545, package 1656) asks for help in 13217 before returning the find to Montefell. Check the relationship to the other digs. **ESTIMATE** 0.3 the Phi Sensitive Artifact (class 26387, template 111140) matches the Phi resonators in the offer. Check package 25710/97550 too.
- 1462 report to Albert Corman (9688, package 1772). 13210 describes a woman to escort, name 9689. The destination is Fortuna Village. The seeded Fortuna Corman 510156 is at Mal Dys. Do not equate the NPC and village solely by name.
- 1463 return ten shards to Yardley (9543). 13030 locates them in abandoned artifact kits. Class 26449 maps to 111192. 1405 instead cites theft by Light Benders near a peripheral dig. **ESTIMATE** 0.3 use ten looted pieces 25791/110826 if the item and zone checks agree. The web searches for the titles and Daro yielded no reliable new attribution.

### Set 3 identity and terrain checks

The internal class names in 1.16.5.0 generated/client/entityclass resolve two uncertainties left by the English labels. World itemtemplate_itemclass supplies the template mapping.

| Mission | Client key | Client name | Template | Interpretation |
|---|---:|---|---:|---|
| 1405 | 25791 | MisDescentItemThievesArtifact | 110826 | The theft belongs to Descent. Use the separate stolen pieces for the ten Light Bender pickups. |
| 1406 | 26387 | MisDescentItemMontefellsArtifact | 111140 | Use Montefell's artifact. The package 25710/97550 has a distinct class. |
| 1463 | 26449 | MisDescentItemElohArtifactShard | 111192 | Collect ten shards from abandoned kits. |
| 1348 | 25538 | MisDescentHazingTelechute | 97498 | Confirms the item used in set 2. |

Client static marker 580 places Beatrice Pool at (-348, 490, 394). Map entities 4432, 11249 and 7351 locate the waterfall at X -408 to -431 and Z 383 to 393. Two Eloh obelisks (3873) stand on opposite banks at (-502, 595, 349) and (-502, 595, 426). The upper bridge (11053) is at (-460, 576, 392). These support placing the digs near the falls. The water surface is around Y 475.

**ESTIMATE** 0.3 use the upper bank near (-504.53, 595.30, 431.73) for the main dig and the other obelisk near (-495.73, 598.60, 334.40) for the peripheral site. Both probes walked back to the Fortuna waypoint on region 81. A village contact near (-846.53, 650.2, 439.07) also passed. Avoid the bunker at (-484.2, 599.4, 469) on region 709 and the steep routes from (-509, 595, 427). Probe the actual contacts and kits in both directions before finalizing.

**ESTIMATE** 0.3 use 7112 UsableTreasureDispCormanResearchEquipment for 1463. The model is prop_corman_crate_science_v01.geo. The client's usabledata lookup confirms argument 3, initial 200 and transition to 201. This fits the abandoned kits better than a loose rock (11093) with no listed state transition. Pin the argument in a literal test. For 1405 the Marshes Lightbender 760331 uses class 7120, actions 30 and 54012, health 10406 and armor 340. Check the level and combat time at the Descent band. IDs 820011 through 820023 are free in both creature and spawnpool on the set 2 World.

### Set 3a · Dig contacts and mission order

Client 1.16.5.0 creature names 9542 through 9545 group Archeologist Ford, Curator Yardley, Gopher Stark and Curator Daro. Albert Corman is 9688. The plural name 9689 conflicts with the singular escort in 13211. The offer 13025 asks to bring a worker back to the speaker, 13210 describes a woman and 13026 calls the worker a man. Use one woman as Albert specifies. Neither the local quest notes nor title and contact searches for Daro, Yardley, Defender of the Weak and Thieves in the Night established a different prerequisite order or named the village contact.

All following reconstructions are **ESTIMATE** 0.3. Use independent level 46 offers, Fort Virgil contact models and the same armor choices as 1340. Reserve 820011–820015 for Daro, Albert, Ford, the worker and Light Benders in that order. Migration 20271227000400_Descent_digs follows 20271227000300_Descent_club_routes.

- 1405 uses Daro as the curator asking for help in 13217. The offer 12088 refers to a secondary dig and ten stolen objects. Give a personal guaranteed corpse pickup like 1542, one per Light Bender, until holding ten. Preserve pieces through abandon and consume ten on payout. Model the three-member pool on 760331 and the level 46 Treeback. Use 130000 XP and 6900 credits as in 1542.
- 1406 starts and ends at Montefell. Daro's only reply is on step 1. Step 2 records the find once he issues it and Montefell requires it at payout. The request for help in 13217 suggests extra work but names no specific assignments. Avoid a dependency that could strand a player who already completed them. Use the 1496 travel reward of 60000 XP and 3450 credits.
- 1462 uses Ford at Fortuna based on occupation and the neighboring client names. No identified dialogue connects the seeded Mal Dys contact to the escort. Use the personal invulnerable follower and owner arrival model from 1351, including 90000 XP and 5100 credits. Check visual continuity on the long walk, relog and independent owners in the client. A village crossing tests the owner, so it can also credit travel that leaves the follower behind.

**ESTIMATE** 0.3 use the main obelisk for Daro and Albert, place Ford near the village waypoint at (-815.07, 641.87, 435.33) and shift the Light Bender pool east to (-462.53, 601.07, 322.27). The first peripheral candidate failed the direct round trip to Daro. The new center clears Maximillian by about 63 m. Readiness confirmed both walking directions for 1405 and 1462 and the 186–187 waypoint route for 1406. The four-pool farm model estimates 1.2 minutes of availability for ten stolen artifacts. Time actual combat and looting separately.

### Set 3b · Yardley's kits

The client module usablenameoverride.pyo maps DESCENT_ARTIFACT_KITS to 176. English usablenameoverridelanguage[176] reads “Artifact Storage Kit”. This confirms the display name for 1463. The 7112 crate model remains an estimate. Use name 176 and independently test its interaction argument and closed/open states. Check AbyssPenumbraStrainV1 for personal usable actors, issue one shard per distinct kit and verify restoration after relog.

### Set 3b implementation · 20271227000500_Descent_artifact_kits

Predecessor 20271227000400_Descent_digs. The upgraded World had no matching NPC by name 9543 and no creature or pool 820016. Reserve both for Curator Yardley. 13029 specifies ten missing shards, 13030 abandoned kits throughout the digs and 13950 a single objective. There is no counter label in missionobjective[1463,1]. Directly counting distinct results on the visible objective failed content loading. As in MarshesSurvivorsV1, hidden 1001 counts ten distinct results from scenario 1 and completes the native objective. Use assignment-owned template 111192. Require all ten at turn-in and clear them on abandon.

**ESTIMATE** 0.3 use Yardley at (-517.8, 597.1, 441.7) as both giver and receiver with a Fort Virgil contact model. Use level 46, 130000 XP, 6900 credits and the 1405 armor choices. No quest prerequisite established. The client confirms the kit name and class 7112's argument and states, but does not bind that model to 1463. The quest text, notes and web searches for the title, contact and Artifact Storage Kit did not resolve placement, yield or respawn. Use ten personal kits, one shard each, in any order. Keep opened kits in state 201 with interaction disabled, including after a scene reload. Grant the shard and record progress in the same transaction so a full bag leaves the kit closed.

The first route passed the floor scan but reached 15.5 m from the Light Bender pool between the peripheral site and the east bank. Reordering still drew that pool. Remove the kit at (-521.3, 602.6, 316.1) and use (-539.6, 599.6, 462.13) instead. Retain the kit across the water at (-538.9, 596.55, 366.6). Confirm the final walk in the client.

### Set 4 leads

Client 13035 has Montefell issue a package for Merrick. 13036 directs the player to the soldier who actually accepted delivery. Kath's package 1456 takes the handover on 14149 and North's 1782 accepts loyalty on 14165. 14166 asks for time to reconsider. Step 2 has placeholder 14158 and blank 14159. No seeded Kath by name 9332. Reuse North 510153, Merrick 510155 with package 1457 and Fortuna 510156 with package 1460. **ESTIMATE** 0.3 test 25710/97550 MisDescentItemElohArtifactPackage for 1464, distinct from Daro's find. Class 26470 MisDescentItemGeneticMarker maps to 111208 for 1471.

13040 points from Kath to Fortuna. 14183 and 14188 support the Fortuna side confronting Merrick. 13074 names Montefell and North and 13075 promises the next task. 13045 relays Merrick's orders in the third person despite 13044 requiring a report to him. Check the speaker and the follow-up order before fixing the branches. Both attack missions use conversation on step 2 before elimination on step 1. Prototype owner-only replacements of the public NPCs and verify that the other path remains available to a second character.

Client marker 566 names Mal Dys at (540, 472, 402). The seeded contacts are just 3.7 m apart there. The [period zone list](https://www.giddygamer.com/tabula/content/basics/zones.pdf#page=2) distinguishes upper and lower resonators. Waypoints 301 and 303 are control point destinations. Local pairs 851/852 and 853/854 serve distant towers. Check both waypoint routes and a fallback before depending on travel through a held point.

The Set 4 floor probe walked 301 to both seeded speakers and back and between them. From 303 to either NPC the automatic route hits 57° at (-15.7, 345.85, -54.9). Returning to 303 loses the client floor near (256, 859) in X/Z. Do not promise this path without an alternate route. **ESTIMATE** 0.3 test Kath at (-294, 737.2, -646). The probe passed to North and Fort Virgil waypoint 186 and back. A candidate near (509.5, 470.5, 346.5) on region 81 also passed to both speakers and 301. Check hostile clearance before adding any 1471 soldiers.

From Phantom Perch 268 and Village of Fortuna 187 the outbound automatic walks to both contacts passed. Both returns hit the same floor issue near X 256, Z 859. The probe found no complete direct walk from Antaeus Hollow 211. Use 301 as the first round trip and check a return detour around the broken floor for a fallback. No new web evidence located for the two branch prerequisites.

### Set 4a · Special Deliveries, Fortuna Smiles and Eloh Down and Dirty

Migration 20271227000600_Descent_mal_dys follows 20271227000500_Descent_artifact_kits. IDs 820017 and 820018 were free for Kath and the mission soldiers. Preserve existing North, Montefell, Fortuna and Merrick contact IDs and their other uses. The indexed TaRapedia stubs supplied details missed by the title searches. Client texts take precedence where they disagree. All reconstructions below are **ESTIMATE** 0.3. The wiki entries have confidence 0.5.

- [Special Deliveries](https://tabularasa.fandom.com/wiki/Special_Deliveries) names Montefell, lists (-410, -644) and supplies no prerequisite. Floor probes at both Y 714 and 737 failed to connect that point to the existing general. Keep him at his 1496 location. Require 1406 because his 12094 debrief promises a confidential conversation and 13035 follows up on the drill. No time limit identified. Issue 97550 on acceptance and reclaim on abandon.
- Client 13034 names both officers. Each offers to take the package. Accepting either first reply consumes one item and records server flag 1464001 with 1 for Kath or 2 for North. Either second reply leaves both available. No source establishes which officer must speak first. Use native placeholder 2 to record the handoff and close the remaining conversation. The generic confirmation 13036 suits a radio turn-in because there is no single receiver. Require both a paid 1464 and the matching flag before offering the next mission. Use the 1496 travel reward for 1464 and 1465, 60000 XP, 3450 credits and armor as in 1340.
- [Fortuna Smiles](https://tabularasa.fandom.com/wiki/Fortuna_Smiles) confirms Kath after Special Deliveries at (-257, -295). That is near tower pad 853 in Camp Cato, distinct from the initial Fort Virgil estimate. Use a Fort officer model. Client 13040 and 14170 send the player to Fortuna. Her seeded position matches client marker 566.
- [Eloh Down and Dirty](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty) names Merrick as giver and receiver and lists 280000 XP and 9400 credits. The reward location field says The Refuge, while client 13073 explicitly says Mal Dys. Use Merrick in Mal Dys. Match the four listed armor types with uncommon templates 36359 Reflective boots, 21120 Hazmat boots, 39876 Stealth legs and 28654 Motor Assist boots. Exact brands and rolls remain uncertain. Use level 46 for these three missions. Use the 531029 soldier model and actions at the Descent Treeback health and armor band, four soldiers per 30-second refill, one personal pickup per soldier until twenty, retained on abandon.
- The first pool center (509.5, 470.5, 346.5) passed the walking probe. Actual spawn draws could come within 14.8 m of Fortuna. Moving to (491.73, 470.33, 332.67) cleared that conflict.

The [Ellatha directions](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79) describe a teleporter near (650, 120), two steps to Fortuna and another to Merrick. The linked tower pads in the current World serve other locations. No direct navmesh walk from 301 reached the [Block AA-23](https://tabularasa.fandom.com/wiki/Fortuna_Corman) or [Merrick's Quarters](https://tabularasa.fandom.com/wiki/Commander_Merrick) wiki coordinates. Preserve this discrepancy for the confrontation prototype. [Betrayal of Fortuna](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna) names North for the initial offer after 1471 and Merrick for retry after a 30-second escape. This fits the third-person wording of 13045. Check both cases in Set 4b.

### Set 4b · Room probes

The Descent map contains two 11132 overlook windows near (543, 416, 165) and (383, 386, 280), supporting the two wiki room locations. Fortuna's room has walkable surfaces on region 2374 near (546.88, 417.6, 169.52). Merrick's has region 2254 near (383, 387.6, 279). Neither connects directly to the other or the exterior. These findings do not establish the teleporter models or intermediate room.

**ESTIMATE** 0.3 probe a lower entrance near (647.3, 367.25, 104), beside the 9338 endcap at (650, 365, 109). Floor walks passed to waypoint 303 in both directions. The nearest point to the literal published coordinates was on disconnected region 2481. A second 9338 at (690, 365, 69) also shares region 81 with that entrance. Automatic upper routes from there fail at (326, -109) going out and (256, 859) coming back in X/Z. Test a complete chain including egress before moving any NPC. The current exterior placements keep the two initial handoffs reachable until then.

### Set 4b · Mal Dys routes, migration 00700

[Ellatha's Merrick directions](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79) give two rides to Fortuna, a short left turn between rides and one more ride to Merrick. They also mention level 47. Check the level against each confrontation before setting its prerequisite. A further web search found no independent pad coordinates. The client floor survey found a third large disconnected surface between the lower entrance and Block AA-23, region 2536, with a 456 m² central polygon and a walkable west exit. This is a plausible junction. The client does not identify it as the historical junction.

**ESTIMATE** 0.3 for each pad position, class 29648 as used on other Descent local pads, return links, zero rotation, junction choice and exact contact standing points. Use server IDs 936–941 below the personal waypoint range. Each row gives X, Y, Z in metres. The room positions use the wiki X/Z and the client floor height. The 1465 indicator moves with Fortuna. Keep the two original public NPC packages.

| Pair | Outbound departure | Arrival | Floor regions |
|---|---|---|---|
| 936 ↔ 937 | 647.30, 366.72, 104 | 659.07, 421.80, 254.93 | 81 → 2536 |
| 938 ↔ 939 | 647, 421.86, 255 | 536.60, 407.89, 220.93 | 2536 → 2374 |
| 940 ↔ 941 | 547.73, 407.88, 220.93 | 408.60, 377.80, 305.20 | 2374 → 2254 |

The entrance height at the polygon centre was 0.53 m above the local surface. Sampling the actual point gives 366.724. All six final landings are less than 2 cm below the navmesh. The initial zero-length entrance probe was inconclusive. The 0.35 m half-width floor test passed all 48 approaches and exits at 2.5 m from the pads, plus 14 walks covering 303, the junction, both rooms and 301 to the soldier pool in both directions. The return test must include stepping off the arrival pad before boarding again.

The unassisted route planner reported three missing walking legs. From Kath the direct climb exceeds 55° near (101, -103). Between the entrance and the 1471 pool the direct walks lose floor near (326, -109) and (256, 859). Check the waypoint alternatives separately. They depend on discovery and control point ownership. A player without access to the waypoints still needs an overland route.

Explicit routing via 361 → 303 for Kath and 303 ↔ 301 for the soldier hunt passed the floor checks on all 56 zone walks. A second scan sampled these routes at 1 m against all 30 automatic hostile pools, with 1,500 draws per circle. The shortest exterior walk from 303 passes within 22.4 m of 531148 and 0.7 m of 531154, with 0.5 m on return. This falls short of 30 m clearance. Expect combat near (528, 352, 87). Check a detour and the active control point defenses in play. Preserve the existing Thrax placements. Inside, 531149 is on a different floor. Its nearest draw to the quarters path was 30.4 m at pad 941. No other automatic hostile pool came within 40 m of the interior walks. The 301 route meets its intended 1471 targets.

### Set 4b · Merrick and his Mercenaries (1561)

The 1.16.5.0 client gives mission texts 14181–14185. The briefing and debriefing point to Fortuna. Objective 2 uses 14186/14187 and objectiveconversation (1561, 2, 1457, 1, 1) gives Merrick's refusal 14188. Only then activate objective 1, texts 14189/14190 and kill counter 0 text 14191. No extra mercenary kills appear in the client. The seed has the corresponding public package 1457 on 510155 and package 1460 on Fortuna 510156.

[Ellatha's Merrick listing](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79) gives level 47 and the earlier delivery, plus the third ride into the quarters. The cached TaRapedia mission set and another title search did not yield an independent 1561 reward or direct prerequisite. The generated cross-reference after migration includes our own reconstructed data. Do not treat those values as independent evidence. The existing 1631 triggers count creature flags. Keep the Ellatha association with Targets of Opportunity open for separate review.

**ESTIMATE** 0.3 for each decision below.

- Fortuna offers and pays after 1465 with Kath's flag 1464001 set to 1. Apply the level 47 requirement at acceptance. The other route leads to 1466. Do not require a separate turn-in conversation with Merrick.
- One personal hostile 820019 replaces the speaker at (382, 387.6, 277) for the player who heard the refusal. Copy the speaker's six appearance slots, class 3846 and name 9333. Use 14500 HP as on 810066, 340 armor as on 820018 and pistol action 678102 as on level 47 Magma officer 678002. No ordinary loot. This scripted opponent needs one kill and has no automatic refill. A public boss here would interfere with 1471 and the other branch's turn-in.
- 130000 XP as on Descent 1539, 9400 credits and a choice of 36359, 21120, 39876 or 28654 as on 1471. Verify pacing and item suitability in normal play.

The 1466 client uses conversation (1466, 2, 1460, 1, 1) text 13378 after 13376/13377. Eliminate Fortuna follows with 13371/13372 and counter 0 text 13373. [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna) explicitly has her flee without fighting and gives 30 seconds. The client briefing 13045 refers to Merrick in the third person. Retain the North first offer and Merrick retry distinction. Check DescentMissionDataV1.FailOnDeadline and the persistent retry state before enabling it.

**ESTIMATE** 0.3 for 1466 reward candidates. The World itemtemplate_itemclass rows joined to client entityclass contain a cluster matching all four armor types listed in TaRapedia order. Motor Assist vest 122033 (V07, levels 43–47), Bio helmet 122031 (V03, 45–49), Hazmat vest 122032 and Reflective vest 122037 (both V03, 44–48). All four have quality 3, armor data and no existing mission reward use in the 00700 World. Manufacturer names and the specific mission association remain unverified. Prefer this cluster over unrelated templates when testing the 1466 choices.

### Set 4b · Betrayal of Fortuna (1466), migration 00900

The client order, texts and package above were checked against missionconversation, missionobjective, objectiveconversation and missiontextlanguage. The briefing's third-person reference to Merrick agrees with North giving the first offer. [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna) gives North, 1471, Merrick's reward, 9400 credits, four armor types, flight without retaliation, 30 seconds and a retry at Merrick. A further title and reward search found no independent XP value. [Ellatha](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79) gives level 47 for the confrontations.

- North 510153 (1782) offers after 1471 on delivery path 2. Objective 2 talks to Fortuna 510156 (1460). Objective 1 starts the timer and counts one elimination of 820020 on counter 0. Merrick 510155 (1457) receives and offers the next attempt after failure. The opt-in RetryAtReceiver setting uses the same giver check for displaying and accepting the offer. The existing required deadline policy treats abandonment as failure, so an abandoned attempt also retries at Merrick. This last behavior is an **ESTIMATE** 0.3.
- **ESTIMATE** 0.3 for each of the level gate at acceptance, 130000 XP as on 1539, and the four template mappings above. The private opponent copies Fortuna's class 6340, name 9331 and appearance. Use 7600 health as on Maximillian and 340 armor as on the Mal Dys soldiers. No attack actions or ordinary loot. A personal actor preserves access to the public contact on Kath's path.
- **ESTIMATE** 0.3 for the escape path and speed. Start the 30 seconds at Fortuna's refusal. The 12-point path follows the client floor down the ramp toward (499, 410, 221). At 3 m/s the 103.4 m path outlasts the timer. The floor probe passed forward and reverse at 0.35 m half-width. The closest sampled distances to pads 939 and 940 were 8.4 and 14.3 m.
- The first automatic North walk used 186 to 187 and hit a 56° slope. Routing via 186 to 303 and the lower entrance passed. The exterior approach still goes within 0.7 m of 531154. Check contested points and the first visit without waypoints separately.

## Set 5 preflight · 27 December 2026

The isolated SQLite World through 00900 has one npc_package row in 1774–1778. Specialist Crowley 510158 uses 1777, creature name 9691 and a single pool on map 2047 at (128.1, 382.6, 588.1). Reuse him. There is no matching package row for the consoles or Karloff. A creature comment search for Karloff and Dobeck was empty. Check client names, objects and map placements before allocating IDs.

The entityclass to itemtemplate_itemclass join resolves MisDescentItemMaxsLuckyCharm to class 26463 and template 111199. The template is character-bound and excludes trade and lockbox storage. A search of class names for Maxs, LastNote and Seism found only the charm. This leaves the note, armor and data representation open. Check localized item names and usable objects next.

A fresh web search for Crowley, Karloff, Take it or Leave it and the charm produced no independent route mapping. Rechecked the cached [Seismic Situation](https://tabularasa.fandom.com/wiki/Seismic_Situation) and [Operation Wolves Den](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den) pages. The former explicitly mentions the charm, matching 1550. Neither page identifies the two numeric follow-up IDs. Keep the earlier confidence levels.

## 1470 · Take it or Leave it

Client 1.16.5.0 missionconversation 13067–13071 describes a fallen soldier and the request on his PDA. The one missionobjective row points to 13229 and blank 13230. Objectiveconversation 1470/1/1777/1 uses 13231 for Crowley's question, 13232 for the return of the armor and note, 13233 for reporting the note alone and blank 13234. Creaturenamelanguage supplies Corporal Max Dobeck 9690, Specialist Crowley 9691 and Agent Karloff 9693. The 00900 World had Crowley, no creature with either other name and free pool and creature ID 820021. Crowley's marker uses her pool position and an unnamed indicator.

[Seismic Situation](https://tabularasa.fandom.com/wiki/Seismic_Situation) sends the player back to the area where 1470 started, then inside Bane tunnels. [Operation Wolves Den](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den) places the drill north of the exit and describes a nearby capture point. Confidence 0.5 for the relative route. Searches for the mission title, Antaeus and Dobeck plus the cached Ellatha and TaRapedia pages yielded no independent coordinates or payout. No matching armor or note surfaced in the English item template or map marker names.

Migration 20271227001000_Descent_dobeck follows 20271227000900_Descent_fortuna. The following decisions are **ESTIMATE** 0.3.

- Place Dobeck at (109, 253.8, 445) on a 27.7 square metre polygon in region 1569 with a two-way client-floor walk to the Drill. The candidate lies 164 m along positive Z from waypoint 305. Other zone notes disagree about the compass axis, so verify direction in Descent. The exact tunnel entrance and console route still need confirmation. Revisit the location with the seismic survey.
- Use Captain North's stationary male human model and appearance with pool pose 7, as for Norton on Plateau. The Bootcamp corpse object 21081 has only augmentation 52 and failed to produce an NPC in the initial runtime test. A prone contact carries the mission offer and name without adding a global exception for usable objects.
- No prerequisite. Level 46, 60000 XP, 3450 credits and a choice of 33749, 24364, 39876 or 19693 from 1465, another single delivery to a Descent contact. Treat the note and armor as dialogue until evidence for separate inventory items emerges. Reply 1 saves 1470001 = 1 and reply 2 saves 1470001 = 2. Require both the rewarded mission and its decision for future variants. No follow-up is enabled yet.

## 1488 and 1550 · Seismic Situation

Migration 20271227001100_Descent_seismic follows 20271227001000_Descent_dobeck. The 01000 World contained neither variant. Existing Crowley 510158 gives the mission. The keyboards are personal scene objects, so the migration adds no public pools. It moves Dobeck 820021 in a reversible delta.

Client 1.16.5.0 missionconversation 13287–13291 and 14034–14038 agree except for the extra charm in 14036. Missionobjective and objectiveconversation give the following three downloads. All use flag 1. The two versions have identical objective labels and console responses. The English class name for 26463 confirms Max's Lucky Charm.

| Console | Package | 1488 label, body, reply | 1550 label, body, reply | Estimated position on map 2047 |
| --- | ---: | --- | --- | --- |
| Upper | 1774 | 13292–13294 | 14039–14041 | 182.67, 282.2, 115.2 |
| Lower | 1775 | 13295–13297 | 14042–14044 | 222.9, 272.3, 128.2 |
| Master | 1776 | 13298–13300 | 14045–14047 | 254, 282.2, 116.93 |

The client map has two industrial tunnel entrances. The one at (177.5, 240.5, 37) connects through the ramp at (265.5, 240.5, 37) to control room 7047 at (218, 272.5, 117). The map has three separate banks of four Bane monitors here. The other entrance at (333.25, 260, -54) heads toward room 7049 and monitors grouped around X 555. [Seismic Situation](https://tabularasa.fandom.com/wiki/Seismic_Situation) describes the tunnels, ascent and three nearby consoles, with 1470 starting in the same area. [Operation Wolves Den](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den) places the drill north of the exit. From the first entrance the Drill waypoint is in the positive Z direction. This supports that interpretation for this route. Check the compass in the client. Title and coordinates searches supplied no exact placements.

The cached Seismic page gives Crowley, 1470, radio completion, 280000 XP, 9400 credits and the four armor options at confidence 0.5. The following reconstructions are **ESTIMATE** 0.3.

- Move Dobeck to (157.84, 239.84, 40.16) outside the first entrance. The original guess was over 400 m away. Place the upper and master keyboards on the two high banks and the lower one beneath them. Which high bank is master is unresolved. The initial upper point (180.9, 282.2, 117.1) failed the floor walk to lower. The revised position passes.
- Use class 10519 Bane CommLink Terminal as in Ashen 1497. Its NPC conversation uses Converse 142 argument 1. No Descent console name override was found. All three are available together, as in Abyss 1333. Require three distinct completions in any order.
- Use level 46 as on 1470. Require the rewarded 1470 and decision 1 for 1550, decision 2 for 1488. Only 1550 issues template 111199. Treat the charm as an assignment item removed on abandonment or reward. Retention beyond payout and the choice mapping remain unconfirmed.
- Use the same rewards on both paths. World class bands and quality IDs 4 and 5 match the wiki's Experimental Graviton vest 45 (26687), Experimental Hazmat vest 44 (22465), Prototype Reflective helmet 44 (122508) and Experimental Motor Assist helmet 43 (45976). Manufacturer and icon matches remain unverified. Neither numeric Wolves Den follow-up is wired in this migration.

## 1489 and 1490 · Operation Wolves Den

Migration 20271227001200_Descent_wolves follows 20271227001100_Descent_seismic. In the 01100 World, creature and pool 820022, name 9693 and package 1778 had no conflicting contacts. The client names Agent Karloff 9693. Both objective conversations use 1778 and flag 1. The delivery ends at Karloff.

| ID | Mission texts | Objective | Karloff reply | Estimated predecessor |
| --- | --- | --- | --- | --- |
| 1489 | 13301–13305 | 14116, 14117 | 14118 adds Max's favorite weapon | 1550, returned armor |
| 1490 | 13306–13310 | 14127, 14128 | 14129 ends after the data | 1488, note only |

The earlier comparison of the briefing and finish missed a difference in the objective replies. Both English variants of 14118 mention the weapon and both variants of 14129 omit it. The charm in 14036 and the extra gift in 14118 supply a reason to pair the two generous outcomes. The client offers no explicit numeric link. The extra letter in 13307 carries no weight. Searches for Karloff, Max's favorite weapon, Dobeck, the charm and the two mission titles found no independent mapping. Only the English language tables were available locally.

[Operation Wolves Den](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den) supplies radio acceptance after Seismic Situation, ten minutes, X 121 and Z 463, 9400 credits, four level 45 Prototype armor options and no follow-up. [Seismic Situation](https://tabularasa.fandom.com/wiki/Seismic_Situation) describes the immediate call. Confidence 0.5. The wiki leaves XP blank or unknown and lists no weapon. The following decisions are **ESTIMATE** 0.3.

- Use the mapping above and require both the rewarded predecessor and matching 1470001 flag. The radio offer follows payout on map 2047. Start the 600-second deadline on acceptance and stop it at the data conversation. Reoffer on map arrival or entry within 12 m of the Bane tunnel entrance at (177.5, 242.2, 37). An active or rewarded assignment blocks both sources. A failed journal row now goes through the normal repeat and eligibility checks. Separate retry missions remain protected by CanAdmit.
- Place Karloff at Y 258.2 in region 1569 and copy the stationary human appearance of Agent Earhardt 810010. Nearby regions 1858 and 1859 are different surfaces. Client-floor walks from all three keyboards pass in both directions. No separate data item was identified.
- Level 46 as on Seismic Situation. Use 130000 XP as on Descent 1539. Match the four listed Prototype types using World quality 5, class band 45–49 and English names. Bio vest 46393, Mech gloves 46449, Stealth helmet 46497 and Graviton legs 46425. Manufacturers and icons are unverified.
- Treat the weapon in 14118 as a fixed extra reward only on 1489. Client physical names and template labels have no named Dobeck weapon. Template 115851 is a generic physical rifle in the 46–49 band with Prototype quality, basic rifle skill and an existing weapon definition. Its identity, quality and the grant at payout are estimates. Check inventory space for both items. Revisit if a historical item record surfaces.

## Set 6 preflight · 27 December 2026

Compared client 1.16.5.0 mission and objective text, creature names, archived MMO DB entries, cached wiki articles and Ellatha. A fresh web search did not settle the level discrepancy or supply numeric patrol locations. World 01200 has no creature rows for name IDs 9669, 9705, 9670, 9338, 9337, 9339 or 9753. Check anonymous console classes and existing control point actors separately.

- 1467 (13048–13052, 13163–13165). One beacon at any Phi Resonator satisfies the sole client objective. [MMO DB, August 2008](https://web.archive.org/web/20080829155557/http://tr.mmodb.com/quests/beacon-in-the-night-340.php) and [Beacon in the Night](https://tabularasa.fandom.com/wiki/Beacon_in_the_Night) agree on Field Sergeant Tick (9705), 140000 XP and 7050 credits. MMO DB lists level 45 and the wiki requires 46. Verify whether quest level and minimum acceptance level differ. Wiki choices are a shotgun, leech gun, RPG launcher or net gun. Check the client action and template IDs before choosing equivalents.
- 1468 (13053–13057, 13099–13110). [MMO DB, December 2008](https://web.archive.org/web/20081202022625/http://tr.mmodb.com/quests/drill-instructors-338.php) and [Drill Instructors](https://tabularasa.fandom.com/wiki/Drill_Instructors) agree on Captain Maddox (9669), four named kills and 9400 credits. MMO DB places him at Antaeus Hollow in the bestiary and lists level 45 on the quest. The wiki marks level 46 uncertain and lists four modifications. XP is unresolved. Use the client ordering below even though both lists start with Gissa.
- 1563 (14261–14268). Briefing and summary identify roaming Kael, **15** Mal Dys Elite Guard kills and turn-in at Specialist Crowley. Match creature name 9753. Exclude Cuthah Elite Kael 9764 and unrelated guards. Confirm how the spawns relate to control point changes and check the giver separately.

| 1468 client objective | Name ID | Ellatha enemy type | Location evidence |
|---|---|---|---|
| 1 [Vaasti](https://www.ellatha.com/tr/bossnpcview.asp?key=Preceptor+Vaasti&id=72) | 9670 | Lightbender | Northwest of Drill |
| 2 [Maalev](https://www.ellatha.com/tr/bossnpcview.asp?key=Preceptor+Maalev&id=73) | 9338 | Caretaker | Patrol around Mal Dys Upper |
| 3 [Kai Zul](https://www.ellatha.com/tr/bossnpcview.asp?key=Preceptor+Kai+Zul&id=74) | 9337 | Thrax Hunter | South of Mal Dys Lower |
| 4 [Gissa](https://www.ellatha.com/tr/bossnpcview.asp?key=Preceptor+Gissa&id=71) | 9339 | Thrax Technician | Approach path to Virgil |

The Ellatha entries reference Targets of Opportunity. They support type and area. The client supplies the association with 1468. No exact coordinates, paths or spawn rates were given. Verify against terrain and both ownership states before assigning estimates.

### Beacon interaction and floor survey

Client missionobjectiveindicatorlanguage 237 reads Predator Radio-Control Beacon. 381 is the generic Phi Resonator label. No dedicated Predator console appeared in the usable class search. 22099 has a radio label but its internal name marks it as a deleted duplicate. **ESTIMATE 0.3** Prototype a separate personal Bane switch 7468 beside each named resonator, using indicator 237. The client gives 7468 and 7469 the same argument 1 and states 55/56. The existing Plateau Mountain Spring Toxins console uses 7468. Keep capture class 26486 separate and preserve CP 34. Check clearance, line of sight and competing capture prompts before committing positions.

The static mesh name survey within 100 m found no repeated radio console installation. The consoles near Lower are down in the seismic room. Sampled up to 20 polygon centres per point with area above 1, distance 9–26 m and height difference under 6 m. Required a complete navmesh path from the associated waypoint and client-floor travel in both directions. These are survey results only. Ownership, collision with spawned objects and actual use remain untested.

| Waypoint → CP | Passing samples | Example X, Y, Z | Walk |
|---|---|---|---|
| 299 → 35 | 15/20 | -540.87, 725.80, 66.73 | 122 m |
| 301 → 36 | 13/13 | 544.00, 470.15, 302.70 | 50 m |
| 303 → 37 | 1/1 | 259.20, 333.10, 54.40 | 74 m |
| 305 → 38 | 6/6 | 105.60, 240.75, 208.00 | 99 m |

Avoid disconnected regions 693, 769 and 712 at Virgil's. Region 81 near (-510.56, 722.72, 59.84) and (-519.20, 724.40, 80.90) ended 2.00 and 1.72 m above the expected floor respectively. Sample more points on the broad Lower polygon before choosing a placement.

### 1467 implementation · 20271227001300_Descent_beacon

Rechecked the cached mission and bestiary records and searched online for Field Sergeant Tick and the mission title. No finer placement or resolution of the level discrepancy surfaced. The [2008 quest entry](https://web.archive.org/web/20080829155557/http://tr.mmodb.com/quests/beacon-in-the-night-340.php) explicitly labels 45 as the level. [TaRapedia](https://tabularasa.fandom.com/wiki/Beacon_in_the_Night) lists 46 as a requirement. The client text does not specify a minimum.

- **ESTIMATE 0.3** Use display level 45 and no additional level gate or prerequisite. Place Tick 820023, name 9705, modeled on Supply Sergeant Chen, beside Crowley at (124, 382.6, 588.1). Antaeus Hollow already serves the resonator missions through Maddox in the historical bestiary. Tick gives and receives the mission.
- **ESTIMATE 0.3** One private switch per named resonator, independent of control. Use 7468 with argument 1 and states 55 → 56 as in the survey. All four sequences share scenario 1 result 1. The first flip disables the others. The display counter 13165 belongs to the first client text slot, separate from the scenario key. Four unnamed markers avoid reusing 237 as the same indicator primary key.
- **ESTIMATE 0.3** Use the surveyed Upper, Lower and Drill samples. Replace the first Virgil's candidate after a hostile draw from 531163 came within 10.1 m. All 15 walkable candidates in that initial sample were within 19 m of hostile draws. The next stand at (-572.60, 716.05, 58.20) had 41.0 m clearance but failed the reverse floor check to 299. The final stand (-573.07, 715.13, 83.07) is 46.4 m from the resonator and 42.4 m from the nearest sampled hostile. Check sight lines to the resonator in the client.
- **ESTIMATE 0.3** Four prototype templates map the wiki's choices to client physical classes. 11964 shotgun 28333, 12064 virulent leech gun 28032, 12004 cryogenic grenade launcher 27952 and 48374 incendiary net gun 28090. Each weapon's class range includes 46. No matching cryogenic rocket launcher surfaced in the class search. The grenade launcher preserves the damage type and launcher role. Manufacturers remain unverified. Keep the documented 140000 XP and 7050 credits.

### 1468 implementation · 20271227001400_Descent_drill

The client order and archived enemy types are in the [Set 6 preflight](#set-6-preflight--27-december-2026). A fresh search for Maddox, Drill Instructors, Vaasti and Gissa yielded no additional coordinate, XP or patrol evidence. The client map labels on 1654 resolve the compass convention. Northeast AFS at (115,418), Northwest AFS at (-385,431) and Southeast Bane at (92,-133) put north along positive Z and east along positive X. Objective 1 starts at 13099 and counters descend from 13110 to 13107. Each kill uses its own creature ID and counter 0. No forced order.

- **ESTIMATE 0.3** Use MMO DB level 45, no minimum level gate or prerequisite, as for 1467. Captain Maddox 820024 uses Captain North's appearance at (132,382.6,588.1) near Crowley. The archived bestiary places Maddox at Antaeus Hollow. 9400 credits are documented. Use 280000 XP from the comparable three-site Seismic Situation with the same credit reward.
- **ESTIMATE 0.3** The four named modifications map to grade 5, the highest grade found in itemtemplatelanguage. Use armor modules 122967 body, 122977 mind, 122992 spirit and weapon module 123162 critical hit. Marshes Rest and Recreation provides the same family at grade 4.
- **ESTIMATE 0.3** Use the local 820015 Light Bender, 531027 Caretaker, 531028 Hunter and 531026 Technician attacks and classes in the order above. Use 820015's level 46, 10406 health and 340 armor. Single public spawns 820025–820028 respawn in 50 seconds like Maximillian. Keep them independent of capture garrisons. The exact coordinates, 12 m markers and Maalev's three patrol steps with two-second pauses are estimates.

The first Gissa survey capped distance from the point at 78 m and found at most 31.2 m clearance on the approach. Expanding the search and checking both directions from each local waypoint yielded these candidates. Distances are to the closest sampled pre-existing hostile from the 01300 survey, which does not guarantee clearance from a changing garrison.

| Preceptor | X, Y, Z | Waypoint | Sampled clearance |
|---|---|---|---|
| Vaasti | 86, 240.27, 293.47 | 305 | 72.8 m |
| Maalev | 556.56, 475.62, 240.16 | 301 | 82 m approximately |
| Kai Zul | 217.47, 332, 52.8 | 303 | 106 m |
| Gissa | -600, 712.27, 106.8 | 299 | 74.3 m |

### 1563 follow-up

A fresh search for Destroying Dystopia and Mal Dys Elite Guard and a check of cached archives found no independent mission record. The client class table distinguishes Bane_Kael_Armored 3901 from Standard 4046, boss forms 25413/25414 and CP boss 29052. The name 9753 alone does not determine the class. Compare World 567031 (3901) and 531088 (4046) and their different actions before choosing. Check the client floor on each patrol segment and time natural respawns for fifteen kills.

### 1563 implementation · 20271227001500_Descent_guard

Client 14262 explicitly names Specialist Crowley as receiver, Antaeus Hollow, Mal Dys and fifteen Elite Kael. The briefing (14263) describes roaming guards. 14266–14268 supply the sole kill objective and counter. Match the exact name 9753. The 01400 World already contains Crowley 510158 (9691, package 1777). Fresh searches for the title with XP, Crowley, Kael and Mal Dys did not establish the offer, rewards, respawn or patrol coordinates. The archived quest lists lack an independent entry. Keep the following choices provisional.

- **ESTIMATE 0.3** Use Crowley as giver and receiver because the summary says to report back to her. Offer independently of the Dobeck choice. Level 46, 280000 XP, 9400 credits and choices 36359, 21120, 39876 or 28654 follow the same city's soldier hunt 1471.
- **ESTIMATE 0.3** Use armored non-boss Kael 3901. Its existing Centurion 567031 and standard Kael 531088 use the same four attack types. Use the higher Plateau damage set (53135, 53136, 54011, 58003), with 10406 HP and 340 armor like the 1468 enemies. Combat difficulty still needs client testing.
- **ESTIMATE 0.3** Three single public guards share a creature template and each has a two-stop patrol, two-second pauses, 12 m marker and 30-second respawn like the local soldier pool. Keep them independent of control ownership. Anchor the patrols around the client city marker (540,472,402), with a route from Upper waypoint 301.

The first patrol design passed spacing against other spawns but came within 14.2 m and 15.5 m of the 1467 and 1468 routes. Repositioned all three to keep their paths apart and give those missions room. The revised segments start at (585,482.82,413.8), (647.8,487.39,460.3) and (578.27,495.37,514.13). Recheck with the other control owner and in combat.

## Set 7 · Inferno evidence before placement

- **1461** Client text 13010–13014 sends the player to meet Captain Shaw (9666) along the road from Fort Virgil. Objective 3, package 1753 and response 13020 precede escort objective 2. Shaw stays to fight the ambush while part of his unit follows the player to Corporal Richardson (9668) outside Inferno. Objectives 5 and 6 have placeholder text. See the implementation notes below for the giver and deadline evidence recovered from the cached mission listing.
- **1528** Text 13635–13643 identifies Richardson as the sender. Locate the entrance, then talk to Captain Marcus Kayle (9712) inside, package 1791 and response 13899. Distinguish the full rank in 1461 from the other Richardson names 9024 and 10236.
- **1505** Text 13435–13441 places the holdout around the Eloh artifact at the back of the outpost. Objective 3 explicitly requires Hunter Lord Sarbuk (9723), even though the briefing omits him. Preserve the recapture goal and report to Major Dockery (9711). The text does not establish a separate order between killing Sarbuk and recapturing the outpost.

Searches for the mission titles with Shaw, Richardson, Kayle and Sarbuk yielded no corroborating walkthrough. In the 01500 SQLite copy none of the five named creatures exists and 2163 has no spawn pools. Enabled links 107 and 129 use each other's landing points and a 6 m radius. Check arrival protection and squad return before relying on them.

The client floor probe found two-way approaches from the exterior link to (26.93,443.14,-299.12) and (26.93,440.32,-287.12), and from the interior link to (188.17,32.69,43.98). Several nearby exterior points including (46,444.2,-316.4) failed in both directions. These are geometry samples only. Test the full escort, proximity triggers and both transfers separately before selecting positions.

### Inferno route and abandonment checks

The [March 2008 patch 1.6 notes](https://www.engadget.com/2008-03-26-tabula-rasa-patch-1-6-going-live-soon.html) record a fix for the number of spawns removed on abandoning Raging Inferno. This supports cleaning up mission spawns on abandon (secondary source, 0.5). The note does not identify which actors or how many. Test two players at Shaw, abandon one escort, and check that the other party, shared contacts and fresh retry remain available.

A client floor survey from the outpost toward Camp Cato found four possible starting points. Both directions passed at 0.6 m half-width between each point and the exterior approach (26.9251,443.13852,-299.1158). These are measured samples from the 01500 World, with no NPCs placed.

| Candidate XYZ | Approximate walk to approach | Forward floor samples |
| --- | ---: | ---: |
| -304, 505.6, 20 | 479.7 m | 924 |
| -280, 497, 0 | 445.9 m | 860 |
| -170, 441.2, -113.2 | 275.5 m | 545 |
| -74.4, 441.2, -214.8 | 135.2 m | 266 |

The closest existing spawn pool centre to any of these forward samples was 531166 at 205.89 m in 3D. Recheck patrols, visibility, actor following and aggro after placement. The final 18 m from the approach to link 107 passed in both directions. Keep Richardson clear of its 6 m trigger. A direct navmesh query from waypoint 186 stopped near (-247.6,688.6,-399.2). The reverse stopped near (-285.6,673.2,-395.2). This leaves a gap in the tested route from Fort Virgil.

**Camp Cato to Inferno.** The combined walk from 361 to 107 passed the client floor and 0.6 m half-width checks in both directions. Follow these X/Z bends in order from Camp Cato, reversing them on return.

1. From (-248.4, -323.4) go through (-301.5, -270.9), (-294.25, -237.95) and (-335, -205). The direct path clipped a knee-high obstruction.
2. Use (-398.48, -183.93), (-410, -177) and (-380, -171). At the next turn use (-254, -161) downhill and (-253.4, -161) uphill. Using the downhill bend in reverse produced a 1.11 m step where the floor check allows 1.10 m.
3. Continue via (-278, -125), (-304, 20) and (26.9251, -299.1158) to the entrance.

The outbound walk covered 1,172 m in 2,227 floor samples and the return covered 1,163 m in 2,210 samples. The nearest pool with a faction 0 first creature was mortar 592293 at 170.33 m outbound and 174.09 m returning. This checks static centres only. Check actual movement around the narrow uphill turn in normal play.

### 1461 implementation · 20271227001600_Descent_reinforcements

The 01500 World had no rows at 820032–820035 in creature, appearance, pool or NPC package. The four objective text pairs in the client are 13018/13019 (3), 17597/17598 (5), 17599/17600 (6) and 13021/13022 (2). Shaw has the only objective conversation, 3/1753/1/1. The English mission text does not identify the original giver. Medic Hollander (9667) falls between the two names in the client but has no mention in the briefing. Name order alone does not establish a role.

The cached [Raging Inferno listing](https://tabularasa.fandom.com/wiki/Raging_Inferno) and [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list) both give the initial offer to Captain Maddox (820024). The walkthrough calls the interaction with Shaw acceptance. Client objective 3 resolves this as the dispatch conversation. Start the ten-minute deadline there, with no deadline on reaching Shaw. The listing gives level 46, 130,000 XP, 6,900 credits and Electric, Virulent, Fire and Ice resistance debuff options at Richardson (0.5). This replaces the provisional Montefell offer and armor rewards before migration release.

- **ESTIMATE 0.3** Independent offer. The listing supplies no prior mission. Use grade 5 as on 1468. Client itemtemplatelanguage confirms weapon modules 123167, 123202, 123177, 123182 in listing order.
- **ESTIMATE 0.3** Shaw (820032) stands at (-170,440.72,-113.2), using North's appearance. Richardson (820033) stands at (26.9251,443.13,-299.1158), using Chen's appearance. This gives a measured 275.5 m escort on the lower approach and keeps Richardson's 6 m arrival area outside the door. The nearest sampled hostile from the prior survey was 193.93 m from the walking track.
- **ESTIMATE 0.3** Resolve the two placeholder steps privately when Shaw divides his unit. Use two personal invulnerable followers as in the 1351 escort model. Infantryman 8716 and Shotgunner 8718 are client names used by Landing Zone reinforcements. Templates 820034 and 820035 use the local Chen and Arvis models, move at 9/5 and start one and two metres along each horizontal axis toward the road. They have no public pools. Shaw remains available for other players. The ambush is described in the dialogue. No independent combat objective was found.
- **ESTIMATE 0.3** Delivery uses the player's arrival during step 2 and removes both followers. As on 1351, the trigger does not separately require proximity of each soldier.

The [TR MMO DB Descent list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/) gives level 45. Use the mission-specific listing's 46 for display, without imposing a new minimum-level gate. The cross-reference classifies the title as an instance mission from its destination name. Text 13011 explicitly places this escort on the exterior battlefield, so its completion area stays on 2047.

### Set 7b leads · check before implementing

The cached [TR MMO DB series](https://web.archive.org/web/20120731163711/http://tr.mmodb.com/quests/seriesname-inferno_at_the_outpost/) starts with 1528 and lists 1505 next, both level 45. No 1461 prerequisite was found for 1528. [Inferno at the Outpost](https://tabularasa.fandom.com/wiki/Inferno_at_the_Outpost) gives Richardson to Kayle, 75,000 XP and 4,800 credits. The four Class IX items match World templates 45068 (advanced med pack), 118909 (power charger), 111050 (cryogenic grenade) and 111040 (incendiary grenade). Quantities and choice rules remain open. [Tenacity](https://tabularasa.fandom.com/wiki/Tenacity) explicitly requires 1528 and lists 150,000 XP, 7,200 credits and four weapons. Check manufacturer and level variants against client classes before selecting templates.

### 1528 implementation · 20271227001700_Descent_outpost

Predecessor 01600 already places Richardson (820033). ID 820036 was free in creature, appearance, NPC package and spawn pool. Client 13635–13639 identifies the handoff. Objectives 13640/13641 and 13642/13643 put discovery before the conversation with Captain Marcus Kayle (9712, package 1791, flag 1, reply 13899). The [archived quest entry](https://web.archive.org/web/20081202022828/http://tr.mmodb.com/quests/inferno-at-the-outpost-348.php) gives level 45 and the same contacts. The [mission listing](https://tabularasa.fandom.com/wiki/Inferno_at_the_Outpost) supplies 75,000 XP, 4,800 credits and four Class IX items. Additional searches for quantities and Kayle coordinates found no corroborating results.

- **ESTIMATE 0.3** Allow an independent offer at Richardson. The archived series begins with 1528. Credit discovery on arrival in 2163 using the same map-area pattern as Ancient Mysteries. Show the outside marker at link 107 on 2047, then show Kayle inside 2163. Use 6 m marker radii.
- **ESTIMATE 0.3** Kayle uses North's appearance. Place him ten metres down the tested hall at (188.1737,32.69,43.9795), outside return link 129.
- **ESTIMATE 0.3** Give all four stacks, matching the same four supply types on Spoils of War (1326). Class IX client classes 22551, 28500, 26300 and 26290 map to templates 45068 ×2, 118909 ×2, 111050 ×4 and 111040 ×4. The listing omits stack sizes and selection rules.

### 1505 Tenacity · 20271227001800_Descent_tenacity

Client 1.16.5.0 conversation 13435–13439 points to Major Dockery's stand near the Eloh artifact at the back. Kayle 9712, Dockery 9711 and Hunter Lord Sarbuk 9723 match the three objective pairs 13440/13441, 13615/13616 and 13633/13634. No objective dialogue package or counter establishes how to recapture or report. The series and reward listings above support level 45, 1528 first, Kayle as giver, 150,000 XP and 7,200 credits (documentation 0.5). Searches for Hunter Lord Sarbuk and Outpost Inferno with Dockery yielded no additional walkthrough.

- **ESTIMATE 0.3** Use one of four uncommon templates covering level 45. The wiki names Animatics Laser Cannon (12087, class 27263), Shinobi Incendiary Shotgun (11967, 27298), ChiTech Pulse Chaingun (12033, 27045) and AccuMax Cryogenic Injector Gun (12147, 26983). Client physical names confirm types and level bands. They omit manufacturers. Prefer the standard uncommon set as in Plateau's Bloodhound over elite or duplicate variants.
- **ESTIMATE 0.3** The lower temple plates near (526,-6,-112) in 2163 fit the holdout. The Logos dispenser lies separately near (549,3,-248). Place Dockery 820037 with Chen's appearance on the west side, three Thrax Soldiers 531029 in pool 820038 on the approach, and Sarbuk 820039 on the east side. Use Hunter 531028 attacks at level 46 with 13,494 HP and 340 armor. Use 3 m scatter for soldiers and 8 m combat markers. These IDs were free at 01700.
- **ESTIMATE 0.3** As in Holy Vengeance, credit the squad's cleared pools, including existing clears in the copy. A single Hunter occupies the boss pool. Accept either combat order so an early pull cannot strand the squad. After recapture, enter 5 m of Dockery to report. Require all three objectives and pay at Dockery. No extra player flag or invented conversation.

### Kayle landing · 20271227001900_Descent_kayle

The previous Kayle position was on the far side of the return link. Sampling the first 1505 leg against link 129 entered its six-metre radius at (188.39,32.50,39.48). A floor check alone missed the transfer. **ESTIMATE 0.3** Move pool 820036 and the second 1528 marker to the flat interior landing (189.96,24.69,4.02). Keep the original links. The tested route from the arrival goes via (190,32.5,32) and (190,25.29,9.03). The client floor check passed both ways at 0.6 m half-width. The direct diagonal clipped an obstacle beside (188.6,31.29,28.5).

### Set 8 · Interception and Betrayal · 20271227002000_Descent_albright

01900 had no definition for any of 1502–1504. No actor used name 9707, 9709 or 9710. Pools and creature rows 820040–820049 were free. Package 1790 was unassigned. This set reserves 820040–820041 and adds that package to Dockery 820037. The old cross-reference joined Interception to unrelated Plains and Plateau prerequisites by title. The Plateau mission is 1189. The cached [Interception (Descent)](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29) page matches the distress call and Albright dialogue verbatim apart from spelling. Use that qualified title in chain lookups and exclude 1503 from generic title and series joins. The [archived Descent list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/) gives level 45. Web searches for Rogers, Albright, McAllister, Dockery and the Prodigy repair tool found no further walkthrough.

- 1503. Client 13423–13429 identifies the discovery and turn-in, with no separate objective dialogue. Lieutenant Rogers 9707 sends the player to Scientist Luther Albright 9710. Prefer the client's Luther over the wiki's Luthar. The qualified page supports 1528 first, 150,000 XP, 7,200 credits and the four weapon types at confidence 0.5. **ESTIMATE 0.3** Use one uncommon choice in the level 45 band. Direct Repair Tool 18288 (28718) follows Abyss Hyper Links. Area Repair Tool 119102 is another possibility. Pulse Disperser 12075 (27165), Rifle 11937 (27228) and Laser Torqueshell Rifle 12123 (27384) match the listed types. Manufacturers are absent from physical names.
- **ESTIMATE 0.3** Place Rogers at (201,24.69,-7) near the entrance bend using North's appearance. Use Yardley's appearance for Albright at (331,32.69,-257), near client workstation meshes at (321,32.5,-262). A 5 m discovery circle leads to the debrief. From the [main route](descent-inferno-route.csv) leave leg 1 at (202.73,24.69,-9.18) for Rogers and leg 3 at (354.25,32.69,-274.72) for Albright. The two short paths passed in both directions at 0.6 m half-width.
- 1504. Client 13430–13434 and 13827–13829 give Albright to Dockery via package 1790, flag 1. Class 26427 is Albright's Letter, Mis_OutpostInferno_Letter, template 111175. [Betrayal](https://tabularasa.fandom.com/wiki/Betrayal) gives 1503 first, 75,000 XP, 4,800 credits and the four quantities. The [archived entry](https://web.archive.org/web/20081010175404/http://tr.mmodb.com/quests/betrayal-350.php) supports level 45. **ESTIMATE 0.3** Issue the letter on acceptance, consume it in the conversation, remove it on abandon and mark Dockery at 5 m. Give all four stacks together. Class IX EMP Bomb 111234 ×3 uses the Indra Caverns variant of class 26544 over duplicate 111245. Adrenaline Booster 118816 ×3, Concussion Grenade 111020 ×6 and Fragmentation Grenade 45448 ×6 match classes 28470, 26270 and 22965.
- **ESTIMATE 0.3** Keep delivery independent of 1505. At 01900 the approach to Dockery passed through the soldiers and within 15.9 m of Sarbuk. Move the assault to the northeast side of the artifact. The soldiers at (536,-5.91,-93) and Sarbuk at (546,-5.91,-101) stand 35.1 and 40.7 m from Dockery. A two-metre navmesh pool still sampled a point only 12 m from Dockery because the circle reaches a large polygon. Use point pools with group spacing. The last CSV point now marks the chamber approach. Continue west for Dockery or northeast to fight.

## Set 8b · Power Grab (1502)

The client gives Scout McAllister in 13416, one counter (13420–13422) and three numbered rows (13668–13673). No objective dialogue. Creature name 9709 and the cached [Power Grab page](https://tabularasa.fandom.com/wiki/Power_Grab) agree on Scout McCallister. Keep the client's spelling in both places. Major McAllister (10566) is a separate name. The page places the offer and return at Inferno, lists 7200 credits and names four armour rewards. The [archived Descent list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/) gives level 45. Both sources have confidence 0.5. Searches for the scout and the Inferno generators found no walkthrough with coordinates, use mechanics or prerequisites.

**ESTIMATE 0.3** Allow an independent offer at 820042, using Chen's appearance 510159 near the entry bend (191.53, 24.5, -10.13). Match 1503 and 1505 at 150000 XP. Offer one V03 uncommon item, following the Abyss armour rewards in Styx and Stones and Perimeter. Bio legs 19822, Graviton legs 24623, Mech helmet 33620 and Stealth helmet 39747 match the equipment types and level band. The physical names do not confirm the wiki manufacturers.

**ESTIMATE 0.3** Use the small movable generator 20594 (roughly 2.5 by 2.3 m). Class 3857 spans about 17 by 27 m. The smaller class has no use action. Follow 1427 with a personal detonator (7334, state 119, argument 1) beside each generator and share each distinct site with eligible squad members. Remove the spent device. Leave direct damage disabled with a placeholder 100 HP. Use 186 for the visible powered effect 30306 despite its quarter-health label, then 2 for alternate mesh 30184 and effect 30307. Check both visually. Client names 245 and 243 label the object and individual markers respectively.

| Site | Generator XYZ | Detonator XYZ |
|---|---|---|
| 1 | 287, 24.5, -95.2 | 285, 24.5, -95.2 |
| 2 | 334.33, 32.5, -277.47 | 336.33, 32.5, -277.47 |
| 3 | 421.07, 32, -282.87 | 421.07, 32, -284.87 |

**ESTIMATE 0.3** Positions and 6 m markers. The survey checked static terrain around each use point and walked both directions from legs 1 and 3 of the [Inferno route](descent-inferno-route.csv) with 0.6 m lateral clearance. Check visibility of the small device beside each dynamic mesh during normal play.

## Set 9 · Initial routing check

A second extraction confirms identical four-point instructions and package 1938 for 1553 and 1558. The [cached briefing](https://tabularasa.fandom.com/wiki/Into_the_Refuge) matches 14135 (1558) and the page lists Fortuna Smiles, 4700 credits and four Class IX items. The dialogue attributes that briefing to both contacts. Searches by title, ID, briefing and control points found no separate attribution for 14093. **ESTIMATE 0.3** Prefer 1558 for Fortuna after 1465 and 1553 for Merrick on the opposing branch. Check 1471 versus 1466 and the mutually exclusive delivery flag before seeding. The ownership check can use ControlPoints.Point.HeldByAfs, which includes clan-held points. Verify that the four named points can actually be held in the default configuration before gating progress.

On 02100 all five points have default owner 1 (AFS). Only 35–38 each link an AFS garrison, hospital and waypoint. Point 34 has only four Bane pool links. This supports the named four hypothesis. Keep the condition on entry separate from the exit. MapLinkManager.Contains checks a horizontal circle with 12 m vertical tolerance. The client marker is on solid floor at y 146.4. At the same z, x 248.49 still has floor at 146.2, while x 245.49 has none in the sampled height range. A trigger centred directly on the marker would fire before the jump. Check the westward drop and a safe return landing.

[Race to the Finish](https://tabularasa.fandom.com/wiki/Race_to_the_Finish) gives a 30-minute clock, Hatch to Ezekiel, 9600 credits and four recipes (cached wiki 0.5). Verify the XP field marked None. Client 14204 and 14206 confirm the drill deadline and package 1940. MapUsables already runs mining core drill 25263 at (-178.59, 99.68, 182.82). Inspect the consequences of changing its state for a squad.

The Refuge has two service pools. **ESTIMATE 0.3** Use AFS Field Medic 500243 (-190.5, 1.55, 143.3) and Eloh Sanctuary 500242 (-23.8, 11.07, 56) as research anchors for the landing and chamber. Both have client floor. The static navmesh does not connect them. The walk from the medic stops at x -61.25 and the reverse walk at x -39.8 near z 56. Three attempted joins failed client-floor sampling in both directions. Inspect dynamic bridge, transport and door objects before selecting an interior route. These were pre-implementation measurements on 02100.

## Set 9a · Into the Refuge (1553 and 1558)

The [December 2008 MMO DB entry](https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php) gives Merrick, speaking with Lt. Hatch, level 45 and reward 4700. The [wiki entry](https://tabularasa.fandom.com/wiki/Into_the_Refuge) names Fortuna and both briefing contacts, Fortuna Smiles, Hatch, 4700 credits and four Class IX items. Both sources have confidence 0.5. Title matching assigns both sources to both IDs in the generated cross-reference. Neither source identifies an ID. Searches for a walkthrough, jump, control requirement and XP yielded no more specific evidence. Client 1.16.5.0 has one conversation each (14269–14271 and 14272–14274), package 1938, flag 1. Hatch is 9747.

**ESTIMATE 0.3** Use 1558 on Kath's route (flag 1464001 value 1) after 1465 because its briefing matches the wiki with that prerequisite. Use 1553 on North's route (value 2) after Merrick's 1471. Both become available on meeting the branch contact's preceding task. Neither requires assassinating the other leader. Give 75000 XP and fixed 2/2/4/4 stacks as on 1528. Client classes 26544, 28491, 26300 and 26290 map to EMP Bomb 111234, Armor Charger 118900, Cryogenic Grenade 111050 and Incendiary Grenade 111040. Prefer 111234 to duplicate 111245 as on 1504.

**ESTIMATE 0.3** Check simultaneous AFS ownership of 35–38 on every pit crossing, even for an escorting squad member. The instruction to gain control and then enter suggests checking before transfer. Do not remove players or block exit on subsequent loss. Point 34 is independent. A failed jump returns the player to the rim with the access-denied message. This is a reconstruction of the entrance condition. No retail source confirms a universal lock.

**ESTIMATE 0.3** Link 820101 at (241, 130, 225) r9 catches the drop west of the client marker, starting at y 142. Landing and exit 820102 are at (-181, 0.555, 128) r4, in shallow water below the pond surface at 1.23. The return is on the surveyed rim (254, 146.36, 220). Rotations -0.46 and 1.57. Hatch 820043 uses North's appearance on dry floor at (-185, 1.555, 136) near the AFS Field Medic, outside the return volume. Marker radii are 6 and 5 m. The client-floor survey checked the trip both ways with 0.6 m lateral clearance.

### Set 9b survey · Race to the Finish

Two client ArchElohCorridorEndcapV01 objects (10246) face one another at (-65, 11, 56) and (-36, 11, 56). An Eloh projector (23093) stands on the chamber side. No bridge or transport object was found within 36 m of the gap. A local collision probe tried placing each of 10242, 26425, 26549 and 10255 at either end, aligned to the corridor. Even the unlocked coupler did not produce a walkable centreline. The western placement hit knee-height collision at both endcaps. The eastern placement left a gap. Do not treat any of these as a verified path. Check for an alternate route or a paired local passage between surveyed floors, including reverse travel and re-entry. No bridge object was added.

Ezekiel's name ID is 9749. A first pass through physical class names found no exact match for the four historical recipe names. Check crafting data, item descriptions and the branch's precedent for unavailable rewards before making a substitution.

### Set 9b · Sanctuary crossing and reward evidence

The 1.16.5.0 map shows two opposing closed endcaps. Neither the [Race to the Finish page](https://tabularasa.fandom.com/wiki/Race_to_the_Finish) nor the [archived quest series](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/) describes how the player crosses. Searches for Hatch, Ezekiel, the drill and the Refuge teleporter found no usable route description. The direct navmesh queries between the two service pools ended on opposite sides. The collision trials above ruled out a simple walk across the centre.

**ESTIMATE 0.3** Use two local pads like the Abyss Repair Yard passages. Pad 942 at (-67, 11, 56) is in the tunnel. Pad 943 at (-29, 10.96, 47) is on a clear patch inside the chamber, off the axis of the projector. Both use class 29648, type 1, rotation 0. The return pad has to work for players who abandon, time out or reconnect inside. Neither pad grants mission credit. The surveyed navmesh paths from Hatch to 942 and from 943 to the sanctuary service NPC passed client-floor checks in both directions with 0.6 m lateral clearance. The east walk ends at (-23.8, 11.07, 56). Keep this vendor separate from Ezekiel.

**Reward research for 1552.** The client itemtemplatelanguage table contains effect modules. On World 02200 the recipe table has zero rows producing templates 122999–123280, including all the matching grade 4 and 5 candidates. The [wiki's four recipe labels](https://tabularasa.fandom.com/wiki/Race_to_the_Finish) therefore need a documented substitution if no closer source is found. The zone already uses grade 5 for 1468, including Crit Hit Bonus 123162. Ashen Save the Queen and Pools Supply Master use grade 4 for similar effects.

**ESTIMATE 0.3 for the next migration** Offer one grade 5 module. In wiki order the candidates are Weapon Steal Power 123277, Weapon Crit Hit Bonus 123162, Weapon Steal Adrenaline 123262 and Armor Health Regen Bonus 123002. The client also lists tool 123092 and weapon 123207 for the last effect. The manufacturer and equipment slot are unconfirmed. Verify the XP field marked None and the actual choice packet. No 1552 reward is enabled by the crossing migration.

## Set 9b · Race to the Finish implementation

The client gives 1552 one objective (14204–14206) and conversation package 1940 flag 1 for Ezekiel (9749). The [mission page](https://tabularasa.fandom.com/wiki/Race_to_the_Finish) gives Hatch as sender, Into the Refuge as prerequisite, a 30-minute window, 9,600 credits and XP None. The [archived series](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/) supports level 45 and the credit amount. No stronger XP or recipe evidence surfaced. Migration 02400 uses zero XP and the four module substitutes above. The conversation stops the clock, so a timely arrival can be rewarded later.

**ESTIMATE 0.3** Either completed variant 1553 or 1558 unlocks the offer. Acceptance starts the timer. Hatch accompanies each runner privately and cannot die. His presence adds no separate objective. Across the sealed passage he rejoins his owner on the destination navmesh. Ezekiel uses Zuriel's appearance at (-18, 11.03, 60), radius 5 m on the surveyed chamber floor. Drill 134419591462928 uses state 56 while any local runner still needs the conversation and returns to 55 when the last stops. Verify the animation on the client. The packet states alone cannot establish the visual effect.

## Set 10a · Choosing Sides (1554)

The [mission walkthrough](https://tabularasa.fandom.com/wiki/Choosing_Sides) requires Race to the Finish and gives both recipients, the payout and item stacks. The [archived quest](https://web.archive.org/web/20081121021709/http://tr.mmodb.com/quests/choosing-sides-354.php) corroborates level 45 and 4,800. The client supplies 14096–14100 and 14275–14282. Both conversations take reply 1. Hidden objective 3 records the single choice. The unused conversation closes as in 1464. Only one recipient flag is written. Neither 1556 nor 1557 is a documented prerequisite.

**Location discrepancy.** Both officers already have the correct packages on 2051. Sherk 510142 (1487) stays at the reachable Gangus Outpost spawn, despite a different point in the same outpost on [his page](https://tabularasa.fandom.com/wiki/Colonel_Sherk). The seeded Welling 510144 (1792) at Dia Moroyo is on a disconnected navmesh island. A finer client-floor search did get within 3 m, so this alone does not establish an inaccessible NPC. Both the walkthrough and [Welling's location table](https://tabularasa.fandom.com/wiki/Field_Commander_Welling) place him in the Gangus Forward Base bunker. The recorded (-1124.4, 236.9, -671.4) has client floor 236.92 and a clear route from waypoint 252. No existing mission definition names 510144 as giver or receiver and no existing trigger uses 1792 on World 02400. Migration 02500 moves his existing spawn and updates the label. Rollback restores the original values.

**ESTIMATE 0.3** No dedicated Eloh Gene Data template turned up in client class names, English item names, notes or web searches. The Descent genetic marker already serves 1465. Use one assignment-bound Logos Receptive DNA (117042) to represent Ezekiel's data, consumed on delivery. Use 5 m markers, flag 1554001 (1 Sherk, 2 Welling) and a radio claim as in 1464. Grant all four stacks together, treating the unnumbered EMP bomb as one. No downstream missions are enabled by this migration.

### Set 10b leads

[Holding Point](https://tabularasa.fandom.com/wiki/Holding_Point) lists Race to the Finish as a requirement, yet the briefing and debriefing describe opening the way in. Check whether acceptance during the race best matches the physical route. The guide supports continuous Bane waves, containers in the tunnels and a final return to the entrance. Client objective order is 1 → 3 (1938, reply 1) → 2 (six insertion points) → 4 (cover). Classes 26465 and 26464 are the Refuge parts and bomb, templates 111202 and 111201. [Pretty Distraction](https://tabularasa.fandom.com/wiki/Pretty_Distraction) lists no prerequisite, a right-wall backtrack, one or both reliquaries and a return to the hologram. Client 14192 specifies room entry alone.

**ESTIMATE 0.3 for candidate sites only.** The 403 placed entities on 2156 include six Bane road signs (20618), each near a Bane light (10300). There are no matching static supply crates. The default navmesh routes from Hatch to all six failed client knee clearance near (-136.8, 5.3, 1). A separate floor search from Hatch via (-206, 11.97, -75) reached the following points within 3 m of their signs. Each segment passed both ways at 0.6 m lateral clearance. The longest sample step was 0.89 m. These are survey points, pending spawn, line-of-sight and combat checks.

| Sign entity | Nearby floor (X, Y, Z) | Approximate walk from Hatch |
|---|---|---|
| 134419591463808 | -312, 10.95, -112 | 490 m |
| 134419591463817 | -260, 11.49, -170 | 479 m |
| 134419591463826 | -220, 12.53, -165 | 468 m |
| 134419591463838 | -284, 18.95, -20 | 501 m |
| 134419591463856 | -313, 11, -80 | 471 m |
| 134419591463865 | -224, 10.95, -24 | 429 m |

The map has a static Eloh door at (-113, 11, 56) and projectors at (-127.12, 2.07, 0.81) and (-34.52, 11.01, 55.99). Check these against the hidden room description before choosing the hologram location. There are no placed class 10308 reliquaries.

## Set 10b · Pretty Distraction (1557)

The client gives title 14111, dialogue 14112–14115, and one visible task 14192–14193 to enter a hidden room. [The walkthrough](https://tabularasa.fandom.com/wiki/Pretty_Distraction) describes backtracking, two reliquaries and returning to the hologram. It lists no prerequisite, XP None, 4,800 credits and four level 45 recipes. The local notes and a further web search gave no exact room coordinates or chest contents.

**ESTIMATE 0.3** Use level 45, zero XP and one grade 5 module in the listed order. World 02500 has no recipes producing the matching weapon Debuff Sonic Resist 123197, armor Health Regen Bonus 123002, weapon Steal Health 123272 or weapon Armor Piercing 123147. This follows the substitution used in 1552. Neither chest grants additional loot.

**ESTIMATE 0.3** Use the small hologram 26713 with name 9078 beside projector 134419591463362 at (-129, 2.18, 3). The other projector is already in Ezekiel's chamber. Backtracking from the first passes through the Eloh door at (-113, 11, 56). The alcove at (-101, 11, 65) is off the centre line of the main corridor. A 4 m cylinder with 2 m half-height keeps ordinary corridor traffic outside. The actual retail room and any door animation remain unconfirmed. The static door has no usable state in the map data.

Class 10308 supports states 200 and 201. Follow Thunderhead Proof of Assurance for argument 1 and closed/open state order. Use private reliquaries and an optional hidden tally as in Pieces of History. Only entering the room is required. The turn-in with the hologram gives the selected reward.

### Set 10c · Holding Point reward evidence

The four consecutive World templates 115840–115843 match the [Holding Point weapon list](https://tabularasa.fandom.com/wiki/Holding_Point) in order, at quality 5 with the exact level bands and damage types. The second uses the client label Sonic Grenade Launcher. The internal class family is GrenadeLauncher, also used for the common Sonic RPG Launcher 8451.

| Template | Class | Client name | Level band |
|---|---|---|---|
| 115840 | 28391 | Laser Torqueshell Rifle | 48–49 |
| 115841 | 27968 | Sonic Grenade Launcher | 45–49 |
| 115842 | 28023 | Leech Gun | 44–48 |
| 115843 | 28063 | Laser Chaingun | 48–49 |

**ESTIMATE 0.3** Use that group as the four choices. No explicit mission binding or manufacturer confirmation found. The wiki lists 9,600 credits and unknown XP. Further searches did not establish XP or whether Hatch offers this during the race. The revised approach from Hatch to the six signs stays at least 6 m from the return trigger centre.

## Set 10c · Holding Point reinforcements and Hatch

[Holding Point](https://tabularasa.fandom.com/wiki/Holding_Point) describes repeated Bane waves, returning to the instance entrance, and six detonators. [An archived patch report](https://www.engadget.com/2007-10-27-tabula-rasa-goes-on-the-patch.html) documents a trapped-player bug after leaving cover. Keep the route out of the tunnels traversable during and after the blasts. The client calls for cover on objective 4. No source established the number of enemies, exact locations, refill timer or XP.

**ESTIMATE 0.3** Migration 02700 stages two scripted pools, each with a level 46 Thrax Soldier (820018), at (-269, 12, -112) and (-224, 12.15, -64). The six signs are too close for six separate groups at 60 m spacing. Use the existing Descent 30-second refill. The two junctions are 65.8 m apart. Only a squad copy with a local active 1556 player still needing cover can run the waves. After the last player takes cover or leaves, surviving soldiers withdraw without a kill. The script leaves corpses and earned loot in place. Migration 02800 binds these pools to the assignment.

**Route exception.** Four branches deliberately cross combat range. The nearest distances for the routes to signs ending 808, 817, 826, 838, 856 and 865 are 2.1, 20.2, 21.1, 1.0, 11.0 and 1.0 m respectively. The common path ends 21.1 m from the nearer junction. These are combat approaches. The surveyed interaction endpoints are at least 40 m from a wave spawn. The walked routes for 1552 and 1557 clear the new pools by over 100 m. Use the flat area around (-182, 12, -64) as a candidate for cover, over 40 m from either pool. Check all six final use positions and real combat before marking a normal pass.

**ESTIMATE 0.3 for 1556** The wiki lists Race to the Finish as required, while client 14108 and 14109 describe a task before entering the inner chamber. Offer from Hatch while 1552 is active or after completion, with no change to the existing race timer or door. On both lead-ins the escort has the same creature ID and package 1938 as public Hatch. The public actor returns on timeout or on speaking to Ezekiel. Test actual offer and turn-in on both forms before enabling this interpretation. Use the precedent of Ashen Cycled Frequencies for Bane crate 7904 and Ashen Desistance for charge 7870. The independent client argument table in PlateauSoyuzDebrisUseTests gives 1 for both.

**ESTIMATE 0.3 for object placement.** These candidate positions passed a 1 m ring check for level floor, overhead clearance and a sight line from the approach at 1.5 m. Site 826 had no suitable flat spot at the original endpoint. Stop on the approach at (-221, 11.41, -159) instead. Verify actual object interaction distances in the next migration.

| Sign suffix | Candidate crate, then charge (X, Y, Z) |
|---|---|
| 808 | -313, 10.96, -111 |
| 817 | -257, 10.96, -170 |
| 826 | -223, 10.96, -158 |
| 838 | -285, 18.96, -19 |
| 856 | -311, 11, -80 |
| 865 | -223, 10.96, -23 |

### Set 10c · Holding Point (1556) in 02800

Client 14106–14110 and objective text 14226–14228, 14241–14246 and 14259–14260 give the order 1, 3, 2, 4. Hatch takes the components on package 1938, reply 1. The native item classes are 26465 and 26464. The [archived series index](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/) lists level 45. The [mission page](https://tabularasa.fandom.com/wiki/Holding_Point) supplies 9,600 credits and four prototype weapon choices but no XP. A further walkthrough search found no stronger payout evidence.

**ESTIMATE 0.3** Use 280,000 XP from nearby Descent mission 1563 with a comparable 9,400-credit payout. Use the consecutive prototype templates 115840–115843. The wiki calls the level 45 sonic weapon an RPG launcher. Client class 27968 calls it a Sonic Grenade Launcher. The damage type, level band, quality and adjacent three matches support this interpretation. Use 111202 for Hatch's sample and six finds, then 111201 for six detonators. Return all seven parts together. This keeps the sample available for comparison without letting it substitute for a site.

**ESTIMATE 0.3** Use the six positions above for personal crates (200 to 201) and then charges (113 to 114 to 115). The waves are shared. Each player takes cover within a 5 m radius and 3 m vertical tolerance at (-182, 12, -64). Trigger all six blasts together and leave the exit open. Both the public Hatch and the escort can offer and receive the mission under the race condition above.

## Set 11a · Sanctus Grotto access (02900)

[Period patch notes](https://www.engadget.com/2007-11-29-tabula-rasa-patch-underwhelms.html) place four missions under Divide and use the titles The Hidden Grotto and A Holy Cave. Client 1.16.5.0 instead identifies 1770 as Il Spiritu Sanctus Grotto and 1772 as The Secret of Sanctus Grotto. The older titles are possible aliases, with no evidence for two extra assignments. The [Ford handoff](https://tabularasa.fandom.com/wiki/Il_Spiritu_Sanctus_Grotto) identifies Fortuna and Captain Danny Bowers. The existing contacts are Ford 820013 (9542) and Bowers 510194 (10178). The 1770 client objectives 17744–17747 require entry, then contact with Bowers. Check the route before enabling this mission.

The entrance marker on Descent sits inside client cavern instance mesh 6977, entity 134419591463708 at (-579, 635, 719). The same mesh occurs at (440, 240, -168) in 1823, entity 134419591462912, at the end of the ramp tunnel east of the field medic. This supports the Descent connection despite the Plateau filename. No reverse marker or exact historic radius was found.

**ESTIMATE 0.3** Links 820103 and 820104 use the exterior marker projected to the floor at (-570.35, 629.95, 718.4) and the interior at (438, 234.95, -168). Use 4 m radii like the Refuge exit. Face down the tunnel on each arrival. Require no separate control-point capture. The unpaired class-zero teleporter 595 is named MIS_INDRACAVERNS_GRAVEYARD and overlaps AFS Field Medic 500290. Interpret it as a hospital, following the class-zero hospital rows and the squad revival rules. Retain the original point and use the existing generic hospital name fallback.

**Open for 1770.** The current Bowers position (286.8, 231.8, -144.9) matches a real client surface at 231.803. Its nearest navmesh region 1019 contains only four polygons. Neither direction connects to the medic approach in region 809. Five surfaces intersect this vertical line. The nearest large connected floor candidates lie around (288, 203, -183), near the cavern entrance mesh at (288, 208, -184). Survey combat, visibility and both walking directions before selecting a position. The wiki includes a ten-minute time limit, 7,500 credits and Class X supplies. The client text tables contain no timer field and the additional web search did not corroborate a duration. These remain research leads.

## Set 11b · Il Spiritu Sanctus Grotto (1770)

Client 17653–17657 gives the briefing and Bowers debrief. Objective texts 17744–17747 separate map entry from finding the captain. There is no objective conversation. Follow 1528 for map arrival and 1503 for proximity followed by a single turn-in. The [mission page](https://tabularasa.fandom.com/wiki/Il_Spiritu_Sanctus_Grotto) identifies Ford, Bowers, level 50, ten minutes, 7,500 credits and four Class X supplies. [The November patch notes](https://www.engadget.com/2007-11-29-tabula-rasa-patch-underwhelms.html) mention reward additions under older names. A further search found no independent timer start, duration or XP.

**ESTIMATE 0.3** Offer independently at Ford. Start the ten minutes when the player enters the Grotto, so the long exterior approach and loading do not consume search time. Stop on finding the captain, within 5 m horizontally and 3 m vertically. Use 150,000 XP from the similar 1503 contact search at 7,200 credits. Award all four listed supplies. Match classes 26545, 22553, 26271 and 26281 to one EMP bomb 111235, three standard med packs 45070, three concussion grenades 111021 and three EMP grenades 111031. Both 111235 and 111246 match the bomb. The former follows 111234 used for Class IX.

**ESTIMATE 0.3** Move the existing 510194 pool to (312, 203.808, -183). The lower site near (290, 201.56, -183) lacked a clear standing circle in the first survey. The selected location passed twelve one-metre perimeter samples, head clearance, connected navmesh and eye-level sight from (311, 204.68, -180). The nearest hostile pool centre is over 200 m from the surveyed medic-to-captain track. Keep that approach clear when placing later objectives.

## Set 11c · Baneful Excavations (1771), machine encounter · World 03100

The [archived TR Vault walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) describes a radio call in an early cave, a contested valley, a drop into the excavations and a second radio offer for Nothing But Nests on the descent. It identifies the field shutdown and the Stalker switch as separate tasks. The [designer's account](https://www.engadget.com/2008-02-28-tabula-rasa-dev-journal-sanctus-grotto.html) distinguishes the hive drop from a later difficult jump and describes a circular return past the Logos puzzle. The [mission stub](https://tabularasa.fandom.com/wiki/Baneful_Excavations) gives HQ at both ends, level 50 and 10,000 credits. No source establishes XP.

Client 17658–17662 and 17706–17717 support 1 → 3 → 2 → 6 → 4 → 5. The walkthrough omits 6. **ESTIMATE 0.3** use it to record discovery of the operations centre, pending survey. The valley’s fallen statue and the hidden path in 1772 belong after the field is disabled. Preserve access to the hive after death. Do not equate the three upward tunnel junctions with verified drop coordinates. The client floor above each centre obscures a lower level. The console mesh 10422 at (115.8, 178.1, -140.6) has monitors and Bane supplies. Three more consoles of class 10424 lie farther along the southern route. Check access from below before selecting the usable objects.

**ESTIMATE 0.3** Use two groups of two machines in the excavation valley on 1823. At (178.2, 160.68, -12.6) pair a Stalker with a Strider. At (140.33, 163.44, -75.53) pair another with a Predator. Each pool spreads over 4 m. Use class 3781 with weapon 78011, class 9804 with 750032 and 750033, and class 3902 with 64009. Use level 50 health 13,200 and armor 560 as on 810058. Use a two-minute refill after the entire pair falls. Trigger on an active 1771 assignment and switch living and future Stalkers on completing 5. Keep the change local to this running squad copy through turn-in. The other machines remain hostile. The journal and console integration is still pending.

### Reward discrepancies and leads

The archived account describes a choice of supplies for 1770 with different quantities from TaRapedia. The existing 03000 migration follows TaRapedia. The walkthrough lacks a build number and describes its own run. Preserve this conflict for review before changing the payout.

For the other three missions the walkthrough's twelve choices match a single consecutive block of level 50 rare templates in the local catalog. **ESTIMATE 0.3** use 120571–120574 for 1771 (Graviton and Bio legs, Stealth and Mech helmets), 120575–120578 for 1773 (area healing disc, filament blade, pulse staff, sonic pistol) and 120579–120582 for 1772 (Stealth legs, Motor Assist, Reflective and Hazmat vests). The level, ordering and complete match across all three favor this block over isolated matches. Verify previews and payouts when enabling each mission.

### Set 11d — excavation shaft survey

A 1 m stacked floor survey showed that the nearest navigable surface can be below an intervening roof. At each TerraTunnelTeeUp14 (2806) the apparent shaft is offset from the object origin. A 0.25 m grid over a 1 m square at each candidate gave the following results. Rays start 0.2 m above each sampled floor.

| Lower centre (x, y, z) | First overhead hit, metres | Furthest navmesh sample, metres |
| --- | --- | --- |
| 60, 144.97, -136 | 13.56–13.82 | 0.59 |
| -13, 152.76, -85 | 7.16–7.99 | 0.89 |
| 60, 145.00, -87 | 13.27–13.74 | 0.80 |

All 75 vertical rays hit with terrain included. All 75 cleared 50 m with only the object geometry. The last two bytes of each of 15,851 terrain samples in x -30 through 100 and z -160 through -40 were zero, so those bytes do not distinguish a hole here. These are candidate landings only. Check client terrain masking, walkable upper approaches, lower connectivity to the hive and recovery before selecting a transfer. No terrain cuts were applied.

### Set 11e — two excavation passages

Client objective 17709 refers to multiple openings. The archived [Sanctus Grotto walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) places the nest offer after dropping into the caves. Further web searches did not locate reliable shaft coordinates or a retail recovery mechanic.

The upper surfaces at x 60, z -87 and -136 connect to the valley machines in region 165. The lower floors both connect to region 311, with a walkable passage between them. The third candidate at (-13, 152.76, -85) belongs to 165 and the surface above it snaps down by 6.7 m. Exclude that site. Region 311 alone does not reach any of the four console candidates. The nearest sampled polygon centres between 311 and 329 are about 2.9 m apart near (43, 138, -17). Check the pond and tunnel there before inferring a connection.

**ESTIMATE 0.3** Use local pads 1000 ↔ 1001 at (60, 158.75, -87) and (60, 145, -87), and 1002 ↔ 1003 at (60, 158.88, -136) and (60, 144.97, -136). These follow the Refuge passage precedent. Keep both return paths available for recovery, including after abandonment. This substitutes a transfer for a fall where extracted terrain covers the tunnel. It does not establish retail jump mechanics. Neither pad grants mission credit by itself.

### Set 11f — cave approach from Bowers

The [design journal](https://www.engadget.com/2008-02-28-tabula-rasa-dev-journal-sanctus-grotto.html) and archived walkthrough supplied no precise ramp coordinates. Removing heightmap triangles in a scratch survey still left stacked surfaces near z -48. The straight x 312 line fails, but a search over the complete terrain and object collision found a walk along the east bend at (319, 166.21, -47.5) and west step at (310, 158.35, -38.5). The approach also needs a turn around the overhead obstruction near (273.5, 201.38, -181).

Use the 65 corners in DescentGrottoFloorTests from Bowers to shaft 1002. These are surveyed waypoints for testing. The path crosses disconnected navigation regions 809 and 165, so server pathfinding alone cannot reproduce it. Keep the two existing shaft passages and leave ramp terrain unchanged. No new estimated mission values or migration in this batch.

### Set 11g — lower excavation loop and operations centre

The [archived walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) and client 17708–17717 place the cave search between the drop and the operations centre. A further web search found no reliable console coordinates. The map has a Forean bunker at (108, 178, -156), Bane supplies and barricades, and class 10422 with two monitors at (115.8, 178.1, -140.6). Three class 10424 consoles line the ascent. The survey supports the earlier 10422 hypothesis. Mesh proximity alone does not identify which device disables the field.

From pad 1003 pass west of 1001 at (57.5, 145.27, -87). Both landings reach the pond, the northern bend at (5, 137.20, 1), then the western room at (-16, 144.95, -46). Continue south through (11, 145, -125) and around the lower chamber via (-68, 113.60, -195). The direct path from the south shaft to (11, 145, -125) failed. Vertical separation matters here. Keep search triggers off the upper deck and away from the arrival pads.

The climb passes within 4.24, 3.22 and 1.68 m of the 10424 objects in order, then within 2.01 m of 10422 at (114, 178.12, -141.5). Returning the same way needs no new passage. The shorter exit from the ledge around x 132, z -75 to -72 has an approximately 10 m height change. Server FallDamage.SafeDrop is 10 m. Neither a jump nor a safe landing there is established.

### Set 11h — Baneful Excavations 1771

The [TaRapedia stub](https://tabularasa.fandom.com/wiki/Baneful_Excavations) supplies HQ, level 50 and 10,000 credits. The archived account in Set 11c supplies the cave offer and equipment descriptions. Client classes 10422 and 10424 are static scenery with no usable action. Class 7468 is a two-state Bane console switch, argument 1 with states 55 and 56, confirmed in usabledata and Ashen Subversion. The world database has no preplaced world usable on 1823. No evidence identifies a specific field actor.

**ESTIMATE 0.3** Independent HQ offers at (250, 193, -156) and (311, 155.29, -33), radii 13 and 12 m and vertical allowance 6 m. Use client order 1 → 3 → 2 → 6 → 4 → 5. Investigate near (184, 160.68, -19), radius 26 m. Enter either lower tunnel cylinder 6 m forward of the landing, radius 4.5 m, to avoid requiring an entry event during a transfer. Search at (11, 144.82, -125), radius 10 m. Discover the centre at (105, 179.93, -177.5), radius 12 m. Mark both upper shafts separately. Use the surveyed bunker floor for the field control at (117, 178.54, -158.5) and targeting at (114, 178.12, -141.5). The controls signal eligible squad members. The second changes Stalker allegiance in the running copy. Grant 150,000 XP as for 1770 and one of 120571–120574.

The field switch records shutdown and unlocks targeting. The physical barrier and its effect on the hidden path still need integration with 1772. Preserve objective 4 as the shutdown event when adding that path.

## Set 11i — Nothing But Nests site survey

The [archived Grotto walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) puts the radio after the drop and recommends clearing more than the required ten nests to stop respawns. Client 1773 gives the counter first (objective 3, text 18064), then discovery (1) and queen death (2). Client names 10167 and 10166 identify the Sanctus soldier (6262) and queen (6263). A further title and Warnet search did not establish coordinates or a total count.

**ESTIMATE 0.3** Use twelve mounts in the shared lower tunnel loop. Both client Hanging Hives have augment 61 and destruction states. At the surveyed heights, 21804 extends 10.92 m down through the floor. The smaller 21805 extends 6.55 m below its origin and 0.11 m above it. This matches the hanging placement precedent in Warnet Caverns. The proposed origins sit 6.85–7.60 m above the floor, spaced at least 19 m apart. The regression samples the central axis and eight surrounding rays. Check actual targeting and brood placement after adding the rows.

PlacedDestructibles can rearm a surviving spawner after the brood dies. Verify the squad reset separately from the brood timer and prevent a replacement at a previously credited site counting twice.

**Underground sight discrepancy.** At all twelve mounts, nearby route samples with clear server collision rays still failed CoverMesh.Blocked. TerrainBlocks samples the surface above the tunnel (161–219 m at the mounts), treating it as intervening ground. CheckHives tests client triangles and GeometryBlocks independently. Direct placed-object impacts use PracticeTargetManager.CanHit. BehaviorManager.Sees and Cover.Modifier for actors do use the terrain test. Verify Warnet sight from a real spawn before enabling 1773. Include a solid wall, different decks and an above-ground ridge as negative controls for any correction.

## Set 11j — Underground sight and hatch height

A creature at (57.82, 143.10, -69.07) could not see a player at (57.91, 140.94, -64.07) despite clear collision rays. The height grid describes the surface above both actors. NavMeshManager now enables underground passage checks for Sanctus Grotto alone. CoverMesh accepts a fully buried ray only when both ends have collision ceilings between them and the grid. The ordinary collision check still blocks the ray at rock and floors. Mixed surface and buried samples still block. The map file format is unchanged.

FithikEggClusters.Birth previously used the mount height when the random navmesh candidate was absent or too far. SnapToGround only corrects up to 3 m. In one survey 522 of 768 samples remained at mount height. **ESTIMATE 0.3** For map 1823 class 21805 only, project 7.2 m down (surveyed range 6.85–7.60), retain the existing 1.5 m radius and use a nearby walkable point within 1.5 m of that offset. Fall back to the projected foot with the usual ground adjustment. Without navigation data the foot is approximate. Test a real brood when the templates and world rows exist.

**Queen site for 03400.** MapRegionPreloader 177 identifies the Warnet Queen's Lair at horizontal centre (-86, -189). The nearest lower navmesh point to the centre is isolated from the cave walk and has no sight to the sampled path. Of five eastward probes at 4 m intervals starting at the centre, (-78, -189) is the first with a complete route from (-67.99, 113.60, -195.02). The client floor is 113.60, the navmesh is 113.92, headroom exceeds 4 m and a creature there sees 80 nearby walk samples. **ESTIMATE 0.3** Use (-78, 113.60, -189) as the queen candidate. Confirm discovery and engagement from the lower deck before enabling it.

## Set 11k — Sanctus Warnets, migration 03400 after 03300

World 03300 had no creature, stat, action, pool or destructible allocations from 820051 through 820062. Preserve Grotto obelisk 572006. Use creature 820051 for Sanctus Warnet Soldier (class 6262, name 10167), creature and pool 820052 for Sanctus Warnet Queen (6263, 10166), action 820052 for her call and destructibles 820051–820062 for the Set 11i sites. The queen uses the reachable Set 11j point.

**ESTIMATE 0.3** The archived account gives level 50 or higher. Take level 50 and 13,200 health with 560 armor from Grotto 820050. Scale the queen to 34,650 health and 1,360 armor using the approximate ratios of Warnet Caverns 571006 to 571003 (2,685/1,023 health and 180/74 armor). Both use Howling Maw soldier 531036's electric zap 53055. Preserve Palisades 520046's queen call 57004 timing, range and damage type. Its damage is about twice zap 57005 so use twice 53055 (476–1,428). Use a single fixed queen with a nominal 120 s refill as for the Grotto machines. Automatic pools in a squad copy follow the squad clock.

**ESTIMATE 0.3** Use two soldiers per hive and default durability like Warnet Caverns placement 571001. The spawner requires the previous brood dead and at least 60 seconds since hatch. Destroyed hives follow the squad reset. For 03500 use the distinct scenario counter precedent in DescentDistractionV1. The existing ObjectDestroyed event identifies class only. Preserve that event and add a scoped scenario signal for the exact seeded placement, excluding GM objects and other maps. Verify the same site cannot pay twice across a reset.

## Set 11l — Nothing But Nests 1773, migration 03500 after 03400

The client gives title 17668, briefing 17669–17670, debriefing 17671 and text 17672. The [archived walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) lists ten hives, discovery and the queen in that order. The November patch's Divide label in the cross-reference conflicts with the Grotto evidence in Sets 11c and 11i. A further title and reward search found no exact XP. The published 10,000 credits and four blue equipment descriptions match the Set 11c catalog block.

**ESTIMATE 0.3** Use level 50, 150,000 XP like 1771, and one rare choice from 120575–120578. Give the mission independently at either lower shaft entry using the surveyed 1771 cylinders. Display 3 → 1 → 2 with all three active. The briefing asks for both the queen and the hives without imposing a kill order. This prevents losing a queen kill while the last nests remain intact. Discovery uses a 16 m radius and 5 m vertical tolerance at the lair. Only the queen is required for 17720. Its body mentions soldiers but gives no count and the client supplies only the hive counter 18064.

Use placement IDs 820051–820062 as distinct scenario events 1–12. The class event still fires for other missions. The ordinary squad clock governs cleared hives and the queen. Players accepting late can have to wait for the instance refill (default 45 minutes) or start a fresh copy. The generic farm estimate based on the queen's pool timer does not model this delay.

### Set 11m · Sanctus bridge and field state

[TaRapedia](https://tabularasa.fandom.com/wiki/The_Secret_of_Sanctus_Grotto) gives the solution in the same order as the six client signs 28419–28424, Neph → Function → Through → Control → Not → Choice. The [archived Grotto walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) describes using each word once, fighting holograms on a wrong word and opening the temple on success. Its diagram swaps the opposite ends of one row compared with the client. Follow the actual sign positions. Control faces Through at x≈118 and Not faces Function at x≈133. The signs are scenery. Puzzle element 10202 has states 55/56 but no recorded transitions. Check how it appears before wiring use.

**ESTIMATE 0.3** Project the sign origins onto the surveyed bridge floor at y=166.43. Reset on a wrong unused word, ignore repeated clicks on lit signs and keep a solved puzzle for that squad copy. A completed field switch (1771 objective 4) lets the squad attempt the puzzle even before changing Stalker targeting (objective 5). Restore shutdown from a returning member's completed 1771 because the controls cannot be repeated after turn-in. Keep the new copy's targeting and puzzle progress independent.

The burned statue 20000067 near (−25,187,−46) has a downward tilted up vector alongside broken colossus pieces. Both valley 7524s stand upright. Survey the route past the wreck before placing the first barrier. Check 10641 near (184,177,−286) separately as a possible temple doorway beyond the bridge.

### Set 11n · Two separate gates in Sanctus Grotto

Client 17661 directs the player to the fallen statue after shutdown. The map has a navigable uphill approach to the shattered colossus from the excavation. Neither the [archived walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) nor a further search for the Grotto force field gave a placement. A 2 m floor scan found routes around candidate sheets at x=−10 and x=0. Near x=−6 the upper approach narrows between rocks, well west of the diagonal walls.

**ESTIMATE 0.3** Use a sealed Bane major field 9572 at (−6,173,−48), yaw −π/2. Its 32.96 m span covers the upper path. The lower caves remain accessible. Apply the existing per-copy shutdown rule and leave the field down once opened. This covers the excavation approach. A disconnected ledge or jump still needs a playtest.

Client 17705 links solving the puzzle to the temple door. Class 10640 (Cavern Door) matches the sole 10641 jamb and has transitions between closed 31 and open 91. **ESTIMATE 0.3** Align the door with the jamb origin (184.3,177.1,−286.1) and yaw −π/2. Its local collision bounds (−4,−5.1,−5) to (4,2.9,−3) put the slab at x=187.3–189.3 over the measured y≈172 floor. Keep the door sealed until the six words are complete. Verify appearance and animation in the client.

### Set 11o · Bridge pedestal use and the hidden climb

The client names class 10202 specifically for the Sanctus Grotto puzzle. It has augmentation 9, two states (55/56) and no listed transition. Its collision mesh reaches 4.74 m above the base and about 2.12 m sideways. Each sign origin is about 6.2 m above the surveyed floor. The usabledata lookup contains a row with five nulls. The client use-argument audit (usable.py, disassembly lines 757–764) confirms the fallback to argument 1 for a present row with an empty first column. Check this at request and recovery. Each squad copy creates six distinct objects and resolves the word by object identity.

**ESTIMATE 0.3** Use a 6 m interaction radius and the existing placed switch windup. Set the state directly on a correct word and clear the lit prefix on an incorrect word. Verify state visibility in a real client. Keep mistake-triggered holograms pending.

The walkthrough does not describe the climb. A new search for a statue jump or teleport did not establish the route. The initial candidate from the broken colossus to the western cave fails knee and head clearance and includes 58° slopes above the client's 55° limit. The isolated crystal torch 6210 near (−55,204.8,−54) provides a useful intermediate landmark for a finer survey.

### Set 11p · Bridge holograms · 28 December 2026

The [archived Grotto walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) distinguishes a group of holograms on a wrong word from a leader with allies beyond the door. [Deployment notes preserved by Ellatha](https://www.ellatha.com/tr/news.asp?id=1210) identify the Holographic Forean Elder as a boss in Sanctus Grotto whose credit and junk drops were fixed. Reserve class 25605 for the protector encounter. Verify the match to name 10179 before seeding it. Neither source identifies the bridge wave composition.

Class 25604 uses mesh 38240. Client animationdata maps it to skeleton 13904 with recovery family 829 for shot 1/116. The Infected Forean workaround for skeleton 14036 does not apply. Standard Forean Gunner 51 carries weapon 6238 in slot 13 and uses action row 27. Class 25604 supplies its own Forean Hologram display name.

**ESTIMATE 0.3** Use two hostile Gunners, creature 820053, at (118,166.43,−286) and (132,166.43,−286). They target the player who pressed the wrong pedestal. Match the Grotto soldiers at level 50, 13,200 health and 560 armor. Keep the Forean shot's 20 m range and 2.5 s reuse with the 293–440 damage of action 53004 used by level 50 enemies. Restrict each copy to one living wave and a minimum 120 seconds between waves, comparable to the local queen's nominal pool timer. Mistakes still reset progress during this interval. Solving remains possible during combat. Recheck timing and rewards during normal play.

### Set 11q · Protector chamber · 28 December 2026

Client objective 17728 requires the Forean Temple Protector and his holographic soldiers. Client name 10179 matches the title exactly. The [historical boss correction](https://www.ellatha.com/tr/news.asp?id=1210) identifies a Holographic Forean Elder in the Grotto. The [archived walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) puts the encounter beyond the door and describes collecting a Logos afterward. A new search gave no exact roster or spawn coordinates.

**ESTIMATE 0.3** Pair name 10179 with Elder class 25605. Its mesh 38239 uses skeleton 13895 with animation families 864 and 931 for Forean lightning 203/1. Follow the Velon Hollow Elder precedent and action 750026 for range and cooldown. Use the local Warnet Queen's level 50, health, armor and damage range. Put two 820053 Gunners with the Elder in a 4 m radius at (244,170.93,−284), ahead of the Logos. The automatic pool waits for the solved puzzle, then uses squad refill timing. Pool 820054 identifies this encounter separately from the same Gunners on the bridge. Use the whole pool clear for objective 5.

Map class 25593 places a dispenser base at (258.5,170.9,−283.9). LogosPreloader already supplies Function, row 402 at (258.4453,173.60647,−283.98047). Client class 25817 names Function and usabledata specifies argument 6. **ESTIMATE 0.3** Associate objective 8 with acquiring Function. Verify pre-owned Logos and return after a squad clear when wiring mission progress.

### Set 11r · The Secret of Sanctus Grotto · 28 December 2026

Mission 1772 uses client conversation 17663–17667 and objective pairs 17698–17705, 17727–17732 and 17742–17743. The [archived Vault walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) puts Bowers at the beginning and end, gives 12,500 credits and describes four rare armor choices. Its checklist places retrieval before the Protector, while the detailed walkthrough has the player defeat the group, take the Logos and leave by the rear shortcut. [TaRapedia](https://tabularasa.fandom.com/wiki/The_Secret_of_Sanctus_Grotto) supports level 50, credits and puzzle order. No better evidence for the exact triggers or XP surfaced.

ESTIMATE 0.3 for each reconstruction below.

- Allow Bowers to offer on entry independently of 1770. Use 1 → 3 → 2 → 4 → 5 → 8 → 7 → 6, including the entrance discovery absent from the walkthrough. Check the squad field at the colossus and the solved puzzle inside the doorway. Use proximity on return before the reward conversation.
- Use the six area centers, heights and radii recorded in DescentSecretV1 from client geometry. The first bridge span runs above another surface near x=154. Use the upper floor at y=167.7. The rear stair turns north at x=351.
- Require the whole Protector group 820054 per text 17728. Treat the chamber Function shrine 402 as the artifact. Allow an already cleared group in this copy and prior Logos ownership to satisfy their respective steps.
- Use 150,000 XP by comparison with the other Grotto missions. Choose templates 120579–120582 for the adjacent matching level 50 rare Stealth legs and Motor Assist, Reflective and Hazmat vests.

### Set 11s · 1772 rear ledge · 28 December 2026

The walkthrough above identifies a shortcut without specifying the jump. Client geometry places the ledge in region 1216 above the entrance path in region 809. The first two coarse candidates clipped geometry on a denser check. The alternative at x=353 crosses 8.5 m horizontally with a 13.69 m drop. Both walking sections passed the client floor test at 0.6 m half-width. On the gap, 13 parabolas with midpoint offsets of 4 to 7 m above the straight chord in 0.25 m increments passed collision sampling. Each used 160 segments at 13 lateral positions across 1.2 m and 20 heights from 0.1 to 2 m. These are geometry measurements. Actual movement speed, gravity, landing damage and the intended route remain unverified. Keep the 7→6 readiness finding open.

### Set 11t · Bowers to the statue · 28 December 2026

The existing upper route from Bowers reaches the valley. At (123,161.56,−69) turn toward (115,161.93,−73). Follow (113.6,161.73,−71.6), (48,161.93,−82.8), (26.8,166.93,−84.4), (25.6,166.93,−84.4) and (2,172.33,−64) through the disabled field toward (−8,176.50,−55). Follow the broken statue uphill. Client floor samples near (−12,178,−52) enter objective 1 on the way to (−21,183.67,−48.25). The first reverse sweep caught a knee obstruction. A direct last section from (−19.75,183.06,−49) to the marker cleared both ways. This path assumes the field is down. A direct navmesh attempt from the targeting switch at (114,178.12,−141.5) did not find a complete return to the valley.

### Set 11u · Western cave and entrance height · 28 December 2026

The [Sanctus Grotto design journal](https://www.engadget.com/2008-02-28-tabula-rasa-dev-journal-sanctus-grotto.html) distinguishes the hive fall from a jump into the hidden area. The designer revised the latter after testing different armor and Sprint investments. It gives no final distances. The archived walkthrough places the puzzle on the bridge. Neither source specifies a server discovery volume.

Client floor sweeps lead from the colossus via (−31,191.40,−45.75), (−52.5,204.35,−51.5) and (−55.5,205.05,−52.5) to (−62,204.46,−59). This avoids the earlier 56° slope. From the opposite ledge at (−63.75,200.29,−69.5), follow the cave through (−97,200.66,−165), west around the bend near (−105,197.12,−194.5), then (−97,197.85,−220), (−65,198.35,−250), (−55,183.29,−293) and (−15,177.58,−293) to the bridge. All 12 walk sections cleared both ways at 0.6 m half-width. The gap between ledges remains a separate client test.

**ESTIMATE 0.3** for the revised objective 2 half-height of 2 m. At x=86, z=−286 the deck is at y=167.10 and the lower surface is at y=162.65, both inside the former ±6 m. A 0.5 m grid within the marker found region 131 samples at y=166.60–167.21 on top and up to y=163.68 below. Keeping the center at 167.10 and the radius at 14 m separates those floors. Paired 20271227003900_Descent_bridge follows 03800 and adds evidence 4. Rollback restores the original height and removes that note.

**Shorter jump candidate.** From (−62,204.46,−59) the walk extends to (−63.75,203.40,−60.5). At (−63.75,200.00,−69) the landing connects to the cave route. This reduces the horizontal gap from 10.64 to 8.5 m with a 3.40 m drop. Thirteen parabolas with midpoint offsets of 1–4 m above the chord cleared 160 segments at 13 lateral positions across 1.2 m and 20 heights from 0.1 to 2 m. Geometry alone cannot establish jump range or fall damage.

### Set 11v · Targeting console return · 28 December 2026

A direct navmesh search from the 1771 targeting switch to the excavation valley stalled. A 0.5 m grid search also failed to find a continuous walk after 120 attempts. Splitting at the north ledge produced 157 client floor samples from (114,178.12,−141.5) to (113,172.61,−72) and 13 from (113,161.43,−70) to (115,161.93,−73). Both walks passed with 0.6 m lateral clearance. The straight candidate from x=114 clipped geometry. At x=113, 21 parabolas with offsets 3–8 m above the chord cleared the 2 m crossing and 11.18 m drop at 160 segments, 13 lateral positions and 20 heights. This is a candidate for testing. Landing damage and actual player motion are unknown.

The zone cross-reference now includes all 39 enabled Descent revision IDs in 03900. The generated 1772 entry contained raw spoiler formatting and classified a level requirement as an unmatched mission. The edited entry records the level, sources and reconstruction decisions directly.

### Set 11w · Database compatibility · 28 December 2026

The remote heads still matched development 633781a7 and abyss_quests fa02104c. Used the MySQL 8.4 line from compose.mysql.yml with Community Server 8.4.13 on a private Unix socket, networking and X Protocol disabled. Applied the EF world migrations directly. Server startup does not apply them.

A fresh world and an independent world stopped at 20271224000200_Abyss_recharger_geometry then upgraded to 20271227003900_Descent_bridge produced the same 658 migration IDs. Compared sorted MySQL result rows for descent_1_16_5 in all 19 tables with content_revision. All 1,194 rows matched. SQLite at 03900 matched the per-table counts. This comparison excludes unversioned rows such as NPCs and teleporters. The shared rollback test separately checks selected world changes. No content estimates or migration changes.

### Set 11x · Maddox to Shaw · 28 December 2026

The five-map search tried 211 to 187 and hit a 56° slope. Reused the [Camp Cato survey](#inferno-route-and-abandonment-checks) from waypoint 361 and followed the lower road to Shaw. The new route uses the same corners in both directions. The bend at X/Z (−254.8, −161) passed both ways with ramp checks. At Antaeus Hollow the navmesh corner (98.8, 588) produced a knee obstruction near (102.1, 587.9). Moving the bend to (98.8, 587.8) cleared it. Restoring the original corner in a separate probe reproduced the obstruction.

The 209 outbound samples from Maddox and 1,646 from Camp Cato cover about 107 m and 877 m respectively. Checked all six creature slots on map 2047 against 03900. The nearest of 69 faction-zero pool centres was 531158 at 260.34 m on the first walk and 592293 at 170.33 m on the second. Subtracting each pool radius still left over 100 m in 3D at every sample. Patrols, contested waypoints and normal combat need client checks. These are survey points only. No NPC, mission or map data changed.

### Set 11y · Choosing Sides arrival · 28 December 2026

The 03900 World has no direct map link from 2156 or 2047 to 2051. Both the generic route audit and the earlier harness selected the first link into 2051. Link 71 starts in Pools (1763), arriving at (1148.75, 247.5, 887.25). Its direct navmesh path to Sherk still fails the client floor at X/Z (739.4, 595.5). The hostile draw from 540170 near that arrival remains a separate risk.

The teleporter rows, wormhole locks, Wormholes.IsOpen and DynamicObjectManager.SelectWormhole establish an available route from Fort Virgil 406 to Gangus Outpost 346 without prior discovery of 346. The server transfers to the destination position plus one metre vertically. The mission tests now register both world pads in the harness, select 346, verify the pending transfer coordinate and finish map loading before checking the sample on reload. The five-map survey uses 346 as the explicit 1554 arrival on 2051 and removes the old exception for 540170 on that itinerary. This does not certify link 71 or establish which route retail players took.

| Walk | Forward samples | Length |
| --- | ---: | ---: |
| 346 to Sherk | 248 | 123.4 m |
| 346 to 213 | 286 | 142.7 m |
| 213 to Sherk | 101 | 49.8 m |
| 252 to Welling | 140 | 69.8 m |

Checked all six creature slots against 85 faction-zero pools. The closest centre in 3D was 531185 at 148.3 m on the Welling walk. Subtracting pool radii left over 100 m at each sample. Patrols and actual pulls remain untested. No new estimates or changes to world data.

### Set 11z · Protector chamber · 28 December 2026

The five-map pool check starts from arrivals and zero-radius mission stops. Its region search cannot establish a walk to the inner chamber. The single polygon under 820054 belongs to region 131 and has about 592 m² of horizontal area. The spawn manager draws from the entire polygon and tries to replace draws outside the 4 m placement radius. A polygon centroid alone gives limited coverage.

The new test uses the squad copy's actual spread centre and the existing CrucibleGuardTests.SpawnReach traversal. At 1 m spacing there are 49 distinct X/Z positions inside or on the circle. From every point the server found a complete path to (232,170.93,−284) and a clear sight line to a player there. Both directions of the walk through each point to the Function shrine stand at (254,170.93,−284) passed client floor, clearance, passage and server movement checks. The stand is within 6 m of Logos 402. The straight approach starts inside the door at (201,172.09,−284).

The survey covers local movement after entry. It does not establish access from Bowers or cover all possible continuous spawn coordinates. Retain the global pool finding alongside the western and rear gaps. No content estimates or migration changes.

### Set 12a · Real-client movement samples · 28 December 2026

The 1.16.5.0 client entered a private Sanctus copy through link 820103. The tester used five Mech pieces (33342, 34116, 33858, 33729 and 34245, all requiring skill 57), Sprint 165 rank 1, no Sprint activation. This measures a third armor configuration in addition to the planned Hazmat and Motor Assist trials. All three samples began after GM repositioning. The client handled running, jumping, gravity and collision. The helper reported positions roughly every 250–330 ms. These are sampled positions and cannot reconstruct every movement packet or the precise takeoff tick.

The western run started at X/Z (−63.75, −57), camera yaw 180° with about 3.6° error. Space after 0.43 s and holding forward for 2.20 s reached (−62.870, 200.917, −71.172). An earlier run with Space after 0.36 s and only 1.65 s forward landed below the route at (−63.094, 188.945, −67.568). Both timing inputs changed. The miss does not establish a minimum jump speed or hold duration.

The rear run began at (353, 212.438, −176), yaw 0° with about 3.6° error. Space after 0.43 s and 1.71 s forward reached (353.699, 199.013, −165.031). The targeting ledge required no jump. From (113, 173.623, −73), 0.55 s forward at the same yaw reached (113.234, 161.285, −69.322).

RecordedGrottoLandingsJoinTheSurveyedWalks checks chest clearance between the rounded samples, server collision and the short two-way walk from each landing to the existing survey. It rejects the walk up from the missed western landing. Keep airborne segments separate from the walking graph. No estimate, mission data or server physics changed.

### Set 12b · Armor, Sprint and local shaft IDs · 28 December 2026

The private World joins itemtemplate_requirement_skill to itemtemplate_itemclass, equipableclass and entityclass. All ten templates below match the five equipment slots, level 50 armor class names and skill rank 1. The test character used a fresh copy of the same saved state for each set. Skill 165 and the drawer entry for ability 401 used the same rank.

| Armor skill | Helmet, boots, gloves, vest, legs | Sprint rank | Off | On |
| --- | --- | ---: | ---: | ---: |
| Motor Assist 19 | 15687, 11562, 13740, 12201, 12167 | 1 | 7.17 m/s | 8.59 m/s |
| Hazmat 30 | 15933, 15932, 15931, 12280, 12447 | 5 | 6.50 m/s | 10.37 m/s |

Horizontal speeds use displacement between the second and fifth helper samples divided by elapsed sample time on each western run. The server applies 2% per Motor Assist piece at rank 1 (ArmorSkills.MovementPercent) and multiplies movement effects. The measured ratios match the 120% and 160% Sprint modifiers within sampling precision. The client also reported adrenaline dropping from 400 to 340 and 400 to 364 respectively. These two configurations leave the minimum required speed unknown. Both crossed with Sprint off.

The full suite on 4b0a8608 found the personal waypoint test compared **all** placed teleporter IDs to the entity allocation floor of 1000. Shaft IDs 1000–1003 are local passages (type 1). DynamicObjectManager.CreateListOfWaypoints checks both discovery type and destination type. Only type 2 windows include temporary return points. The corrected test keeps the 1000 bound for waypoints and deliberately gives a local pad the same ID as a deployed return point, including a stale waypoint discovery. The packet must still list only the two actual waypoints plus the return point, and the return must work. No changes to server behavior, IDs or migrations.

### Set 12c · Bowers to the western takeoff · 28 December 2026

Compared the Sanctus Grotto client floor with the Set 11 survey and the Set 12b launch position. The south excavation route and the colossus approach share the ramp through (115, 161.93, −73). Follow the statue field to (−8, 176.50, −55), then climb to (−21, 183.67, −48.25). The climb is sensitive to small changes. A simplified line around (−11.9, 177.72, −52.2) clipped the knee-height clearance probe. Retain the measured horizontal turns, including the short northward section at X = −12. The climb continues via (−31, 191.40, −45.75) and (−52.5, 204.35, −51.5) to the observed run-up start (−63.75, 204.21, −57).

The floor sampler advances 0.5 m horizontally. The descending step at (251.5, 198.67, −173) loses 0.89 m of elevation over 0.5 m horizontally. Check horizontal continuity separately from the existing floor, headroom, support and collision rules. No placement or reward estimates changed.

StandingSpawnHeightTests on 4b0a8608 stopped at Captain North. Cross-checking StandingHeights against the Descent migrations and the isolated 03900 world identified six later relocations in that correction list. North, Reynolds and Arvis move at Fort Virgil, Merrick and Fortuna move in DescentMalRoutesV1 and Bowers moves in Sanctus Grotto. The current-world test now checks all three coordinates of each. The rollback and original migration checks still cover the full correction list.

### Set 12d · Western tunnel and bridge · 28 December 2026

Compared the western survey with the Grotto client geometry, server movement checks and the Set 12d private client. Simplifying the first stretch produced a reverse knee-height obstruction near (−70.9, 201.17, −74.9). Kept the horizontal turns of the original survey. The floor alone missed a headroom obstruction at (−2.84, 181.91, −294.84). Probed 72 extra turns between (−4.5, 181.34, −296.5) and (−0.5, 181.78, −292.5) at integer X from −5 through 0 and Z from −299 through −288. Only the detour through X = 0, Z = −292 passed the two-way floor, support, collision, passage and headroom checks. Y = 181 is a routing hint. The sampler reads the actual floor.

The client's move callback reported success even when the character stopped short near X = 299, on the colossus, and in the western tunnel. Check actual position after movement. Automated floor clearance does not establish that the client can walk up every seam. No mission data or estimates changed.

### Set 12e · Climb, pedestal circuit and Function exit · 28 December 2026

Compared the Set 12d climb logs with a second private-client pass. The detour toward (−17, 182, −45) slipped off the statue. Jumping directly from the turn at (−17, 181.68, −51.5) avoided the detour. The second seam and western gap used the existing timings. Preserve the observed samples separately from the two-way floor checks. The route has steep seams where the movement helper stops early.

Used the six signs and order documented in Set 11o. The final harness approaches each from 3 m toward the centre of the bridge and checks range from the sampled deck. Each use request must advance exactly one step. The door must remain closed until the sixth input. Function is used from (254, 170.93, −284), within reach of the shrine origin. Heading directly toward (276.4, 171.13, −288) failed headroom at (269.02, 170.93, −286.68). A turn through (270, 170.93, −282) cleared this obstruction and passed both walking directions to the rear objective. No mission estimates changed.

At roughly 4 m the client reported out of range at Function, Through and Choice before sending a use request. Neph, Control and Not worked. At 3 m all six returned completion (80, 1) and the door opened. This establishes a working approach, without establishing an exact retail limit. Retain the estimated server range. For Function Logos, the client stepped closer than the harness and completed (80, 6). No GM movement was needed after acceptance. The assisted run confirms one connected path for 1772 including jumps. Keep the three automated global findings visible until the audit can distinguish the measured crossings from walking legs.

### Set 12f · Rear ramp and return to Bowers · 28 December 2026

Compared the Set 12e input targets and position logs with the client floor, headroom and server movement checks. The recorded jump starts at (353.002, 212.417, −175.968) and lands at (352.536, 199.013, −168.452). The automated route checks the two-way walks separately from the forward jump. Its twelve client samples include the vertical fall. No speed or fall damage inference is made from the harness.

- The original rear floor survey failed headroom near (353.64, 195.42, −231.64) and (350.73, 211.25, −208.77). A turn through X = 351, Z = −234 cleared the first. Integer turns failed at the second. Searching the client floor in quarter-metre increments found a clear line via (350.75, 212.003, −208.5) between (349.5, 210.52, −210) and (351.5, 212.701, −205.5).
- The direct route from (328, 202.68, −169) stopped by the torch in the assisted run. Its subsequent movement target (329, 204, −184) was never a confirmed standing point. The sampled approach clipped knee-height geometry and that target failed the floor check. The turn via (326, 203.558, −178) passed in both directions. These are geometry-tested alternatives to the recorded inputs. Client confirmation of these exact turns remains open.

No placement or mission values changed.

### Set 12g · Targeting ledge and rear turns · 28 December 2026

Cross-checked the 1771 targeting marker in DescentExcavationsV1, console 10422, the two floor surveys and the new assisted position logs. The recorded rear ramp and torch detours worked with movement targets from the Set 12f test.

The earlier isolated targeting drop started at X = 113, Z = −73. Connecting that point directly from (114, 174.06, −74) clipped the knee-height check. The surveyed descent toward (113, 172.61, −72) passes through (113.49, 173.30, −72.99). Targeting that point in the client produced a settled position of (113.53, 173.43, −73.07). The new trace starts there. The lower walk joins the valley at (115, 161.93, −73).

The client helper omitted two close targets near Z = −84 and −81. A straight line through the first bend failed the 0.6 m side-clearance check. Keep the surveyed turns and check the two legs separately at (112, 175.53, −83.5), where the client also stopped. The sampled clearance at the bend depends on the line and sampling interval. The check covers only the sampled route. No gameplay estimates changed.

### Set 12h · Protector state on returning to Sanctus Grotto · 28 December 2026

A first assisted protocol run saw all three defender IDs again after killing the Protector and taking links 820104 and 820103. The original death produced UpdateHealth (0 of 34650) and StateChange [5]. Leaving view removed the entity from the observer. On return CreatureManager sends ActorInfo inside CreatePhysicalEntity. ActorInfoPacket writes the current state list first, so a client that watches only subsequent StateChange messages can mistake a corpse for a live defender. The disposable observer now records initial states for classes 25604 and 25605.

The regression follows pool 820054 across both returns with objective 5 active. It checks the same two living entity IDs, the open cavern and the reprogrammed stalkers on the first return. After closing the empty copy and reloading the character, the replacement retains the journal, resets the puzzle and requires another solve before the three defenders appear. All ten DescentSecretTests passed. No changes to mission data, estimates or server defaults.

The repeat run confirmed initial state 5 for the dead Protector and 18 for both surviving Gunners. Scope entity lookups to each map visit. The replacement reused all three earlier defender IDs for signs. The transfer packets and server log independently confirmed instance 2 closed and instance 3 opened.

### Set 12i · Clearing the chamber before accepting 1772 · 28 December 2026

DescentSecretV1 associates objective 5 with clearing pool 820054. DescentProtectorV1 configures a 120-second respawn with one Protector and two Gunners. MissionApplication.ClearedSpawnPools reads the current copy's pools with a nonzero ClearedAtUtcMs. A past kill alone cannot establish that the chamber is still clear.

Two new cases clear all three before speaking to Bowers. With the chamber empty, crossing area 4 advances straight to Function. After a respawn before acceptance, 5 remains active until the second group dies. Neither path grants Logos 402 automatically. These are checks of the implemented rules. The original whole-group interpretation and reward estimates remain at confidence 0.3.

### Set 12j · Shared chamber and personal progress · 28 December 2026

DescentSecretV1 separates the current instance's pool clear (5) from each character's acquisition of Logos 402 (8) and the two exit crossings (7 and 6). The new LateMemberUsesCurrentChamberClearButNeedsOwnFunction case keeps the leader on 1772 while the guest accepts and completes the exit route. The leader still has 7 active, needs both crossings and can collect the reward only once. After the leader turns in, the guest's journal is still active and ready for turn-in. All 13 DescentSecretTests passed. No gameplay values or estimates changed.

### Set 12k · Squad revival and the selected target · 28 December 2026

The first assisted Gunner trial showed hits with zero final damage and the immune flag set in PerformRecovery. ChatCommandsManager.ImmuneCommand uses the selected actor and falls back to the player. The bot still had an NPC selected after accepting 1772. Its reply named the NPC. The corrected probe sends ClearTargetId with an empty tuple before disabling immunity and checks the player reply. The earlier run cannot establish Gunner damage or survival.

PlayerDeath.ReviveMe resolves the squad entrance in Sanctus Grotto. The extended harness puts both members on objective 5 before the Protector dies. After both die it checks a named graveyard for the leader and the default destination for the guest. Both return to (438, 234.95, −168) in the original copy with 5 still active. The same two Gunners survive and clearing them advances both journals to 8. All 13 DescentSecretTests passed. No gameplay estimates changed.

The separate simulated fatal fall produced UpdateHealth(0), ActorKilled and PlayerDead with hospital 36 at the entrance. The observer had relied on a creature StateChange to flag death, so it never requested revival in that attempt. PlayerDeath.AtZero sends the hospital list through PlayerDead to the affected client. The revised disposable observer listens for PlayerDead and Revived. FallDamage.DamageFor uses 5% of maximum health per metre beyond 10 m. The assisted command supplies a drop distance directly to Apply and cannot validate a physical jump or landing.

DynamicObjectManager.TryLockForUse refused the leader while the guest held shrine 2946. The server log identified the holder and the wire reply matched PmCannotPerformActionNow (14). The regression now checks that only the first user advances and the other can retry in the same copy. The protocol run separately verified retry after reconnecting.

### Set 12l · Holding Point squad accounting · 28 December 2026

A two-character regression reproduced a mismatch in 1556. After one player opened six crates, the other player's objective 1 completed with only the original reference sample. Hatch's step 3 requires seven assignment parts. The existing wrong-owner use check covered the object lock but missed progress delivered later by GroupCreditService.

DescentHoldingV1 issues or consumes the owner's item in the scene sequence and signals a counter separately. SceneApplication applied the inventory operation to the owner, then queued the counter for the entire squad. The archived notes and available online search did not establish retail squad accounting. Retain the Set 10c personal-sites estimate at confidence 0.3. Apply the signals for 1556 sequences 1 and 2 locally with their item operations. The shared reinforcement pools and the normal instance credit rules for other missions are unchanged. No World data or migration changed.

The older full-suite run also found a Fault Lever test expecting pads 936–945 to remain unallocated. DescentMalRoutesV1 uses 936–941 on 2047 and DescentSanctuaryV1 uses 942–943 on 2156. The test now locates Fault Lever pads by map, type and class, verifies IDs 930–935 and checks links in both directions including unexpected inbound links.

### Set 12m · Holding Point squad turn-in order · 28 December 2026

The first paired client run showed a timing problem in the disposable observer. The leader started crate 3 at 56.795 seconds. The guest's PerformRecovery arrived at 57.940 seconds. The observer counted that event and tried other arguments before the leader's own recovery at 66.893 seconds. The run left the leader short of parts. For the repeat, send argument 1 once and wait for that character's UpdateObjectiveCounter for the expected stage and count before moving. This keeps the original ten-second object use intact.

The harness now checks both turn-in orders. In the early case the leader claims weapon 115842 while the guest still holds five detonators. Both reinforcements stay active. In the other case the guest claims 115843 first and the leader stays eligible. Both cases check the selected weapon in each inventory and reject repeat turn-ins. Six Holding Point and reinforcement checks passed. No gameplay values changed.

### Set 12n · Dockery and the Inferno soldiers · 28 December 2026

The 19.6 m result at the 1504 marker was a sampled distance to possible positions of pool 820038. It fell short of the survey's 20 m clearance goal. The server uses an inclusive 18 m scan for these soldiers at 100% detection, measured in three dimensions by `BehaviorManager.ScanCell`. The two extra metres are survey margin.

The zero-radius pool still allows movement. `SpawnPoolManager.SpawnPoint` can place a group on rings or scatter it, and `BehaviorManager.WanderZoneOf` permits 10 m around each home. The Albright regression checks the projected homes from `AshenSpawnReach.Homes` and each actual spawn, allowing the full wander radius toward Dockery and ignoring height. It tests the server scan at that limit and again 0.1 m inside detection. This covers idle detection at Dockery's position. A player standing closer to the soldiers or bringing an active fight to the NPC can still draw fire. Keep the existing placement.

### Set 12o · Mal Dys Lower exterior · 28 December 2026

The original survey measured distances to raw navmesh draws. The same method reproduced the 0.7 m outbound and 0.5 m return warnings at 531154. Those draws can land anywhere on a polygon touching the circle. The production server uses `SpawnPoolManager.SpreadCentre` before drawing. For 531148 the centre moves from (344.30, 331.10, 106.70) to (348.22, 330.40, 105.92). Pool 531154 stays at (541.80, 355.90, 71.90). `SpawnPoint` retries outside draws with `InsideDisc`, retaining a fallback if better draws fail. Raw draws alone can therefore understate risk at the first pool and overstate it at the second.

A detour via (470, 349, 0) failed on client terrain near X 501.7, Z 29.1 and later reached disconnected ground. A route via (340, 331.40, 60) and (510, 356.48, 130) passed the floor and pad tests but came within 19.7 m of a server draw at 531148. That left less than the 2 m margin used by `AshenSpawnReach.Clearance` beyond normal detection.

Keep Z at 60 from X 340 to X 450 before turning toward (510, 356.48, 130). The test follows navmesh paths between these points. For a separate local comparison, the same 1,500 calls to `SpawnPoint` per pool supplied both routes, with group size three and no spacing creature. Distances below are minima in metres to route samples spaced at most 0.5 m apart.

| Pool | Direct out | Direct back | Detour out | Detour back |
| --- | ---: | ---: | ---: | ---: |
| 531148 | 7.1 | 9.2 | 27.1 | 27.1 |
| 531154 | 2.4 | 1.0 | 24.7 | 22.1 |

The detour still passes within 0.2 m of raw polygon draws at 531154. No production draw in this trial fell outside either circle. The regression checks clearance from both server circles independently of random samples. Retain the survey warning for fallback spawns and verify actual combat separately. No changes to spawns or quest markers.

### Set 12p · Mal Dys floor and passage timing · 28 December 2026

The exterior tracks exported separately from the client floor contain 1,097 points outbound (558.0 m) and 1,087 on return (552.7 m). The minimum horizontal gap to the normal circle of 531148 was 25.16 m each way. For 531154 it was 24.65 m outbound and 21.92 m on return. The floor test now sends those floor heights through the proximity worker. It also checks the step away from 937 and back.

`DynamicObjectManager.LocalTeleporterWorker` targets the destination position plus one metre vertically. `PassagesWorker` holds the player for 3,000 ms. The protocol client counted one incoming move per transfer as a correction. Both moves matched the following Teleport positions in the same logged millisecond, at (659.07, 422.80, 254.93) and (647.30, 367.72, 104). Distinguish those expected arrivals from rejected walking steps.

The older full suite on 4b0a8608 stopped its global scene-use assertion at 1463 artifact-kit-1. The 1.16.5.0 client entry for 7112 is [3, 0, 0, 0, 0.0]. The binding already sends 3. Added the independently confirmed argument to the shared test table. The choice of model remains an estimate.

### Set 12q · Second targeting ledge exit · 28 December 2026

The eastern exit at X 132 has a smaller drop than X 113. It adds walking distance to the valley fork. Connecting the observed client positions between movement commands gives the following approximate distances. These omit the airborne portion and small movements between samples.

| Exit | Switch to edge | Vertical loss | Landing to fork |
| --- | ---: | ---: | ---: |
| X 113, Set 12g | 75.6 m | 12.06 m | 3.8 m |
| X 132, Set 12q | 76.7 m | 10.17 m | 19.9 m |

Keep X 113 as the primary exit. The X 132 landing offers an alternate way out. Near X 128 the grid route failed headroom at Z −69.76. The client skipped that bend and continued at Z −69.5. Sampling all turns as one continuous line flagged a knee-height obstruction near X 128 on the reverse walk and a headroom failure near X 115.37 going out. Checking each movement command separately against the surveyed fork at (115, 161.932, −73) passed the client floor and headroom checks in both directions. Retain the individual turns.

The 10 m threshold applies to the falling part of a descent. The server measures speed over at least 400 ms and looks for 12 m/s. A height difference alone cannot establish damage. The recorded client positions are coarser than server movement packets. Timing, movement and the landing point can change the outcome.

### Set 12r · Refuge catch and radio retries · 28 December 2026

The server checks map links once per second. Link 820101 covers a 9 m horizontal radius around (241, 225) and Y 118 through 142 inclusive. Two westward client jumps entered the volume. With all four points held the first recorded sample inside was (240.14, 139.07, 224.14). With Drill (38) lost it was (240.39, 141.68, 224.15), and the last falling sample was at Y 127.62. The replay uses one-second checks aligned with the last sample under test. Actual packet and worker timing can differ. The observations support the existing estimated placement for this approach. They do not establish catch coverage for every takeoff or Sprint rank.

The older full suite exposed a regression from the Descent radio retry change in b4729824. Marshes 1078 has only an arrival offer and requires clearing a failed journal entry first. Both timed Wolves routes also define an area entry offer on the arrival map. Use the existing area index to allow a failed entry through admission on that map, retaining journal blocking for arrival-only offers. This preserves the Wolves retry after deadline and reload as well as the Marshes alternative route.

### Set 12s · Pools exit and western bend · 28 December 2026

Link 71 leaves the squad copy of Pools (1763) at (−144, 185.5, −329.5) and arrives in Howling Maw (2051) at (1148.75, 247.5, 887.25), inside return link 108. A player logging back in after the Pools copy expires can also arrive here through `MapChannelManager.PlaceOutside`. The two cases were checked separately.

The existing region pool 540170 draws two to four Miasmas (540034, class 6170) around (1147.6, 246.1, 904.9), radius 15 m. Of 1,500 individual server `SpawnPoint` draws without a spacing creature, 600 fell within 18 m of the arrival, nearest 4.93 m. This measures positions only. The client runs confirmed targeting. Keep 406 → 346 as the recommended mission route. The alternate entrance belongs to Pools and Maw and can draw combat immediately.

The direct path through (740, 248.8, 596.8) fails near (739.4, 595.5). Moving the bend to X 720 allowed outward travel but the reverse climb reached 58°. Via (714, 245.73, 596) the ridge section from (815.6, 243, 704.4) to (724.8, 249.4, 561.6) passed in both directions. The full incoming track from 71 to that endpoint measures about 633 m. A longer reverse walk toward 71 still hits a 56° slope near (863.7, 735.7). The next obstruction toward Sherk is near (440.4, 35.2). This check covers the initial section only.

### Set 12t · Continuous Pools to Sherk terrain check · 28 December 2026

The original 94-point navmesh route from link 71 in Howling Maw to Sherk (510142) includes a step near X/Z (440.4, 35.2) with no floor within 1.1 m up and a 59° climb near (433.1, 23.6). Sampling the client terrain and placed meshes identified a passable line from (466, 62) via (429, 37) to (383.6, −1.2). The return slope near (863.7, 735.7) is avoided via (884, 716).

Small changes to the route affect where the continuous walk samples the floor. A shorter ridge crossing passed outward but caught a knee-height obstruction near (1122, 885) on return. Keeping both (713, 621) and (714, 596) passed in both directions. The southern bends include (−4, −142), (−15, −250), (−282, −710), (−338, −771), (−359, −792) and (−510, −1008). The test records the full sequence and uses the existing 0.6 m half-width and server support and collision checks. This is one tested line through existing geometry. No changes to spawns, map links, navigation or quest data.

### Set 12u · First visit from Gangus to Welling · 28 December 2026

A player arriving via wormhole 346 can walk to Welling without unlocking waypoint 252. The original 23-point navmesh route exceeded the 1.1 m climb limit near (−1006.8, −839.7). The return encountered a 58° slope near (−800.7, −1040.8). Bends at (−800, −1045) and (−1019, −828) passed the continuous client floor and server support and collision checks both ways. The floor track measured 747.55 m with 1,467 samples each way.

Checked all six creature slots in the isolated world copy. Of 85 pools with faction-zero creatures on 2051, pool 531185 was closest to this walk. Its centre was 148.31 m away in 3D, leaving 135.11 m after subtracting the radius. The alternate Pools to Sherk line crossed the radius of 531174 by 11.19 m. These are geometric measurements. Patrols, control-point ownership and actual pulls need separate checks. Keep 406 → 346 primary for both officers.

Wormhole 346 stores Y 199.80078 and the navmesh corner uses 199.8. The route assertion allows 1 cm between these coordinates. The transfer still checks the exact stored destination plus the server's 1 m arrival offset.

### Set 12v · Overland Mal Dys without waypoint travel · 28 December 2026

Used Kath's current Camp Cato spawn 820017 at (−256.2, 672.2, −296.6), entrance pad 936 and soldier pool 820018. The original descent failed on a 56° slope near X/Z (101.3, −102.7). The direct path from 936 to the soldiers lost the floor at (326, −109). The reverse route clipped a knee-height obstacle near (548, 430). Testing the northern section separately reproduced the floor break at (256.4, 859.4).

- From Kath follow the road through (−268.4, −167), (−254.8, −161), (−278, −125) and (−277, 108) to the fork at (−221.2, 74.4). Moving the first bend back to Z −166 made the continuous return exceed the 1.1 m climb limit.
- From the fork use (−132, −4) and (101, −107) toward Lower Resonator. Walk past 303 and use the Set 12p ridge near (510, 130) to 936. No waypoint selection is needed.
- From 936 retrace the shared road to the fork. For the 1471 hunt turn north through (−267, 150), (−179, 506) and (252.4, 864.8). Pass (449, 595) on the way to the soldiers. The regression test records all intermediate corners in both continuous walks.

In a local scan of 69 faction-zero pools across all six creature slots, the shared road came 1.86 m inside the radius of automatic pool 531166 near (84, −97). The hunt came within 15.36 m of the edge of automatic pool 531169. Control-point pool 531168 came within 0.11 m of the hunt after subtracting its radius. Its 531024 soldiers are distinct from mission soldiers 820018. Control-point pools 592305 and 592307 also came within 16 m on the shared road. These distances use 3D centre distance minus radius. They do not measure actual spawn draws or aggro. No spawn or loot changes.

### Set 12w · Mal Dys combat and marker sources · 28 December 2026

**Lower road.** A visible walk through 531166 drew three soldiers. Action 397 and a Knockback movement packet arrived together near (80.4, −94.4). The protected client followed that section without displacement. The southern bend from (8.4, −50.4) via (44.4, −130.8), (50, −144), (55.27, −150.8), (80, −131.2), (86.4, −129.2) and (131.2, −124.8) to (182.4, −124.8) measured 253.8 m. Clearance from the spawn circle in X/Z was 22.35 m at minimum. Preserve these endpoints when sampling. Recomputing the entire approach as one continuous line changed the samples near (45.3, −132.9) and failed at knee height. The test checks both joins within 0.3 m and checks server collision across each join in all four directions of travel.

**Upper Resonator.** Control point 36 owns garrison 531168. A Bane takeover brings those troops in by dropship. The harness must advance the landing before counting living guards. All four automatic mission soldiers remain available independently of ownership. With Bane control the visible approach drew 531024 soldiers and a grenadier in addition to the four mission soldiers. Under AFS control it drew just the four mission soldiers in this trial.

**Open 1471 discrepancy.** Client text 13073 directs the player to the Bane around Mal Dys. Objective 14219 and the cached [Eloh Down and Dirty listing](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty) specify soldiers. A fresh search found no historical pool list or drop rate. Both 531024 and 820018 use class 20757. The former is level 35 and the latter level 46. Two isolated kills of 531024 from 531168 during active 1471 gave no marker. The current binding lists only 820018. Template 531024 appears in 34 pools on 2047. Six are Upper Resonator garrisons. The centre of 531168 is just 10.01 m from the objective centre, within the 12 m marker. Enabling all 531024 on 2047 would also award credit at 531166 on the road and far outside the city. Investigate restricting additional eligibility to documented Mal Dys soldier pools. This batch leaves drop data unchanged.

### Set 12x · Genetic marker encodings · 28 December 2026

**1471 source decision** Client strings 13073 and 14219 and the cached [Eloh Down and Dirty listing](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty) agree on soldiers around Mal Dys. Another search for the mission, location and genetic markers found no historical spawn list. Set 12w identified 531168 inside the objective circle and confirmed the guards in combat. The world control point links identify six Upper Resonator garrisons carrying 531024 among its 34 Descent pools.

**ESTIMATE (0.3)** Include 531024 at pools 531137, 531143, 531151, 531152, 531161 and 531168 using the existing personal drop rules. This treats the Upper Resonator defenders as one group. Lower Resonator and road patrols such as 531166 stay outside the selection. Keep the four soldiers in 820018 available under either owner. No change to rates, quantities or rewards.

**Implementation** Paired migration 20271227004000_Descent_encodings updates the current 1471 binding and adds evidence 4. Downgrade restores the original creature list and removes that evidence. The optional pool list is omitted for older definitions. The loader checks pool map and creature slots. Spawn selection and loot creation check the list, and the loot dispenser retains the pool for pickup and commit checks.

### Set 12y · Marker identity and reconnect · 28 December 2026

The assisted client saw class 20757 with name ID 238 on the road and at the Upper Resonator. The original mission soldiers had the same class and no name ID. Both returned the same internal soldier name to the GM kill command. The packet fields distinguish the original group from the other soldiers, but cannot distinguish road and garrison pools on their own. Keep the server pool check and the Set 12x confidence of 0.3. No new historical assumptions.

For stacked markers use LootInfo template 111208, GotLoot class 26470 and UpdateObjectiveItemCounter for mission 1471 objective 1. The second pickup increased the stack and counter while the bot reported zero new inventory entries. The saved stack and counter both read two after shutdown. The next login restored two without a new grant.

### Set 12z · Return to Merrick and Lower Resonator fire · 28 December 2026

**Passages** Rechecked the existing Ellatha directions and the 936–941 rows against the client floors. The return from 820018 takes the southern bend in the same direction as the approach from Kath. The first and last bend samples meet the road within 0.05 and 0.11 m. The protected route covers about 3,306 m to 936. After 937 walk west to 938, then east from 939 to 940 and uphill from 941 to Merrick. The passage locations remain estimates from the earlier reconstruction.

**Lower Resonator** The automatic soldier pool 531169 is only one part of the risk. Under Bane control, point 37 also owns mortar pools 592305 and 592307. The original route comes within 13.73 and 15.50 m in 3D. The assisted combat trace matched the two class 7482 positions and action 411/1 to the damage packets. See BaneMortars.cs for the 60 m weapon range and Creature.AggroRange for the separate 18 m detection range.

**Alternate crossing** From (260.92, 329.56, −96.75) take X/Z (276, −25), (276, 15), (285, 55), (340, 65) and (355, 67). Rejoin at (439.58, 329.43, 60). This skips the stop at 303. Comparing both directions against 69 faction-zero pools across all six creature slots gave a minimum horizontal clearance of 20.80 m after subtracting pool radii. The test checks the seven nearest defenders and the joins on both walks. The first candidate that cleared the two mortars came within 10.22 m of 531147, so checking the full group mattered.

**Defender alerts** The crossing still comes within 16.4 m horizontally of point 37. ControlPoints.Alerts.cs checks horizontal distance and the kit uses the default DefenderAlertRadius of 40 m. Several defenders selected the client together shortly after it entered that radius. A route can avoid direct detection by an individual mortar and still alert the garrison. No spawn, ownership or combat rules changed.

### Set 13a · Choosing Sides from Ezekiel to Gangus · 28 December 2026

**Route evidence** The Set 12u assisted clients travelled to 406 by GM command. The world rows and client floors support a route through the Refuge and Fort Virgil. From Ezekiel take 943 → 942, then follow the tunnel to the pond at (−181, 0.555, 128). Link 820102 returns the player to (254, 146.36, 220) on the rim. The local passage arrives a metre above the pad. Use the pad itself for the start of the floor check.

**Waypoint requirement** From the rim the navmesh and client floor connect to Drill Resonator 305. Select Fort Virgil waypoint 186 if already discovered. DynamicObjectManager.SelectWaypoint checks destination discovery and availability. At Fort Virgil the automatic route directly to 406 stops on the wrong level. Use the Connection Hub entrance 384 on the upper floor to reach 363 in the tunnel, then walk to 406. The Gangus wormhole option 346 has a separate unlock check.

**Limits** The test character had no discovery for 186 before setup. A direct navmesh query from the rim to 406 stopped near (74.4, 263, −41.6). This does not establish that overland travel is impossible. No new placements, unlocks or historical estimates were added.

### Set 13b · Returning without Fort Virgil waypoint 186 · 28 December 2026

**Discovery** The Descent world row for 361 has a hospital label but type 2 (waypoint). The Camp Cato hospital is 184. From an available Drill waypoint 305 a character who already knows 361 can select it, walk to Connection Hub entrance 384, ride to 363, and use wormhole 406 to reach Gangus 346. This bypasses discovery of 186. No new transport or change to the discovery rules is needed.

**Terrain** The navmesh puts the rim and Drill in region 1569, Mal Dys Lower and Cato in 81, and the Fort Virgil upper deck in 774. Searches between different regions stopped short. The cached [Drill Instructors guide](https://tabularasa.fandom.com/wiki/Drill_Instructors) describes descending toward Drill by jumping down. Neither that account nor a further web search established a climb back up. The Lower control room and exterior have different heights. A fully pedestrian route out of Drill remains unverified.

**Cato to the hub** The client floor crosses the break between (−285.60, 673.20, −395.20) and (−284.90, 672.85, −397.10). Follow the switchback and ramp, then take the bend at (−273, 737.2, −590). The initial shorter line passed outbound but hit knee-height collision returning near (−280.6, 697, −425). The revised walk passed both ways at 0.6 m half-width with server support and no server collision. Each direction measured about 547 m over 1,051 samples. The nearest point on the outbound walk stayed 13.82 m from 186. Only 384 intersected the route among local passage triggers.

### Set 13c · First visit and contested departure · 28 December 2026

**Discovery** Descent entry through wormhole 406 or dropship 266 does not grant local waypoint 186 or 361. The dropship trigger grants its own station. The waypoint worker requires the player to approach within 2 m of an available pad. Passage 384 and Refuge links 820101/820102 do not require a local discovery. The retained 418 in the Set 13b save is a Velon Hollow waypoint on 2136. The local list filters by map, type and availability. A first visit can therefore lack a return selection even after discovering Drill 305. This establishes a gap in waypoint coverage. Whether every approach on foot bypasses discovery remains untested.

**Control** Point 38 links waypoint 305 and hospital 306. ControlPoints sets Contested when the Bane take the point. PlayerEnterWaypoint refuses a contested pad and PlayerExitWaypoint closes the window. SelectWaypoint checked the destination but accepted the source even after ownership changed. The wormhole and personal waypoint paths already check the source. Apply the same check to the station at selection time. No change to a transfer already accepted.

**Recovery** The player command .unstuck and hospital revival use Hospitals.AvailableTo on Descent. A known hospital or one unlocked by another waypoint can change the result. Drill 305 is about 119 m from 306, outside the 100 m waypoint unlock radius. A dropship extraction beacon (130285) still requires a discovered destination on the planet. Neither item possession nor dropship discovery is guaranteed. No extra waypoint or hospital grants were added.

**Historical discrepancy** The Descent table in the [period zone list](https://www.giddygamer.com/tabula/content/basics/zones.pdf#page=2) marks a hospital at Drill and leaves its waypoint cell blank. It lists both services at Cato and Fort Virgil. MapMarkerPreloader matches client marker 134419591468354 (type 2, WaypointTeleporter) to 305 at 4.88 m. TeleporterPreloader and control point 38 also identify 305 as a waypoint. Keep the existing pad. The period list does not establish an alternate uphill route.

### Set 13d · From Lower hospital to Camp Cato · 28 December 2026

**Recovery location** PlayerDeath.ReviveMe uses the hospital position plus GmMapCommands.PadHeight (1 m). With no prior hospital unlocks at Drill, Drill closed and Lower open, the fallback is 304 at (225.0039, 332.1289, 15.808594). The first client floor sample is at Y 332.16132. The walk to 303 also passed both ways over 209 samples each, but the road out does not require the pad.

**Uphill walk** The shortest navmesh route to 361 fails the client floor test near (−269.6, 100.4) uphill and (−269.0, −142.0) downhill. Leave 304 east via (255.6, 15.2), turn south through (266.8, 2.4) and take the Kath road west. The original surveyed line passes the floor checks but intersects the 531166 soldier circle. Take the Set 12w southern bend in reverse, then continue past Kath to the floor at Y 672.62 below waypoint 361. Using the stored waypoint height 673.16425 as the floor failed the endpoint check.

**Limits** Combining the local terrain samples with the independently sampled bend gives about 1,698 m each way. The nearest local passage, 853, stays over 4 m away. The route passes within 13.73 m of mortar site 592305 on the way out. Like the hospital, that site belongs to point 37. Recovery here assumes friendly Lower and does not establish safety if ownership changes. No new transport, terrain edits or estimates.

### Set 13e · Unanswered radio offers · 28 December 2026

**Reproduction** On transfer from Gangus 346 to Descent 406, the deferred arrival sent one optional 1496 call. Returning to the wormhole after leaving the 15 m circle sent none. MissionOfferAuthority rejected the area source because the map arrival still occupied the pending slot. The earlier real-client notes record a second call after declining. The harness reproduces an unanswered offer with the row still pending. Whether explicitly declining and ignoring the icon behave identically in the client needs a separate trace.

**Source check** MissionApplication uses optional radio calls on arrival, area entry and mission payout. The ordinary client acceptance handler consumes an offer. DeclineSharedMission is specific to party invitations. The server keeps an optional radio offer for the session, up to 24 hours. An accepted and abandoned mission has different state, so the existing abandonment test missed this case.

**Scope** In the 04000 world only 1496, 1489 and 1490 pair an area trigger with a map arrival or mission reward source. Both Wolves branches also failed when entering the tunnel after the Seismic payout with the first call unanswered. Reuse the current authorized call for an optional area reminder. Keep the existing source, session, offer ID and expiry. The transaction still checks eligibility and revalidates the offer before publication. No new source or timer was added. Repeating the same source, party invites and forced dialogues keep their existing rules.

### Set 13f · Fort Virgil route and rollback · 28 December 2026

**Client route** Use X/Z (−348.1, −707.7) and (−347.5, −696) through the tunnel. At the stairs go via (−336.45, −648.07), (−334.86, −648.3) and (−333.21, −655.55) before approaching Arvis. Approach 363 via (−323.43, −648.16). Leave 384 via (−362, −659) and (−354.8, −649.6) before turning to Chen. Approach Reynolds from the north via (−235.89, −596.44), (−236.8, −598.8) and (−235.2, −601.2). Exit south via (−238.07, −625.1), (−239.6, −626.4), (−238.1, −628.65), (−238.44, −631.09), (−240.42, −633.04) and (−245.22, −634.15) toward North. These were observed helper targets with intervening retries. They do not establish an uninterrupted shortest path.

**Rollback precision** The 4b0a8608 full run failed EachAbyssMigrationRunsUpTwiceAndDownTwice on rollback through Descent. An independent comparison of all tables written by Descent after downgrading to the preceding migration against a fresh database at that revision isolated three spawnpool rows. The preloader supplied single-precision X/Z values, stored widened in SQLite. V1 restored rounded decimal values. The SQLite 00100 Down wrapper now applies a guarded correction after the frozen V1 Down. A subsequent migration's Down would run too early and its correction would be overwritten. No change to the versioned content class, Up, MySQL or the migration count. The comparison found zero differences after correction and the original Abyss guard passed unchanged.

### Set 13g · Shaw and Dockery approach review · 28 December 2026

**Shaw** The earlier missing segment was resolved by the 211 → 361 route in Set 11x. The current five-map scan accepts both approaches. A floor-only check left the transfer and the conversation distance untested. The updated test accepts 1461, discovers Antaeus Hollow at the ramp, checks refusal without Cato discovery, adds that discovery to the fixture and performs the transfer. After reload it walks the client floor to Shaw. The ten-minute deadline is absent even after a simulated 15-minute delay and starts on objective 3 dispatch.

**Dockery** Set 12n confirmed the contact stands beyond the idle scan. That result does not cover the player's last few steps. Comparing its 200 recorded movement samples against every projected home of 820038, less the full 10 m wander radius, gave a minimum horizontal gap of 16.47 m near (517.25, −120.21) in X/Z. This puts a possible approach inside 18 m detection. The result is a conservative bound, not an observed attack. The old client run actually measured at least 27.45 m.

**Earlier turn** Leave the ramp at (526.17, −5.86, −141.54) and head to (505.5, −6.04, −114.7), southwest of Dockery. Both directions pass client floor and server geometry checks. All sampled positions keep at least 20 m from the projected idle soldiers after allowing their full wander. The server offers and completes the letter objective from the last sample. Pursuit, other enemies and combat remain outside this check. No content or spawn edits.

### Set 13h · Descent boss list and player access · 28 December 2026

**Title 514** The full suite still expected the pre-quest World with one Descent boss slot. In World 04000 the 1468 Preceptors 820025–820028 map to 9670, 9338, 9337 and 9339 in order. The other slot accepts either 9333 or 9331. Both names have a public speaker and a personal hostile form (510155 and 820019 for Merrick, 510156 and 820020 for Fortuna). The regression now checks the six distinct name IDs and five slots. Title eligibility still requires seven of eight. Y'mas, Snuffy and Billy Bob (9737, 9738, 9324) have no creature rows here, so the current roster alone cannot earn that title. No mission requirement or title rule changed.

**Normal play setup** Game/Client.LoadGameAccountEntry reads GameAccounts from ICharUnitOfWork. The Set 13f save had level 0 in Auth and 10 in the character database for the same account. All five game accounts in that copy had level 10. For normal testing verify player level 0 in both account tables, independently verify character progression and equipment, and record the actual route. Editing the two privilege values alone cannot establish normal play.

### Set 13i · Pathfinder and first arrival · 28 December 2026

**Descent Pathfinder 517** World 04000 has nine type 2 rows on 2047. They are 186, 187, 211, 268, 299, 301, 303, 305 and 361. Connection Hub pads 363 and 384 are now type 1 with reciprocal local links for the underground route to Arvis. The old count of eleven included those pads. Camp Cato 361 still counts despite its hospital label. The updated test checks all nine IDs and that the server awards and persists title 517 on discovering 361 last.

**First arrival for 1496** World lists level 46 and has no mission_prerequisite row for 1496. The only three wormhole_lock rows are from Divide 343 to 348, 358 and 400 for mission 1038. None covers 343 → 406. Wormholes.IsOpen allows an unmatched pair. DynamicObjectManager.SelectWormhole still requires proximity to an uncontested source and a valid destination. Check the actual selection and offer from Divide before relying on this route. This says nothing about surviving travel to the hub. Keep 406 → 346 for the Gangus handoff.

### Set 13j · First trip from Divide · 28 December 2026

**Foreas Base** World 04000 places dropship pad 249 at (−81, 119.5, 640.5) and wormhole 343 at (−35.117, 115.465, 765.422). The navmesh path from the pad passes sampled client floor, server support and cover checks. The server rejects a remote selection at 249. At 343 the wormhole list includes 406 even with no gained Descent destinations and the Arieki trip to 348 locked. The transfer lands at 406 plus one metre vertically. Loading Descent produces a single optional 1496 call which can be accepted.

**Reaching the start** Ordinary dropship selection requires prior discovery of 249, so a first visit still needs a route into the base. Wilderness links 10 and 11 enter Divide at (−965.80, 175.98, 634.85) and (498.48, 183.86, 1200.15). From 10 both navmesh queries complete, but the client check with 0.6 m lateral clearance finds knee-height obstructions near X/Z (−648.5, 579.7) toward 249 and (−623.7, 598.8) toward 343. Both queries from 11 stop near (452.8, 1195.2). These findings apply to the automatically chosen paths. No change to world positions or travel locks.

**Link 10 follow-up** Shifting corner 19 of the direct path four metres toward smaller Z still hit a knee-height obstruction near (−627.6, 596.2). Checking segments separately also flagged a second obstruction near (−169.2, 354.6) on the way into the base. Retest any detour continuously because navmesh corner heights can differ from the actual floor.

### Set 13k · Divide approach and Hunter weapons · 28 December 2026

**Link 10** Two paths passed the continuous client floor check. The tested route moves the ridge corner from (−623.6, 598.8) to (−623.6, 606.8) in X/Z and the base approach from (−168, 355.2) to (−168, 351.2). Across 2,808 samples the closest horizontal distance to a hostile pool after subtracting its spawn radius was 173.24 m (551112). The check considered all six slots of 62 hostile pools. The regression allows for 10 m of wandering in addition to the 20 m clearance threshold. It starts at the Wilderness side of 10, checks arrival inside return trigger 1, and runs the map link worker through the walk to Divide 343.

**Hunter weapons** The old full-suite guard failed on Preceptor Kai Zul (1468, 820027, name 9337). A query of all Hunter classes in World 04000 found a second missing weapon on Hunter Lord Sarbuk (1505, 820039, name 9723). Both are class 10166. The [Kai Zul listing](https://www.ellatha.com/tr/bossnpcview.asp?key=Preceptor+Kai+Zul&id=74) and Sarbuk objective evidence are recorded above. The server's HunterShields and MoreHunterShields migrations establish weapon class 10171 in slot 13 with color 1. HunterShield uses the drawn weapon for the shield effect. Both creatures were added after those migrations.

**Migration 20271227004100_Descent_hunter_shields** Follows 04000 on both providers. Insert only for those two Hunter IDs with empty weapon slots. Rollback targets those IDs and the exact slot, class and color. The appearance table has no provenance field, so rollback cannot distinguish an identical manually installed shield. No stats, spawns, rewards or mission gates changed.

### Set 13l · Hunter combat and Wilderness access · 28 December 2026

**Hunter combat** The combat checks use the 04100 spawns of Kai Zul and Sarbuk. Each has class 10171 in the weapon slot. Setting a fighting target through BehaviorManager draws the weapon and raises HunterShield. A frontal missile at 3 m returns a single reflection packet with the shooter's ID and the active shield effect ID. A second missile from behind reduces the Hunter's remaining armor and health total without a reflection while the shield is still raised. The harness then uses its existing kill helper for mission credit.

**Wilderness access** Bootcamp missions 1995 and 2005 put the player at (884.11, 305.8, 347.81). The automatic route from there reaches link 10 on the navigation mesh. The client floor check with 0.6 m lateral clearance first hits an obstacle near X/Z (792.4, 304.0). Sampling the uncorrected path at intervals up to 1 m against 117 hostile pools found three within 18 m after subtracting their spawn radii, including 580029. These are potential encounters. The check does not simulate pursuit or prove the route impassable.

**Alternative starts** The shortest paths from 49, 57, 61 and dropship 267 also hit knee-height obstacles. From Twin Pillars waypoint 51 the automatic route stayed over 135 m from hostile pool bounds but met a 0.74 m sill near (−109, −503). Moving the first three corners 6 m toward smaller Z cleared the sill and exposed a second obstacle near (−32, −534). Waypoint 51 requires prior discovery for fast travel.

**Twin Pillars detour** From 51 follow the path to 10 with four corner adjustments. Shift the three corners around X = −109 by −6 m in Z, the two around X = −34 and −30 by −4 m, those at X = −14 and −12 by +6 m, and those at X = 31 and 36 by +2 m. All 1,120 samples passed client floor, server support and cover checks. The nearest hostile pool after subtracting its radius was 580075 at 128.30 m horizontally. Applying the map link radius and 12 m vertical tolerance to the samples found only link 10, starting at sample index 1102. This gives an approach from an already reached location. Getting to Twin Pillars from the Bootcamp arrival remains unverified.

### Set 13m · Connected arrival and player setup · 28 December 2026

**First trip** The test starts at Twin Pillars waypoint 51 and activates all Wilderness and Divide map links. The first transfer must occur inside link 10 and land at its stored destination. The same player leaves return gate 1 without a transfer, walks to 343 and sees 406 in the wormhole window. The trip to 348 still requires Arieki. Both the Twin Pillars and Foreas Base tests use the same checks for a first arrival in Descent.

**Fresh character** The local [account setup guide](setup.md#creating-accounts) describes registration through Game and Auth. Game loads a separate game account on first login. BootcampEntryPolicy checks the account's skip entitlement. A fresh account created in a private, loopback-only server on World 04100 received player level 0 in both databases. Its first character entered private map 1985 at character level 1 with zero XP and no skip entitlement. The Bootcamp transfer to Wilderness is separate from the verified route starting at Twin Pillars.

### Set 13n · Bootcamp route toward Wilderness · 28 December 2026

**Initiation 1990** World 04100 places the two 10 m areas at (389.09, 132.99, −28.39) and (388.80, 132.99, 6.30). From the entry save near (389.80, 136.79, −80.66) the character faced the stairs away from the destination. Walking toward increasing Z crossed both areas in order. McAllister 510203 stands at (387.2, 125.57, 53.3). The real client displayed both the 1990 handoff and 1992 follow-up.

**Next stage** BootcampEndToEndTests.CompleteGearingUp and the active objective point to Delessio first. The client markers place the equipment crate near (398, 122, 173) and range near (384.7, 119.4, 186.8). The harness exercises progress through departure to Alia Das. The real character still needs to earn that departure.

### Set 13o · Equipment and range checks · 28 December 2026

The 1992 tracker asks the recruit to equip gear. In the real client the first right-click on boots 13066 completed objective 2 while the other four items remained in the backpack. This agrees with CompleteGearingUp in BootcampEndToEndTests. The crate gave 20 cartridges. After loading and hitting a dummy once, the saved rifle 13713 held 19 rounds. Lightning used the first ability slot after Hartmann’s second briefing. The XP delta matched BootcampGearingUpTests and the client chat. No tuning change or new estimate.

### Set 13p · Bootcamp death during the approach to Tizzik Gi · 28 December 2026

The private server recorded death, disconnect, then hospital arrival. The client exit cause remains unknown. The real client returned to the medical tent with objective 1 active. That establishes preserved progression. It does not establish how many escorts returned.

MapChannelManager.RemovePlayer detached the mission scenes before RemovePlayerCharacter called PlayerDeath.PlayerLeaving. At that point RecoverBootcampEscorts could no longer find the running experience to clear defeat records. Reproducing that order with one fallen escort brought back only two. Recover dead Bootcamp players before detach when no transfer is pending. The existing later call checks for death and skips players who already revived. Other maps retain their removal order.

The regression case runs removal while dead and uses the fixture character store to save the resulting position. ReconnectFresh does not populate the new player's coordinates, so the position assertion reads the stored character. The test checks the restored squad and objectives on a fresh instance. No quest data or estimates changed.

### Set 13q · Disconnect state during Bootcamp hospital recovery · 28 December 2026

Set 13p corrected the removal order but its test left the client in game. Client.Close sets ClientState.Disconnected and marks the player disconnected before the map worker calls RemovePlayer with logout enabled. RecoverBootcampEscorts required Ingame, so the first fix still left the two defeated recruits in the save after a real connection loss.

The corrected test uses both flags and the logout path. It reproduced two restored recruits out of three when one had fallen. On a disconnected hospital return, clear the same defeat records as a manual return, then let the next login recreate the followers. Skip spawning replacements in the departing instance. Retain the active assignment, owner, scene, map and transfer checks. No change to Descent content or estimates.

### Set 13r · Tunnel combat on the normal route · 28 December 2026

The level 8 and 9 enemies visible to the level 2 recruit match the route group described in [world testing](world-testing.md#capture-the-flag-encounter-and-escort). World rows 510221 through 510226 cover levels 8 through 13. The level 2 bridge template 510216 is separate. The two deaths occurred near (226, 108, 100) and (245, 117, 76). Neither reset the objective. This run gives no basis to change the encounter levels or respawn times.

### Set 13s · Refugee Base Medic and the Caldera approach · 28 December 2026

The character’s only saved hospital was 598, matching the Refugee Base Medic entry in HospitalGraveyards and the World teleporter at (357.90, 120.33, 156.52). The other Bootcamp hospital, 99, lies near extraction at (−225.35, 99.60, −70.52). The green marker inside the base did not give this recruit a closer respawn.

The shipped navigation mesh turns from (256, 124, 69) toward (240, 110, 94), then runs west at Z 95 to the second bridge. The client crossed the bridge and entered through the eastern gate with all three recruits. At the gate the crates to the right of the ramp blocked forward movement. Moving left cleared them. The level 12 infantry near the northern building killed Corin before a confirmed hit on Tizzik Gi.

### Set 13t · Treebacteria persistence · 28 December 2026

The approved single Lerch conversation matches package 1942 on objective 2. Reloading the saved inventory and journal at nine and ten pickups confirmed the threshold. After the exchange, another objective 2 request could not duplicate control 111194. The player still carried ten samples 111193 until turn-in. This verifies the server implementation of the earlier decision. No new estimates or changes to mission data.

### Set 13u · Mox kill order and Caldera firing distances · 28 December 2026

Client counters 13946 and 13949 distinguish the pack from Maximillian. The new reverse-order test confirms that killing ten ordinary Mox completes objective 2 alone after a reload. Killing Maximillian then emits one completion notice and the reward remains available on reload.

BootcampCombatContent.Up raises Tizzik Gi from the original seed level 6 to 13. The private World database confirms level 13. The route has three level 9 Thrax near X 214, Z 96, four level 10 near X 158, Z 100, three level 11 near X 124, Z 143 and four level 12 near X 91, Z 157. Actions 510222 through 510225 list a 24 m maximum range and 1600 ms cooldown. The only loaded weapon in the character store was 13713 with 20 rounds. Its itemtemplate_weapon range is 60 m. Try pulling one group from cover before advancing. These rows alone cannot establish line of sight, aggro distance or survival. No tuning or new estimates.

### Set 13v · Caldera approach before the bridge · 28 December 2026

The 13u query ended at X 235 and missed the earlier groups. Joining spawnpool, creature and creature_action on map 1985 shows three level 8 Thrax at X 258–261, Z 68–69 and four more level 9 Thrax at X 240–243, Z 89–92. Both groups have 24 m rifle range. At the bend the client already showed a level 9 target in close combat. The server recorded death at (254.26, 121.64, 72.55). Stopping at the bend leaves both packs in reach. No encounter values changed.
