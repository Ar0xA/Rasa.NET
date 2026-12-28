# Valverde Descent missions: sources (cross-reference)

The 39 missions of the Valverde Descent quest branch, taken from the full mission cross-reference of the 1.16.5.0
client. For each mission: the client text and objectives, the sources found (TaRapedia, TR MMO DB, Ellatha,
Ten Ton Hammer, archived fan and official pages, patch notes) and a rebuild summary with the source of each
value. Values without a source are marked ESTIMATE. "This PR" rows (where present) show the data this PR adds.

Playtest status and the deviations from the original game: `docs/descent-playtest.md`.

| Zone | Missions |
| --- | ---: |
| Descent | 38 |
| Divide | 1 |

## Descent

### 1348 — Take a Flying Leap


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: Telechute (mission item, removed on completion) — source: [web](https://tabularasa.fandom.com/wiki/Fort_Virgil_mission_list)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Leap from the dropship pad with the telechute in your backpack.
  - objectives (client): Leap off the Fort Virgil Landing Pad to test out the Telechute; Report in to Corporal Cannell; Leap off the Fort Virgil Landing Pad to test out the Telechute; Report in to Corporal Cannell; Leap off the Fort Virgil Landing Pad to test out the Telechute; Report in to Corporal Cannell
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Corporal Cannell
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
  - prerequisites: Requires completed mission 1351
- **Web:** zone: Foreas / Valverde / Descent (Fort Virgil); giver: Corporal Cannell; items: Telechute (mission item, removed on completion) — Descent mission from Corporal Cannell at Fort Virgil. Patch notes (2008-01/02) note it did not complete or fail if the player kept jumping 3 times; 2008-06-23 notes the telechute now appears in the Equipment tab and is removed on completion. It is a requirement for 'The skeletons in your closet'. Sources: [Fort Virgil mission list - TaRapedia](https://tabularasa.fandom.com/wiki/Fort_Virgil_mission_list), [Updates/2008-06-23 - TaRapedia](https://tabularasa.fandom.com/wiki/Updates/2008-06-23), [The skeletons in your closet - TaRapedia](https://tabularasa.fandom.com/wiki/The_skeletons_in_your_closet)
- **TaRapedia mission list** [Fort Virgil mission list](https://tabularasa.fandom.com/wiki/Fort_Virgil_mission_list): zone Descent, area Fort Virgil, given by Corporal Cannell
- **IGN TR boards** [vnboards.ign.com:80/tabula_rasa_general_board/b22750/106459602/p1/?](https://web.archive.org/web/20080302101520/http://vnboards.ign.com:80/tabula_rasa_general_board/b22750/106459602/p1/?): “is not working correctly; enemies get flashed eyes, but they can still attack you up to, and including, 60 meters away while "blinded". / o Mission: Take a Flying Leap (Descent): Does not complete or fail if you choose to continue to jump 3 times. / o Ability: Self-Destruct: Demolitionist: Occasionally you will get stuck in place after being hit in PVP. Restart your game to correct the issue.”
- **PlayTR EU** [eu.playtr.com/en/news_article/deployment_93_patchnotes_and_known_issue …](https://web.archive.org/web/20090105235435/http://eu.playtr.com/en/news_article/deployment_93_patchnotes_and_known_issues_5th_june_2008_test_server): “leaves a PvP clan (by their own decision - not including kicks) it will keep any other character from joining another PvP clan for 7 days. / Descent: Take a Flying Leap - The telechute will now appear in the Equipment tab of your inventory. / Descent: Take a Flying Leap - The telechute is now correctly removed from your character upon completing the mission.”
- **PlayTR EU** [eu.rgtr.com:80/en/news_article/patch_notes_and_known_issues_26th_febru …](https://web.archive.org/web/20080303001652/http://eu.rgtr.com:80/en/news_article/patch_notes_and_known_issues_26th_february_2008): “h” is not working correctly; enemies get flashed eyes, but they can still attack you up to, and including, 60 meters away while “blinded”. / Mission: Take a Flying Leap (Descent): Does not complete or fail if you choose to continue to jump 3 times. / Ability: Self-Destruct: Demolitionist: Occasionally you will get stuck in place after being hit in PVP. Restart your game to correct the issue.”
- **RGTR official site** [rgtr.com:80/news/patch_notes/patch_notes_and_known_issues_109.html](https://web.archive.org/web/20071011062613/http://rgtr.com:80/news/patch_notes/patch_notes_and_known_issues_109.html): “Issue: Cannot turn in mission / Foreas Valverde Descent / Mission: Take a Flying Leap / Issue: The mission does not complete if you choose to jump 3 times / Mission: Just the Artifacts, Man”
- **RGTR official site** [www.rgtr.com/news/patch_notes/patch_notes_and_known_issues_0.html](https://web.archive.org/web/20081117172617/http://www.rgtr.com/news/patch_notes/patch_notes_and_known_issues_0.html): “rently has a bug where you cannot deploy one mine of each type at the same time. You can currently only deploy 3 different types at a time. / Mission: Take a Flying Leap (Descent): Does not complete or fail if you choose to continue to jump 3 times. / Mission: Release the Hounds (Torden:Mires): Fort Haroun Officer traitor regens too fast.”

- **Chain** (explicit prerequisite links): The General's Daughter chain (3 missions), step 2
  - Requires: The General's Daughter (id 1351) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: The Skeletons in your Closet (id 1359) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/The_skeletons_in_your_closet), this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1351 — The General's Daughter


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 90000 XP; 5100 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Escort Sarah Montefell to meet up with Private Murray. Make sure the Base Guards don't detect you on the way!
  - objectives (client): Escort the General's daughter to meet Private Murray; Distract Base Guard Bernstein; hidden objective to acquire the escort; Talk to Sarah Montefell
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Corporal Cannell → Private Murray
  - reward: 90000 XP; 5100 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
- **Web:** zone: Foreas / Valverde / Descent (Fort Virgil); giver: Corporal Cannell — Listed under Corporal Cannell in the Fort Virgil mission list. Sources: [Fort Virgil mission list - TaRapedia](https://tabularasa.fandom.com/wiki/Fort_Virgil_mission_list)
- **TaRapedia mission list** [Fort Virgil mission list](https://tabularasa.fandom.com/wiki/Fort_Virgil_mission_list): zone Descent, area Fort Virgil, given by Corporal Cannell
- **WarCry TR** [tr.warcry.com:80/forums/read/191.50079](https://web.archive.org/web/20071013203606/http://tr.warcry.com:80/forums/read/191.50079): “Mission: Just the Artifacts, Man / Issue: The mission is not offered correctly to the player / Mission: The General's Daughter / Issue: Mission does not complete correctly / ----------------------------------”

- **Chain** (explicit prerequisite links): The General's Daughter chain (3 missions), step 1
  - Leads to: Take a Flying Leap (id 1348) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1359 — The Skeletons in your Closet


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 60,000 XP; 4,500 credits; Class IX EMP Bomb (2); Class IX Armor Charger (2); Class IX Cryogenic Grenade (4); Class IX Incendiary Grenade (4) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/The_skeletons_in_your_closet)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Report to the specific locations to make a complete fool of yourself.
  - objectives (client): Share your Skeletons at the Fort Virgil Arrival Point; Report to the Armor Shop; Report to the Fort Virgil Hospital
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Corporal Cannell
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
  - prerequisites: Requires completed mission 1348
- **TaRapedia** [The skeletons in your closet](https://tabularasa.fandom.com/wiki/The_skeletons_in_your_closet) [stub, bug noted]: giver: Corporal Cannell; at: Fort Virgil; zone: Descent; requires: Take a Flying Leap; XP: 60,000; credits: 4,500; items: Class IX EMP Bomb (2); Class IX Armor Charger (2); Class IX Cryogenic Grenade (4); Class IX Incendiary Grenade (4); reward from: Corporal Cannell
  - overview: Objectives: • Share your Skeletons at the Fort Virgil Arrival Point • Report to the Armor Shop • Report to the Fort Virgil Hospitial
  - objectives: • Share your Skeletons at the Fort Virgil Arrival Point • Report to the Armor Shop • Report to the Fort Virgil Hospitial
  - walkthrough: The locations to travel to to complete this mission are not marked. The first objective completes by traveling through the transporter near Corporal Cannell, marked "Wormhole Transport", and proceeding to the center of the room you arrive in. Then proceed back through the transport and up to the weapons shop, not the armor shop as it says in your mission list.
- **TaRapedia mission list** [Fort Virgil mission list](https://tabularasa.fandom.com/wiki/Fort_Virgil_mission_list): zone Descent, area Fort Virgil, given by Corporal Cannell

- **Chain** (explicit prerequisite links): The General's Daughter chain (3 missions), step 3
  - Requires: Take a Flying Leap (id 1348) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/The_skeletons_in_your_closet), this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1405 — Thieves in the Night


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Retrieve 10 of the Eloh artifacts looted by Light Benders from the nearby dig site.
  - objectives (client): Retrieve artifacts stolen by the Light Benders
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Curator Daro
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet

### 1406 — Just the Artifacts, Man


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Report to Curator Daro in Beatrice Lake and retrieve the Eloh artifact that General Montefell is searching for. Return the artifact to Montefell once it is in your possession.
  - objectives (client): Collect the artifact from Curator Daro; Retrieve the artifact for General Montefell
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver General Montefell
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
- **RGTR official site** [rgtr.com:80/news/patch_notes/patch_notes_and_known_issues_109.html](https://web.archive.org/web/20071011062613/http://rgtr.com:80/news/patch_notes/patch_notes_and_known_issues_109.html): “Mission: Take a Flying Leap / Issue: The mission does not complete if you choose to jump 3 times / Mission: Just the Artifacts, Man / Issue: The mission is not offered correctly to the player / Mission: The General’s Daughter”

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 1
  - Leads to: Special Deliveries (id 1464) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1461 — Raging Inferno [instance]


- **Instance:** Outpost Inferno — client objective/log text: "Report to Captain Shaw on the path to Outpost Inferno"
- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 6900 credits; choose 1 of: Weapon Module: Debuff Electric Resist [5], Weapon Module: Debuff Virulent Resist [5], Weapon Module: Debuff Fire Resist [5], Weapon Module: Debuff Ice Resist [5] — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 130000 XP; 6900 credits; Modification: Debuff to Electric Resist; Modification: Debuff to Virulent Resist; Modification: Debuff to Fire Resist; Modification: Debuff to Ice Resist — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Raging_Inferno)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Rendevous with Captain Shaw along the road to Outpost Inferno, then escort the reinforcements to Corporal Richardson at the Inferno exterior battlefield.
  - objectives (client): Escort the reinforcements to Corporal Richardson at Outpost Inferno; Report to Captain Shaw on the path to Outpost Inferno
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Captain Maddox → Corporal Richardson
  - reward: 130000 XP; 6900 credits; choose 1 of: Weapon Module: Debuff Electric Resist [5], Weapon Module: Debuff Virulent Resist [5], Weapon Module: Debuff Fire Resist [5], Weapon Module: Debuff Ice Resist [5]
- **TaRapedia** [Raging Inferno](https://tabularasa.fandom.com/wiki/Raging_Inferno) [stub]: giver: Captain Maddox; at: Descent; zone: Descent; requires: Level 46; XP: 130000; credits: 6900; items: Modification: Debuff to Electric Resist; Modification: Debuff to Virulent Resist; Modification: Debuff to Fire Resist; Modification: Debuff to Ice Resist; reward from: Corporal Richardson
  - overview: Objectives: • Report to Captain Shaw on the path to Outpost Inferno • Escort the reinforcements to Corporal Richardson at Outpost Inferno (10 min timer)
  - objectives: • Report to Captain Shaw on the path to Outpost Inferno • Escort the reinforcements to Corporal Richardson at Outpost Inferno (10 min timer)
  - walkthrough: Once you accept the mission from Captain Shaw, you have 10 min to escort a group of soldiers to Outpost Inferno. It would be prudent to kill the immediate enemies before accepting mission from Captain Shaw.
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Captain Maddox
- **IGN TR boards** [vnboards.ign.com/tabula_rasa_general_board/b22750/106585290/r106594805 …](https://web.archive.org/web/20080518034441/http://vnboards.ign.com/tabula_rasa_general_board/b22750/106585290/r106594805/): “* Fixed Plains: Rock and Rumble mission item to go into correct inventory slot. / * Fixed Descent: Raging Inferno to delete the correct number of spawns when abandoned. / * Fixed reward levels in Pravus Research.”

- **Requires (name not matched to a mission):** Level 46 — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Raging_Inferno)

### 1462 — Defender of the Weak


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20081202022327/http://tr.mmodb.com/quests/defender-of-the-weak-343.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 90000 XP; 5100 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna)
  - location: Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna&id=78)
- **Client:** Report to Albert Corman at the main dig site and escort an archeologist back to Fortuna Village.
  - objectives (client): Report to Albert Corman inside the main dig site; Escort the Corman Archeologist back to town
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Archeologist Ford
  - reward: 90000 XP; 5100 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
- **TaRapedia** [Defender of the Weak](https://tabularasa.fandom.com/wiki/Defender_of_the_Weak) [stub]: giver: Curator Daro; at: Descent; zone: Descent; reward from: Curator Daro
  - overview: Objectives: • Report to Albert Corman inside the main dig site • ??? (escort scientists)
  - objectives: • Report to Albert Corman inside the main dig site • ??? (escort scientists)
- **TaRapedia mission list** [Fortuna Village mission list](https://tabularasa.fandom.com/wiki/Fortuna_Village_mission_list): zone Descent, area Fortuna Village, given by Curator Daro
- **TR MMO DB** [Defender of the Weak](https://web.archive.org/web/20081202022327/http://tr.mmodb.com/quests/defender-of-the-weak-343.php): level: 45; starts at npc: Curator Daro; starts in zone: Descent; objectives: Speak with Albert Corman
  - related mob Albert Corman (not in the archived bestiary pages)
- **TR MMO DB NPC** [Albert Corman](https://web.archive.org/web/20080905090358/http://tr.mmodb.com/bestiary/albert-corman-764.php): Quest NPC, zone Descent (related to this quest)
- **Where (locations / coordinates):**
  - Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna)
  - Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna&id=78)
- **Ellatha boss NPC** [Fortuna](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)
- **Ellatha boss NPC** [Fortuna](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna&id=78): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)

### 1463 — Pieces of History


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Locate 10 of the missing Eloh artifact shards and return them to Curator Yardley in Beatrice Falls.
  - objectives (client): Collect the missing artifact shards and return them to Curator Yardley
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Curator Yardley
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet

### 1464 — Special Deliveries


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Montefell wants you to deliver a package, but you should speak to Commander Kath and Captain North before continuing your assignment.
  - objectives (client): Report to Commander Kath; Report to Captain North in HQ
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver General Montefell
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
  - prerequisites: Requires completed mission 1406
- **TaRapedia** [Special Deliveries](https://tabularasa.fandom.com/wiki/Special_Deliveries) [stub]: giver: General Montefell; at: -410, -644; zone: Descent
- **NPCs (TaRapedia NPC pages):**
  - [Commander Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick): Descent, Merrick's Quarters, /loc 382, 389, 277 (named in client text)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 2
  - Requires: Just the Artifacts, Man (id 1406) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Fortuna Smiles (id 1465) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Fortuna_Smiles), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Eloh Down and Dirty (id 1471) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1465 — Fortuna Smiles


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Fortuna Corman: Descent, Block AA-23, /loc 545, 418, 164 — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Fortuna_Corman)
  - location: Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna)
  - location: Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna&id=78)
- **Client:** Locate Fortuna Corman inside Block AA-23 in the Bane city of Mal Dys.
  - objectives (client): Locate Fortuna Corman in Block AA-23 of Mal Dys
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Commander Kath → Fortuna Corman
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
  - prerequisites: Requires completed mission 1464; Package delivered to Kath
- **TaRapedia** [Fortuna Smiles](https://tabularasa.fandom.com/wiki/Fortuna_Smiles) [stub]: giver: Commander Kath; at: -257, -295; zone: Descent; requires: Special Deliveries
- **Where (locations / coordinates):**
  - Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna)
  - Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna&id=78)
- **NPCs (TaRapedia NPC pages):**
  - [Fortuna Corman](https://tabularasa.fandom.com/wiki/Fortuna_Corman): Descent, Block AA-23, /loc 545, 418, 164 (named as giver/receiver)
- **Ellatha boss NPC** [Fortuna](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)
- **Ellatha boss NPC** [Fortuna](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna&id=78): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 3
  - Requires: Special Deliveries (id 1464) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Fortuna_Smiles), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Into the Refuge (id 1553) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge)
  - Leads to: Into the Refuge (id 1558) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Merrick and his Mercenaries (id 1561) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1466 — Betrayal of Fortuna


- **Rebuild summary:**
  - level: 47 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 9400 credits; choose 1 of: Motor Assist Armor Vest, Bio Armor Helmet, Hazmat Armor Vest, Reflective Armor Vest — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 9400 credits; Phoenix Motor Assist Armor Vest; Teleract Bio Armor Helmet; Prodigy Hazmat Armor Vest; Prodigy Reflective Armor Vest — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Commander Merrick: Descent, Merrick's Quarters, /loc 382, 389, 277 — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Commander_Merrick)
  - location: Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
  - location: Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna)
- **Client:** Interrogate Fortuna Corman in Block AA-23. Report back to Commander Merrick with any information she reveals.
  - objectives (client): Eliminate Fortuna Corman; Deliver Merrick's message to Fortuna Corman
- **This PR:** revision `descent_1_16_5`, level 47, solo, category 10000050 (Battlefield (Descent)), giver Captain North → Commander Merrick
  - reward: 130000 XP; 9400 credits; choose 1 of: Motor Assist Armor Vest, Bio Armor Helmet, Hazmat Armor Vest, Reflective Armor Vest
  - prerequisites: Requires completed mission 1471; Delivered the package to North; Requires level 47
- **TaRapedia** [Betrayal of Fortuna](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna) [stub]: giver: Captain North; at: Fort Virgil; zone: Descent; requires: Eloh Down and Dirty; credits: 9400; items: Phoenix Motor Assist Armor Vest; Teleract Bio Armor Helmet; Prodigy Hazmat Armor Vest; Prodigy Reflective Armor Vest; reward from: Commander Merrick
  - overview: Interrogate Fortuna Corman in Block AA-23. Report back to Merrick with any information she reveals.
  - objectives: • Deliver Merrick's message to Fortuna Corman • Eliminate Fortuna Corman
  - walkthrough: You have 30 seconds to kill Fortuna Corman, after which the mission fails and can be reaccepted from Merrick. She does not fight back, and starts to run.
- **TaRapedia mission list** [Fort Virgil mission list](https://tabularasa.fandom.com/wiki/Fort_Virgil_mission_list): zone Descent, area Fort Virgil, given by Captain North
- **Where (locations / coordinates):**
  - Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
  - Fortuna, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna)
- **NPCs (TaRapedia NPC pages):**
  - [Commander Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick): Descent, Merrick's Quarters, /loc 382, 389, 277 (named as giver/receiver)
  - [Fortuna Corman](https://tabularasa.fandom.com/wiki/Fortuna_Corman): Descent, Block AA-23, /loc 545, 418, 164 (named in client text)
- **Ellatha boss NPC** [Commander Merrick](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)
- **Ellatha boss NPC** [Fortuna](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)
- **Ellatha boss NPC** [Fortuna](https://www.ellatha.com/tr/bossnpcview.asp?key=Fortuna&id=78): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 4
  - Requires: Eloh Down and Dirty (id 1471) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna), [TaRapedia](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty), this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1467 — Beacon in the Night


- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20080829155557/http://tr.mmodb.com/quests/beacon-in-the-night-340.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 140000 XP; 7050 credits; choose 1 of: Shotgun, Virulent Leech Gun, Cryogenic Grenade Launcher, Incendiary Net Gun — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 140,000 XP; 7,050 credits; Voltrox Shotgun; ChiTech Virulent Leech Gun; Vextronics Cryogenic RPG Launcher; Eclipse Incendiary Net Gun — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Beacon_in_the_Night)
  - reward: 7050 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB](https://web.archive.org/web/20080829155557/http://tr.mmodb.com/quests/beacon-in-the-night-340.php)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Locate one of the Predator radio-control consoles found near any of the Phi Resonators. Trip the switch to scramble the programming signal.
  - objectives (client): Activate any of the Predator Radio-Control Beacons
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Field Sergeant Tick
  - reward: 140000 XP; 7050 credits; choose 1 of: Shotgun, Virulent Leech Gun, Cryogenic Grenade Launcher, Incendiary Net Gun
- **TaRapedia** [Beacon in the Night](https://tabularasa.fandom.com/wiki/Beacon_in_the_Night) [stub]: giver: Field Sergeant Tick; at: Descent; zone: Descent; requires: Level 46; XP: 140,000; credits: 7,050; items: Voltrox Shotgun; ChiTech Virulent Leech Gun; Vextronics Cryogenic RPG Launcher; Eclipse Incendiary Net Gun; reward from: Field Sergeant Tick
  - overview: •; Locate one of the Predator radio-control consoles found near any of the Phi Resonators. Trip the switch to scramble the programming signal.
  - objectives: • Activate any of the Predator Radio-Control Beacons
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Field Sergeant Tick
- **TR MMO DB** [Beacon in the Night](https://web.archive.org/web/20080829155557/http://tr.mmodb.com/quests/beacon-in-the-night-340.php): level: 45; starts at npc: Field Sergeant Tick; starts in zone: Descent; objectives: Activate any of the Predator Radio-Controlled Beacons, Return to Field Sergeant Tick; reward: 7050

- **Requires (name not matched to a mission):** Level 46 — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Beacon_in_the_Night)

### 1468 — Drill Instructors


- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20081202022625/http://tr.mmodb.com/quests/drill-instructors-338.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 280000 XP; 9400 credits; choose 1 of: Armor Module: Body Bonus [5], Armor Module: Mind Bonus [5], Armor Module: Spirit Bonus [5], Weapon Module: Crit Hit Bonus [5] — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 9400 credits; Modification: Body Bonus; Modification: Mind Bonus; Modification: Spirit Bonus; Modification: Crit Hit Increase — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Drill_Instructors)
  - reward: 9400 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB](https://web.archive.org/web/20081202022625/http://tr.mmodb.com/quests/drill-instructors-338.php)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Eliminate the Bane drill technician located at each of the phi resonators.
  - objectives (client): Eliminate Preceptor Vaasti; Eliminate Preceptor Maalev; Eliminate Preceptor Kai Zul; Eliminate Preceptor Gissa
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Captain Maddox
  - reward: 280000 XP; 9400 credits; choose 1 of: Armor Module: Body Bonus [5], Armor Module: Mind Bonus [5], Armor Module: Spirit Bonus [5], Weapon Module: Crit Hit Bonus [5]
- **TaRapedia** [Drill Instructors](https://tabularasa.fandom.com/wiki/Drill_Instructors) [stub]: giver: Captain Maddox; at: Antaeus Hollow; zone: Descent; requires: Level 46 ???; credits: 9400; items: Modification: Body Bonus; Modification: Mind Bonus; Modification: Spirit Bonus; Modification: Crit Hit Increase; reward from: Captain Maddox
  - overview: Eliminate the Bane drill technician located at each of the phi resonators.
  - objectives: • Eliminate Preceptor Gissa • Eliminate Preceptor Kai Zul • Eliminate Preceptor Maalev • Eliminate Preceptor Vaasti
  - walkthrough: Gissa is on the path leading to entrance of Control Point Virgil's Resonator. Kai Zul is a hunter. He patrols a path between the south end of southern bridge to Control Point Mal Dys Lower Resonator and a point somewhere east from there. One possible fast way to get there: East from north entrance of Camp Cato. Jump down. Follow northern edge of Camp Inferno as far east as possible. Jump down, and you land close to the bridge. The area is full of fast respawning patrols so it takes some work to create a spot to fight him. Maalev is as caretaker to be found just outside southern entrance to …
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Captain Maddox
- **TR MMO DB** [Drill Instructors](https://web.archive.org/web/20081202022625/http://tr.mmodb.com/quests/drill-instructors-338.php): level: 45; starts at npc: Captain Maddox; starts in zone: Descent; objectives: Eliminate Preceptor Gissa, Eliminate Preceptor Kai Zul, Eliminate Preceptor Maalev, Eliminate Preceptor Vaasti, Return to Captain Maddox; reward: 9400
  - related mob Preceptor Gissa (not in the archived bestiary pages)
- **TR MMO DB NPC** [Captain Maddox](https://web.archive.org/web/20081121161255/http://tr.mmodb.com/bestiary/captain-maddox-746.php): Quest NPC, location Antaeus Hollow, zone Descent (starts this quest)

- **Requires (name not matched to a mission):** Level 46 ??? — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Drill_Instructors)

### 1470 — Take it or Leave it


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Return to Specialist Crowley with news of her fiancee's death.
  - objectives (client): Deliver the note... and perhaps the armor... to Specialist Crowley
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Corporal Max Dobeck → Specialist Crowley
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
- **Web:** zone: Foreas / Valverde / Descent — Prerequisite for 'Seismic Situation' (given by Specialist Crowley at Antaeus Hollow); that page says to return to the tunnels where 'Take it or Leave it' was picked up. Sources: [Seismic Situation - TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation)

- **Chain** (explicit prerequisite links): Take it or Leave it chain (5 missions), step 1
  - Leads to: Seismic Situation (id 1488) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Seismic Situation (id 1550) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1471 — Eloh Down and Dirty


- **Instance mentioned:** The Refuge — the name appears in the client mission text or the TaRapedia page; not shown to happen there (ESTIMATE)
- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 280000 XP; 9400 credits; choose 1 of: Reflective Armor Boots, Hazmat Armor Boots, Stealth Armor Legs, Motor Assist Armor Boots — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 280000 XP; 9400 credits; Wellcare Reflective Armor Boots; Astra Hazmat Armor Boots; Astra Stealth Armor Legs; Vitalius Motor Assist Armor Boots — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty)
  - drops / mission items: And me and my boys are going to find out the secret, you better believe it! It's all down to the science - that same 'science' that your little Logos powers come from — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty)
  - location: NPC Commander Merrick: Descent, Merrick's Quarters, /loc 382, 389, 277 — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Commander_Merrick)
  - location: Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
- **Client:** Kill the Bane in and around the city of Mal Dys until you find 20 of their genetic marker encodings. Bring the batch back to Commander Merrick inside Mal Dys.
  - objectives (client): Collect Genetic Marker Encodings from soldiers in Mal Dys
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Commander Merrick
  - reward: 280000 XP; 9400 credits; choose 1 of: Reflective Armor Boots, Hazmat Armor Boots, Stealth Armor Legs, Motor Assist Armor Boots
  - prerequisites: Requires completed mission 1464; Package delivered to North
- **TaRapedia** [Eloh Down and Dirty](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty) [stub]: giver: Commander Merrick; at: Descent; zone: Descent; follow-up: Betrayal of Fortuna; XP: 280000; credits: 9400; items: Wellcare Reflective Armor Boots; Astra Hazmat Armor Boots; Astra Stealth Armor Legs; Vitalius Motor Assist Armor Boots; reward from: Commander Merrick
  - overview: Kill the Bane in and around the city of Mal Dys until you find 20 of their genetic marker encodings. Bring the batch back to Commander Merrick inside Mal Dys.
  - objectives: • Collect Genetic Marker Encodings from soldiers in Mal Dys
- **TaRapedia mission list** [Merrick's Quarters mission list](https://tabularasa.fandom.com/wiki/Merrick%27s_Quarters_mission_list): zone Descent, area Merrick's Quarters, given by Commander Merrick
- **Where (locations / coordinates):**
  - Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
- **NPCs (TaRapedia NPC pages):**
  - [Commander Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick): Descent, Merrick's Quarters, /loc 382, 389, 277 (named as giver/receiver)
- **Ellatha boss NPC** [Commander Merrick](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)
- **Drops / item sources:**
  - And me and my boys are going to find out the secret, you better believe it! It's all down to the science - that same 'science' that your little Logos powers come from — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 3
  - Requires: Special Deliveries (id 1464) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Betrayal of Fortuna (id 1466) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal_of_Fortuna), [TaRapedia](https://tabularasa.fandom.com/wiki/Eloh_Down_and_Dirty), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Into the Refuge (id 1553) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1488 — Seismic Situation


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 280000 XP; 9400 credits; choose 1 of: Graviton Armor Vest, Hazmat Armor Vest, Helmet, Motor Assist Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 280,000 XP; 9,400 credits; Lv 45 (Experimental); Lv 44 (Experimental); Lv 44 (Prototype); Lv 43 (Experimental) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Locate and collect the seismic data from Max Dobeck's original mission.
  - objectives (client): Download Seismic Data from the Upper Tier Console; Download Seismic Data from the Lower Tier Console; Download Seismic Data from the Master Console
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Specialist Crowley
  - reward: 280000 XP; 9400 credits; choose 1 of: Graviton Armor Vest, Hazmat Armor Vest, Helmet, Motor Assist Armor Helmet
  - prerequisites: Requires completed mission 1470; Reported only the note
- **TaRapedia** [Seismic Situation](https://tabularasa.fandom.com/wiki/Seismic_Situation) [stub]: giver: Specialist Crowley; at: Antaeus Hollow; zone: Descent; requires: Take it or Leave it; follow-up: Operation Wolves Den; XP: 280,000; credits: 9,400; items: Lv 45 (Experimental); Lv 44 (Experimental); Lv 44 (Prototype); Lv 43 (Experimental); reward from: Radio
  - overview: •; Locate and collect the seismic data from Max Dobeck's original mission.
  - objectives: Download Seismic Data from the Upper Tier Console: Download Seismic Data from the Lower Tier Console: Download Seismic Data from the Master Console:
  - walkthrough: Return to the area where you initially picked up Take it or Leave it. Inside the tunnels, fight your way through the hordes of Bane which are even thicker than usual and ascend the spiral ramp. Up here you will find three consoles very near one another - each of which must be used once the area has been cleared. As soon as all consoles have been used, you will get a radio call to complete the mission to be immediately followed by Operation Wolves Den.

- **Chain** (explicit prerequisite links): Take it or Leave it chain (5 missions), step 2
  - Requires: Take it or Leave it (id 1470) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Operation Wolves Den (id 1489) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation)
  - Leads to: Operation Wolves Den (id 1490) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1489 — Operation Wolves Den


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 9400 credits; choose 1 of: Bio Armor Vest, Mech Armor Gloves, Stealth Armor Helmet, Graviton Armor Legs; fixed: Rifle — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 9,400 credits; Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Deliver the data to Agent Karloff. He's hiding near the drill base in the bottom of the pit.
  - objectives (client): Deliver the seismic data to Agent Karloff
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent))
  - reward: 130000 XP; 9400 credits; choose 1 of: Bio Armor Vest, Mech Armor Gloves, Stealth Armor Helmet, Graviton Armor Legs; fixed: Rifle
  - prerequisites: Requires completed mission 1550; Returned the armor
- **TaRapedia** [Operation Wolves Den](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den) [stub]: giver: Radio; at: Descent; zone: Descent; requires: Seismic Situation; follow-up: None; credits: 9,400; items: Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype); reward from: Agent Karloff
  - overview: •; ???
  - objectives: Deliver the seismic data to Agent Karloff:
  - walkthrough: Exit the Bane tunnels the way you came and, at the exit, head due north. You can sneak around the east wall of the nearby capture point and drop down to the laser drill. Follow whatever route around the pit and head up the northern incline. Take out the Bane roaming at the top and head due north when the incline ends. Behind a rock outcropping south of Antaeus Hollow is Agent Karloff. Map location 121, 463
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Specialist Crowley

- **Chain** (explicit prerequisite links): Take it or Leave it chain (5 missions), step 3
  - Requires: Seismic Situation (id 1488) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation)
  - Requires: Seismic Situation (id 1550) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1490 — Operation Wolves Den


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 9400 credits; choose 1 of: Bio Armor Vest, Mech Armor Gloves, Stealth Armor Helmet, Graviton Armor Legs — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 9,400 credits; Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Deliver the data to Agent Karloff. He's hiding near the drill base in the bottom of the pit.D
  - objectives (client): Deliver the seismic data to Agent Karloff
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent))
  - reward: 130000 XP; 9400 credits; choose 1 of: Bio Armor Vest, Mech Armor Gloves, Stealth Armor Helmet, Graviton Armor Legs
  - prerequisites: Requires completed mission 1488; Reported only the note
- **TaRapedia** [Operation Wolves Den](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den) [stub]: giver: Radio; at: Descent; zone: Descent; requires: Seismic Situation; follow-up: None; credits: 9,400; items: Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype); Lv 45 (Prototype); reward from: Agent Karloff
  - overview: •; ???
  - objectives: Deliver the seismic data to Agent Karloff:
  - walkthrough: Exit the Bane tunnels the way you came and, at the exit, head due north. You can sneak around the east wall of the nearby capture point and drop down to the laser drill. Follow whatever route around the pit and head up the northern incline. Take out the Bane roaming at the top and head due north when the incline ends. Behind a rock outcropping south of Antaeus Hollow is Agent Karloff. Map location 121, 463
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Specialist Crowley

- **Chain** (explicit prerequisite links): Take it or Leave it chain (5 missions), step 3
  - Requires: Seismic Situation (id 1488) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Requires: Seismic Situation (id 1550) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation)

### 1496 — Filling the Duty Roster

Client conversations 13349, 13406, 13354, 13357 and 13360 locate this mission at Fort Virgil, Descent.


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Report in for duty with the main Fort Virgil officers.
  - objectives (client): Report in to Supply Sergeant Chen — He can be found in the Armor shop at Fort Virgil.; Report in to Chief Medical Officer Reynolds — He can be found in the Hospital at Fort Virgil.; Report to Captain North — She can be found in the HQ building at Fort Virgil.; Report to Reception Officer Arvis — She can be found underground, greeting new arrivals to Fort Virgil from the wormhole.
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent))
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet

### 1502 — Power Grab


- **Instance mentioned:** Outpost Inferno — the name appears in the client mission text or the TaRapedia page; not shown to happen there (ESTIMATE)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 150000 XP; 7200 credits; choose 1 of: Bio Armor Legs, Graviton Armor Legs, Mech Armor Helmet, Stealth Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 7200 credits; Phoenix Bio Armor Legs; Teleract Graviton Armor Legs; Phoenix Mech Armor Helmet; Teleract Stealth Armor Helmet — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Power_Grab)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Scout McAllister has asked you to find and destroy three generators that the Bane have recently brought into the Outpost.
  - objectives (client): Destroy Bane Generators — Destroy three generators that the Bane are using for power.; Bane Generator (1 of 3); Bane Generator (2 of 3); Bane Generator (3 of 3)
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Scout McCallister
  - reward: 150000 XP; 7200 credits; choose 1 of: Bio Armor Legs, Graviton Armor Legs, Mech Armor Helmet, Stealth Armor Helmet
- **TaRapedia** [Power Grab](https://tabularasa.fandom.com/wiki/Power_Grab) [stub]: giver: Scout McCallister; at: Outpost Inferno; zone: Descent; credits: 7200; items: Phoenix Bio Armor Legs; Teleract Graviton Armor Legs; Phoenix Mech Armor Helmet; Teleract Stealth Armor Helmet
  - overview: Scout McAllister has asked you to find and destroy three generators that the Bane have recently brought into the Outpost.
  - objectives: • Destroy Bane Generators • Bane Generator (1 of 3) • Bane Generator (2 of 3) • Bane Generator (3 of 3)
- **TaRapedia mission list** [Outpost Inferno mission list](https://tabularasa.fandom.com/wiki/Outpost_Inferno_mission_list): zone Descent, given by Scout McCallister

### 1503 — Interception [instance]


- **Instance:** Outpost Inferno — client objective/log text: "A distress signal was intercepted from Scientist Albright who is hiding somewhere within Outpost Inferno. Locate the …"
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 150000 XP; 7200 credits; choose 1 of: Direct Repair Tool, Pulse Disperser, Rifle, Laser Torqueshell Rifle — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 150000 XP; 7200 credits; Prodigy Repair Tool Cannon; Animatics pulse Disperser; Animatics Rifle; AccuMax Laser TorqueShell Rifle — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- Zone set by hand: client log names Outpost Inferno, gamecontext 2163 adv_foreas_valverde_descent_inferno_outpost.
- **Client:** A distress signal was intercepted from Scientist Albright who is hiding somewhere within Outpost Inferno. Locate the scientist, and try to help him if you can.
  - objectives (client): Find Scientist Albright — Find Scientist Albright and help him if you can.
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Lieutenant Rogers → Scientist Luther Albright
  - reward: 150000 XP; 7200 credits; choose 1 of: Direct Repair Tool, Pulse Disperser, Rifle, Laser Torqueshell Rifle
  - prerequisites: Requires completed mission 1528
- **TaRapedia** [Interception (Descent)](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29) (zone-qualified title match): giver: Lieutenant Rogers; at: Outpost Inferno; zone: Descent; requires: Inferno at the Outpost; follow-up: Betrayal; XP: 150000; credits: 7200; items: Prodigy Repair Tool Cannon; Animatics pulse Disperser; Animatics Rifle; AccuMax Laser TorqueShell Rifle; reward from: Scientist Luthar Albright
  - overview: A distress signal was intercepted from Scientist Albright who is hiding somewhere within Outpost Inferno. Locate the scientist, and try to help him if you can.
  - objectives: • Find Scientist Albright • Find Scientist Albright and help him if you can.
  - walkthrough: Find the scientist and talk to him.

- **Chain** (explicit prerequisite links): Inferno at the Outpost chain (4 missions), step 2
  - Requires: Inferno at the Outpost (id 1528) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Betrayal (id 1504) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal), [TaRapedia](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29), this PR's World data (`mission_content_definition` / `mission_reward_*`)
- **Requires an instance mission:** Inferno at the Outpost (1528) — source: the chain links above

### 1504 — Betrayal


- **Instance mentioned:** Outpost Inferno — the name appears in the client mission text or the TaRapedia page; not shown to happen there (ESTIMATE)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20081010175404/http://tr.mmodb.com/quests/betrayal-350.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 75000 XP; 4800 credits; Class IX EMP Bomb ×3, Class IX Adrenaline Booster ×3, Class IX Concussion Grenade ×6, Class IX Fragmentation Grenade ×6 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 75000 XP; 4800 credits; 3x Class IX EMP Bomb; 3x Class IX Adrenaline Booster; 6x Class IX Concussion Grenade; 6x Class IX Fragmentation Grenade — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal)
  - reward: 4800 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB](https://web.archive.org/web/20081010175404/http://tr.mmodb.com/quests/betrayal-350.php)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
- **Client:** Albright has sent you to deliver a secret message to Major Dockery, the man in charge of Outpost Inferno. It appears that Commander Merrick betrayed the secret of Outpost Inferno to the Bane. Major Dockery needs to hear about this immediately.
  - objectives (client): Deliver Letter — Deliver Scientist Albright's classified letter to Major Dockery.
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Scientist Luther Albright → Major Dockery
  - reward: 75000 XP; 4800 credits; items: Class IX EMP Bomb ×3, Class IX Adrenaline Booster ×3, Class IX Concussion Grenade ×6, Class IX Fragmentation Grenade ×6
  - prerequisites: Requires completed mission 1503
- **TaRapedia** [Betrayal](https://tabularasa.fandom.com/wiki/Betrayal) [stub]: giver: Scientist Luther Albright; at: Outpost Inferno; zone: Descent; requires: Interception (Descent); XP: 75000; credits: 4800; items: 3x Class IX EMP Bomb; 3x Class IX Adrenaline Booster; 6x Class IX Concussion Grenade; 6x Class IX Fragmentation Grenade; reward from: Major Dockery
  - overview: Albright has sent you to deliver a secret message to Major Dockery, the man in charge of Outpost Inerno. It appears that Commander Merrick betrayed the secret of Outpost Inferno to the Bane. Major Dockery needs to hear about this immediately.
  - objectives: • Deliver Letter • Deliver Scientist Albright's letter to Major Dockery.
  - walkthrough: Deliver the letter.
- **TaRapedia mission list** [Outpost Inferno mission list](https://tabularasa.fandom.com/wiki/Outpost_Inferno_mission_list): zone Descent, given by Scientist Luther Albright
- **TR MMO DB** [Betrayal](https://web.archive.org/web/20081010175404/http://tr.mmodb.com/quests/betrayal-350.php): level: 45; starts at npc: Scientist Luther Albright; starts in zone: Descent; objectives: Deliver letter to Major Dockery; reward: 4800
  - related mob Major Dockery (not in the archived bestiary pages)
- **TR MMO DB NPC** [Major Dockery](https://web.archive.org/web/20081204102901/http://tr.mmodb.com/bestiary/major-dockery-769.php): Quest NPC, location Outpost Inferno, zone Descent (related to this quest)
- **Where (locations / coordinates):**
  - Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
- **NPCs (TaRapedia NPC pages):**
  - [Commander Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick): Descent, Merrick's Quarters, /loc 382, 389, 277 (named in client text)
- **Ellatha boss NPC** [Commander Merrick](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)

- **Chain** (explicit prerequisite links): Inferno at the Outpost chain (4 missions), step 3
  - Requires: Interception (id 1503) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Betrayal), [TaRapedia](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29), this PR's World data (`mission_content_definition` / `mission_reward_*`)
- **Requires an instance mission:** Interception (1503) — source: the chain links above

### 1505 — Tenacity


- **Instance mentioned:** Outpost Inferno — the name appears in the client mission text or the TaRapedia page; not shown to happen there (ESTIMATE)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 150000 XP; 7200 credits; choose 1 of: Laser Cannon, Incendiary Shotgun, Pulse Chaingun, Cryogenic Injector Gun — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 150000 XP; 7200 credits; Animatics Laser Cannon; Shinobi Incendiary Shotgun; ChiTech Pulse Chaingun; AccuMax Cryogenic Injector Gun — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Tenacity)
  - reward: 7200 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB quest series list](https://web.archive.org/web/20120731163711/http://tr.mmodb.com/quests/seriesname-inferno_at_the_outpost/)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Outpost Inferno has been overrun by the Bane, and Captain Kayle has asked for your help to take it back. The Outpost has a secret: it was built around an Eloh artifact. Somehow the Bane learned of its secret and attacked the Outpost yesterday. The man in charge here, Major Dockery, and his troops …
  - objectives (client): Take back the Outpost — Find the holdout near the Eloh artifact, and help Major Dockery's soldiers defeat the Bane and take back control of this area.; Report to Major Dockery — Find and report to Major Dockery.; Defeat Hunter Lord Sarbuk
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Captain Marcus Kayle → Major Dockery
  - reward: 150000 XP; 7200 credits; choose 1 of: Laser Cannon, Incendiary Shotgun, Pulse Chaingun, Cryogenic Injector Gun
  - prerequisites: Requires completed mission 1528
- **TaRapedia** [Tenacity](https://tabularasa.fandom.com/wiki/Tenacity) [stub]: giver: Captain Marcus Kayle; at: Outpost Inferno; zone: Descent; requires: Inferno at the Outpost; XP: 150000; credits: 7200; items: Animatics Laser Cannon; Shinobi Incendiary Shotgun; ChiTech Pulse Chaingun; AccuMax Cryogenic Injector Gun
  - overview: Outpost Inferno has been overrun by the Bane, and Captain Kayle has asked for your help to take it back. The Outpost has a secret: it was built around an Eloh artifact. Somehow the Bane learned of its secret and attacked the Outpost yesterday. The man in charge here, Major Dockery, and his troops …
  - objectives: • Take back the Outpost • Report to Major Dockery • Defeat Hunter Lord Sarbuk
- **TaRapedia mission list** [Outpost Inferno mission list](https://tabularasa.fandom.com/wiki/Outpost_Inferno_mission_list): zone Descent, given by Captain Marcus Kayle
- **TR MMO DB quest series** [Inferno At The Outpost](https://web.archive.org/web/20120731163711/http://tr.mmodb.com/quests/seriesname-inferno_at_the_outpost/): Inferno At The Outpost (level 45, reward 4800) → Tenacity (level 45, reward 7200) (series order as listed on the page; reward unit not stated)
- **TR MMO DB NPC** [Captain Marcus Kayle](https://web.archive.org/web/20081121082559/http://tr.mmodb.com/bestiary/captain-marcus-kayle-765.php): Quest NPC, location Outpost Inferno, zone Descent (starts this quest)

- **Chain** (explicit prerequisite links): Inferno at the Outpost chain (4 missions), step 2
  - Requires: Inferno at the Outpost (id 1528) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Inferno_at_the_Outpost), [TaRapedia](https://tabularasa.fandom.com/wiki/Tenacity), this PR's World data (`mission_content_definition` / `mission_reward_*`)
- **TR MMO DB quest series:** "Inferno At The Outpost", row 2 of 2 ([list](https://web.archive.org/web/20120731163711/http://tr.mmodb.com/quests/seriesname-inferno_at_the_outpost/)). The row order is an ESTIMATE of the play order. The list does not say which mission unlocks which.
- **Requires an instance mission:** Inferno at the Outpost (1528) — source: the chain links above

### 1528 — Inferno at the Outpost [instance]


- **Instance:** Outpost Inferno — client objective/log text: "Report to Captain Kayle inside Outpost Inferno."
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20081202022828/http://tr.mmodb.com/quests/inferno-at-the-outpost-348.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 75000 XP; 4800 credits; Class IX Advanced Med Pack ×2, Class IX Power Charger ×2, Class IX Cryogenic Grenade ×4, Class IX Incendiary Grenade ×4 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 75000 XP; 4800 credits; Class IX Advanced Med Pack; Class IX Power Charger; Class IX Cryogenic Grenade; Class IX Incendiary Grenade — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Inferno_at_the_Outpost)
  - reward: 4800 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB](https://web.archive.org/web/20081202022828/http://tr.mmodb.com/quests/inferno-at-the-outpost-348.php)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Find the entrance to Outpost Inferno, and report to Captain Kayle inside. His team was sent to investigate a possible attack after Corporal Richardson lost radio contact with the Outpost. Kayle reported to the Corporal that he requires your assistance.
  - objectives (client): Locate Outpost Inferno — Find the entrance to Outpost Inferno.; Report to Captain Kayle — Report to Captain Kayle inside Outpost Inferno.
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Corporal Richardson → Captain Marcus Kayle
  - reward: 75000 XP; 4800 credits; items: Class IX Advanced Med Pack ×2, Class IX Power Charger ×2, Class IX Cryogenic Grenade ×4, Class IX Incendiary Grenade ×4
- **TaRapedia** [Inferno at the Outpost](https://tabularasa.fandom.com/wiki/Inferno_at_the_Outpost) [stub]: giver: Corporal Richardson; at: Descent; zone: Descent; follow-up: Tenacity; XP: 75000; credits: 4800; items: Class IX Advanced Med Pack; Class IX Power Charger; Class IX Cryogenic Grenade; Class IX Incendiary Grenade; reward from: Captain Kayle
  - overview: Find the entrance to Outpost Inferno, and report to Captain Kayle inside. His team was sent to investigate a possible attack after Corporal Richardson lost radio contact with the Oupost. Kayle reported to the Corporal that he requires your assistance.
  - objectives: • Locate Outpost Inferno • Report to Captain Kayle
- **TaRapedia mission list** [Outpost Inferno mission list](https://tabularasa.fandom.com/wiki/Outpost_Inferno_mission_list): zone Descent, given by Corporal Richardson
- **TR MMO DB** [Inferno At The Outpost](https://web.archive.org/web/20081202022828/http://tr.mmodb.com/quests/inferno-at-the-outpost-348.php): level: 45; starts at npc: Corporal Richardson; starts in zone: Descent; objectives: Locate Outpost Inferno, Speak to Captain Marcus Kayle; reward: 4800; series: Inferno At The Outpost
  - related mob Captain Marcus Kayle (not in the archived bestiary pages)
- **TR MMO DB quest series** [Inferno At The Outpost](https://web.archive.org/web/20120731163711/http://tr.mmodb.com/quests/seriesname-inferno_at_the_outpost/): Inferno At The Outpost (level 45, reward 4800) → Tenacity (level 45, reward 7200) (series order as listed on the page; reward unit not stated)
- **TR MMO DB NPC** [Captain Marcus Kayle](https://web.archive.org/web/20081121082559/http://tr.mmodb.com/bestiary/captain-marcus-kayle-765.php): Quest NPC, location Outpost Inferno, zone Descent (related to this quest)

- **Chain** (explicit prerequisite links): Inferno at the Outpost chain (4 missions), step 1
  - Leads to: Interception (id 1503) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Interception_%28Descent%29), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Tenacity (id 1505) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Inferno_at_the_Outpost), [TaRapedia](https://tabularasa.fandom.com/wiki/Tenacity), this PR's World data (`mission_content_definition` / `mission_reward_*`)
- **TR MMO DB quest series:** "Inferno At The Outpost", row 1 of 2 ([list](https://web.archive.org/web/20120731163711/http://tr.mmodb.com/quests/seriesname-inferno_at_the_outpost/)). The row order is an ESTIMATE of the play order. The list does not say which mission unlocks which.

### 1539 — Mox-a-million


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 6900 credits; choose 1 of: Cryogenic Net Gun, Incendiary Leech Gun, Pulse Grenade Launcher, Pulse Rifle — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Put 10 Bane-alteredMox out of their misery - they can be found all over Descent with the Bane troops. Take time to locate and eliminate the Mox known as Maximillian.
  - objectives (client): Eliminate Maximillian; Eliminate Bane Altered Mox
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Science Officer Burr
  - reward: 130000 XP; 6900 credits; choose 1 of: Cryogenic Net Gun, Incendiary Leech Gun, Pulse Grenade Launcher, Pulse Rifle
- **Web:** zone: Foreas / Valverde / Descent (Antaeus Hollow); giver: Science Officer Burr — Listed as 'Moxamillion' under Science Officer Burr in the Antaeus Hollow mission list. Sources: [Antaeus Hollow mission list - TaRapedia](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list)
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Science Officer Burr

### 1542 — Treebacteria


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Collect samples from 10 Bane Treebacks, then intercept Science Officer Lerch and collect the control sample. Report back to Science Officer Burr with all the samples.
  - objectives (client): Collect Bacteria Samples from the Bane Treebacks; Collect the 'control' sample from Science Officer Lerch; Collect the 'control' sample from Science Officer Lerch
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Science Officer Burr
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
- **Web:** zone: Foreas / Valverde / Descent (Antaeus Hollow); giver: Science Officer Burr — Listed under Science Officer Burr at Antaeus Hollow. Sources: [Antaeus Hollow mission list - TaRapedia](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list)
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Science Officer Burr

### 1550 — Seismic Situation


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 280000 XP; 9400 credits; choose 1 of: Graviton Armor Vest, Hazmat Armor Vest, Helmet, Motor Assist Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 280,000 XP; 9,400 credits; Lv 45 (Experimental); Lv 44 (Experimental); Lv 44 (Prototype); Lv 43 (Experimental) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Locate and collect the seismic data from Max Dobeck's original mission.
  - objectives (client): Download Seismic Data from the Upper Tier Console; Download Seismic Data from the Lower Tier Console; Download Seismic Data from the Master Console
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Specialist Crowley
  - reward: 280000 XP; 9400 credits; choose 1 of: Graviton Armor Vest, Hazmat Armor Vest, Helmet, Motor Assist Armor Helmet
  - prerequisites: Requires completed mission 1470; Returned the armor
- **TaRapedia** [Seismic Situation](https://tabularasa.fandom.com/wiki/Seismic_Situation) [stub]: giver: Specialist Crowley; at: Antaeus Hollow; zone: Descent; requires: Take it or Leave it; follow-up: Operation Wolves Den; XP: 280,000; credits: 9,400; items: Lv 45 (Experimental); Lv 44 (Experimental); Lv 44 (Prototype); Lv 43 (Experimental); reward from: Radio
  - overview: •; Locate and collect the seismic data from Max Dobeck's original mission.
  - objectives: Download Seismic Data from the Upper Tier Console: Download Seismic Data from the Lower Tier Console: Download Seismic Data from the Master Console:
  - walkthrough: Return to the area where you initially picked up Take it or Leave it. Inside the tunnels, fight your way through the hordes of Bane which are even thicker than usual and ascend the spiral ramp. Up here you will find three consoles very near one another - each of which must be used once the area has been cleared. As soon as all consoles have been used, you will get a radio call to complete the mission to be immediately followed by Operation Wolves Den.

- **Chain** (explicit prerequisite links): Take it or Leave it chain (5 missions), step 2
  - Requires: Take it or Leave it (id 1470) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Operation Wolves Den (id 1489) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Operation Wolves Den (id 1490) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Operation_Wolves_Den), [TaRapedia](https://tabularasa.fandom.com/wiki/Seismic_Situation)

### 1552 — Race to the Finish [instance]


- **Instance:** The Refuge — NPC Lt. Hatch (named as giver/receiver) is in The Refuge — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Lt._Hatch)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 9600 credits; choose 1 of: Weapon Module: Steal Power [5], Weapon Module: Crit Hit Bonus [5], Weapon Module: Steal Adrenaline [5], Armor Module: Health Regen Bonus [5] — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 9,600 credits; Recipe: Steal Power; Recipe: Crit Hit Increase; Recipe: Steal Adrenaline; Recipe: Regen Health Bonus — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Race_to_the_Finish)
  - reward: 9600 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB quest series list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Lt. Hatch: The Refuge, Contact — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Lt._Hatch)
- **Client:** Proceed to the hidden refuge with Lt. Hatch.
  - objectives (client): Proceed to the hidden refuge before the drill reactivates.
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Lt. Hatch → Ezekiel
  - reward: 9600 credits; choose 1 of: Weapon Module: Steal Power [5], Weapon Module: Crit Hit Bonus [5], Weapon Module: Steal Adrenaline [5], Armor Module: Health Regen Bonus [5]
- **TaRapedia** [Race to the Finish](https://tabularasa.fandom.com/wiki/Race_to_the_Finish) [stub]: giver: Lt. Hatch; at: The Refuge; zone: The Refuge; requires: Into the Refuge; follow-up: Choosing Sides; XP: None; credits: 9,600; items: Recipe: Steal Power; Recipe: Crit Hit Increase; Recipe: Steal Adrenaline; Recipe: Regen Health Bonus; reward from: Ezekiel
  - overview: Proceed to the hidden refuge with Lt. Hatch.
  - objectives: • Proceed to the hidden refuge before the drill reactivates. • Time remaining: 30:00
- **TaRapedia mission list** [The Refuge mission list](https://tabularasa.fandom.com/wiki/The_Refuge_mission_list): zone Descent, given by Lt. Hatch
- **TR MMO DB quest series** [Into The Refuge](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/): Choosing Sides (level 45, reward 4800) → Holding Point (level 45, reward 9600) → Into the Refuge (level 45, reward 4700) → Race to the Finish (level 45, reward 9600) (series order as listed on the page; reward unit not stated)
- **PlanetTR** [planettr.com:80/forums/archive/index.php/t-1365.html](https://web.archive.org/web/20071209022816/http://planettr.com:80/forums/archive/index.php/t-1365.html): “* Refuge - Holding Point: Fixed typo in mission. / * Refuge – Race to the Finish: Fixed typo in mission. / * Bane Conscription Facility: Fixed typo in Lt. Humphries greeting text.”
- **PlayTR EU** [eu.playtr.com/en/news_article/d133_on_pts](https://web.archive.org/web/20090106022538/http://eu.playtr.com/en/news_article/d133_on_pts): “Known Issues / Mission: Decent: Refuge: Race to the Finish: Timer does not sync for all party members. / Mission: Open Says Me: Abyss: Ruins of Tampeii: Restarting the mission after failing will result in Danaher giving you the “Mission Completed” text and reward after you restart.”
- **PlayTR EU** [eu.playtr.com/en/news_article/deployment_11_patchnotes_known_issues](https://web.archive.org/web/20081120082001/http://eu.playtr.com/en/news_article/deployment_11_patchnotes_known_issues): “morph: Switching directions while initiating certain abilities (while polymorphed) may cause avatars to be rooted in place. / Decent: Refuge: Mission: Race to the Finish: Timer does not sync for all party members. / Mission: Caves of Donn: Too Quiet: When one player in a squad enters the instance and accepts “Too Quiet” before the other members enter the instance, they will be unable to acquire or share it.”
- **RGTR official site** [www.rgtr.com/news/patch_notes/d9_live.html](https://web.archive.org/web/20081115092839/http://www.rgtr.com/news/patch_notes/d9_live.html): “help the AWOLs completes the Other Side of the Coin mission, and fails the Stray Cats mission. This should be the opposite. / Decent: Refuge: Mission: Race to the Finish: Timer does not sync for all party members / Once a clan leader has been inactive for 21 days, the clan leadership will be transferred to the longest standing officer in the clan. The Leader is demoted to officer. Once the new clan leader has been inactive for 21 days, the clan …”
- **RGTR official site** [www.rgtr.com:80/news/patch_notes/deployment_116_8152008.html](https://web.archive.org/web/20080828140209/http://www.rgtr.com:80/news/patch_notes/deployment_116_8152008.html): “ymorph: Switching directions while initiating certain abilities (while polymorphed) may cause avatars to be rooted in place. Decent: Refuge: Mission: Race to the Finish: Timer does not sync for all party members. Mission: Caves of Donn: Too Quiet: When one player in a squad enters the instance and accepts "Too Quiet" before the other members enter the instance, they will be unable to acquire or share it. Mission: Crater Lake Research Facility: …”
- **NPCs (TaRapedia NPC pages):**
  - [Lt. Hatch](https://tabularasa.fandom.com/wiki/Lt._Hatch): The Refuge, Contact (named as giver/receiver)
  - [Ezekiel](https://tabularasa.fandom.com/wiki/Ezekiel): The Refuge, Contact (named as giver/receiver)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 5
  - Requires: Into the Refuge (id 1553) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge), [TaRapedia](https://tabularasa.fandom.com/wiki/Race_to_the_Finish)
  - Requires: Into the Refuge (id 1558) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge), [TaRapedia](https://tabularasa.fandom.com/wiki/Race_to_the_Finish)
  - Leads to: Choosing Sides (id 1554) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Choosing_Sides), [TaRapedia](https://tabularasa.fandom.com/wiki/Race_to_the_Finish), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Holding Point (id 1556) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Holding_Point)
- **TR MMO DB quest series:** "Into The Refuge", row 4 of 4 ([list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)). The row order is an ESTIMATE of the play order. The list does not say which mission unlocks which.
- **Requires an instance mission:** Into the Refuge (1553), Into the Refuge (1558) — source: the chain links above

### 1553 — Into the Refuge [instance]


- **Instance:** The Refuge — NPC Lt. Hatch (named as giver/receiver) is in The Refuge — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Lt._Hatch)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 75000 XP; 4700 credits; Class IX EMP Bomb ×2, Class IX Armor Charger ×2, Class IX Cryogenic Grenade ×4, Class IX Incendiary Grenade ×4 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 4700 credits; Class IX EMP Bomb; Class IX Armor Charger; Class IX Cryogenic Grenade; Class IX Incendiary Grenade — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge)
  - reward: 4700 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB](https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Fortuna Corman: Descent, Block AA-23, /loc 545, 418, 164 — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Fortuna_Corman)
- **Client:** Jump down into the Refuge.
  - objectives (client): Gain Control of the Phi Resonators at the 4 Control Point Then Enter the Refuge
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Commander Merrick → Lt. Hatch
  - reward: 75000 XP; 4700 credits; items: Class IX EMP Bomb ×2, Class IX Armor Charger ×2, Class IX Cryogenic Grenade ×4, Class IX Incendiary Grenade ×4
  - prerequisites: Requires completed mission 1471; Special Deliveries route
- **TaRapedia** [Into the Refuge](https://tabularasa.fandom.com/wiki/Into_the_Refuge) [stub]: giver: Fortuna Corman; at: Descent; zone: Descent; requires: Fortuna Smiles; follow-up: Race to the Finish; credits: 4700; items: Class IX EMP Bomb; Class IX Armor Charger; Class IX Cryogenic Grenade; Class IX Incendiary Grenade; reward from: Lt. Hatch
  - overview: ???
  - objectives: • Gain Control of the Phi Resonators at the 4 Control Points then enter the Refuge.
- **TaRapedia mission list** [Block AA-23 mission list](https://tabularasa.fandom.com/wiki/Block_AA-23_mission_list): zone Descent, area Block AA-23, given by Fortuna Corman
- **TaRapedia mission list** [Merrick's Quarters mission list](https://tabularasa.fandom.com/wiki/Merrick%27s_Quarters_mission_list): zone Descent, area Merrick's Quarters, given by Commander Merrick
- **TaRapedia mission list** [The Refuge mission list](https://tabularasa.fandom.com/wiki/The_Refuge_mission_list): zone Descent, given by Commander Merrick
- **TR MMO DB** [Into the Refuge](https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php): level: 45; starts at npc: Commander Merrick; starts in zone: Descent; objectives: Speak with Lt. Hatch in the Refuge; reward: 4700; series: Into the Refuge
  - related mob Lt. Hatch (not in the archived bestiary pages)
- **TR MMO DB quest series** [Into The Refuge](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/): Choosing Sides (level 45, reward 4800) → Holding Point (level 45, reward 9600) → Into the Refuge (level 45, reward 4700) → Race to the Finish (level 45, reward 9600) (series order as listed on the page; reward unit not stated)
- **NPCs (TaRapedia NPC pages):**
  - [Fortuna Corman](https://tabularasa.fandom.com/wiki/Fortuna_Corman): Descent, Block AA-23, /loc 545, 418, 164 (named as giver/receiver)
  - [Lt. Hatch](https://tabularasa.fandom.com/wiki/Lt._Hatch): The Refuge, Contact (named as giver/receiver)
  - [Commander Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick): Descent, Merrick's Quarters, /loc 382, 389, 277 (named as giver/receiver)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 4
  - Requires: Fortuna Smiles (id 1465) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge)
  - Requires: Eloh Down and Dirty (id 1471) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Race to the Finish (id 1552) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge), [TaRapedia](https://tabularasa.fandom.com/wiki/Race_to_the_Finish)
- **TR MMO DB quest series:** "Into The Refuge", row 3 of 4 ([list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)). The row order is an ESTIMATE of the play order. The list does not say which mission unlocks which.

### 1554 — Choosing Sides [instance]


- **Instance:** The Refuge — NPC Ezekiel (named as giver/receiver) is in The Refuge — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Ezekiel)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20081121021709/http://tr.mmodb.com/quests/choosing-sides-354.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 75000 XP; 4800 credits; Class IX Fragmentation Grenade ×3, Class IX EMP Bomb, Class IX Cryogenic Grenade ×3, Class IX Standard Med Pack ×3 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 75,000 XP; 4,800 credits; Class IX Fragmentation Grenade x3; Class IX EMP Bomb; Class IX Cryogenic Grenade x3; Class IX Standard Med Pack x3 — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Choosing_Sides)
  - reward: 4800 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB](https://web.archive.org/web/20081121021709/http://tr.mmodb.com/quests/choosing-sides-354.php)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Ezekiel: The Refuge, Contact — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Ezekiel)
- **Client:** Head to Howling Maw and present the Eloh genetic material to Col. Sherk or Cmdr Welling.
  - objectives (client): Return Eloh Gene Data to Col. Sherk; Return Eloh Gene Data to Cmdr. Welling; Hidden - Talk to Someone
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Ezekiel
  - reward: 75000 XP; 4800 credits; items: Class IX Fragmentation Grenade ×3, Class IX EMP Bomb, Class IX Cryogenic Grenade ×3, Class IX Standard Med Pack ×3
  - prerequisites: Requires completed mission 1552
- **TaRapedia** [Choosing Sides](https://tabularasa.fandom.com/wiki/Choosing_Sides) [stub]: giver: Ezekiel; at: The Refuge; zone: The Refuge; requires: Race to the Finish; follow-up: Absence of Faith; Mountain Spring Toxins; No Options Left; XP: 75,000; credits: 4,800; items: Class IX Fragmentation Grenade x3; Class IX EMP Bomb; Class IX Cryogenic Grenade x3; Class IX Standard Med Pack x3; reward from: Colonel Sherk OR; Field Commander Welling
  - overview: • Head to Howling Maw and present the Eloh genetic material to Col. Sherk or Cmdr Welling.
  - objectives: • Return Eloh Gene Data to Col. Sherk • Return Eloh Gene Data to Cmdr Welling
  - walkthrough: In practice, the mission is simple: Bring the mission item to Howling Maw to either: Colonel Sherk in Gangus Outpost OR Field Commander Welling in Gangus Forward Base
- **TaRapedia mission list** [The Refuge mission list](https://tabularasa.fandom.com/wiki/The_Refuge_mission_list): zone Descent, given by Ezekiel
- **TR MMO DB** [Choosing Sides](https://web.archive.org/web/20081121021709/http://tr.mmodb.com/quests/choosing-sides-354.php): level: 45; starts at npc: Ezekial; starts in zone: The Refuge; objectives: Return Game Data to Cmdr Weling or Colonel Sherk in Howling Maw; description: NOTE: You can turn it in to either the Colonel or the Commander, it is a branching choice.; reward: 4800; series: Into the Refuge
  - related mob Cmdr Welling (not in the archived bestiary pages)
- **TR MMO DB quest series** [Into The Refuge](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/): Choosing Sides (level 45, reward 4800) → Holding Point (level 45, reward 9600) → Into the Refuge (level 45, reward 4700) → Race to the Finish (level 45, reward 9600) (series order as listed on the page; reward unit not stated)
- **PlanetTR** [planettr.com:80/forums/archive/index.php/t-1365.html](https://web.archive.org/web/20071209022816/http://planettr.com:80/forums/archive/index.php/t-1365.html): “* Fluxite Mines - Capturing Supply Lines: Fixed typo in mission. / * Refuge - Choosing Sides: Fixed typo in mission. / * Refuge - Holding Point: Fixed typo in mission.”
- **NPCs (TaRapedia NPC pages):**
  - [Ezekiel](https://tabularasa.fandom.com/wiki/Ezekiel): The Refuge, Contact (named as giver/receiver)
  - [Colonel Sherk](https://tabularasa.fandom.com/wiki/Colonel_Sherk): Howling Maw, Gangus Outpost (named as giver/receiver)
  - [Field Commander Welling](https://tabularasa.fandom.com/wiki/Field_Commander_Welling): Howling Maw, Gangus Forward Base, /loc -1124.4, 236.9, -671.4 (named as giver/receiver)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 6
  - Requires: Race to the Finish (id 1552) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Choosing_Sides), [TaRapedia](https://tabularasa.fandom.com/wiki/Race_to_the_Finish), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Absence of Faith (id 1781) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Absence_of_Faith), [TaRapedia](https://tabularasa.fandom.com/wiki/Choosing_Sides)
  - Leads to: No Options Left (id 1784) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Choosing_Sides), [TaRapedia](https://tabularasa.fandom.com/wiki/No_Options_Left)
  - Leads to: Mountain Spring Toxins (id 1783) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Choosing_Sides)
  - Leads to: Mountain Spring Toxins (id 1979) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Choosing_Sides)
- **TR MMO DB quest series:** "Into The Refuge", row 1 of 4 ([list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)). The row order is an ESTIMATE of the play order. The list does not say which mission unlocks which.
- **Requires an instance mission:** Race to the Finish (1552) — source: the chain links above

### 1556 — Holding Point [instance]


- **Instance:** The Refuge — NPC Lt. Hatch (named as giver/receiver) is in The Refuge — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Lt._Hatch)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 280000 XP; 9600 credits; choose 1 of: Laser Torqueshell Rifle, Sonic Grenade Launcher, Leech Gun, Laser Chaingun — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 9,600 credits; lvl 48 ChiTech Laser Torqueshell Rifle (Prototype); lvl 45 ChiTech Sonic RPG Launcher (Prototype); lvl 44 Vitalius Leech Gun (Prototype); lvl 48 Vextronics Laser Chaingun (Prototype) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Holding_Point)
  - reward: 9600 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB quest series list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Lt. Hatch: The Refuge, Contact — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Lt._Hatch)
- **Client:** Find a way to block off the Bane entrances to the refuge.
  - objectives (client): Gather Bane Materials From Bane Tunnel Crates for Lt. Hatch's Explosive Devices; Place Detonators at Each of the Six Bane Insertion Points; Return Materials to Lt. Hatch; Take Cover!
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Lt. Hatch
  - reward: 280000 XP; 9600 credits; choose 1 of: Laser Torqueshell Rifle, Sonic Grenade Launcher, Leech Gun, Laser Chaingun
- **TaRapedia** [Holding Point](https://tabularasa.fandom.com/wiki/Holding_Point) [stub]: giver: Lt. Hatch; at: The Refuge; zone: The Refuge; requires: Race to the Finish; follow-up: None; credits: 9,600; items: lvl 48 ChiTech Laser Torqueshell Rifle (Prototype); lvl 45 ChiTech Sonic RPG Launcher (Prototype); lvl 44 Vitalius Leech Gun (Prototype); lvl 48 Vextronics Laser Chaingun (Prototype)
  - overview: Proceed to the hidden refuge with Lt. Hatch.
  - objectives: • Gather Bane Materials From Bane Tunnel Crates for Lt. Hatch's Explosive Devices • Bane Materials () Gathered x 6 • Return Materials to Lt. Hatch • Place Detonators at Each of the Six Bane Insertion Points • Detonators Placed x 6 • Take cover
  - walkthrough: You'll have to deal with continuously spawning waves of Bane while you complete this mission. Inside each of the surrounding tunnels should be a bane container. Loot each of these containers for the Bane Supply Parts and then talk to Lt. Hatch again. Now place the detonators, also at each of the six entrances, and watch the explosions. The mission should now be complete, so return to the contact at the entrance of the instance.
- **TaRapedia mission list** [The Refuge mission list](https://tabularasa.fandom.com/wiki/The_Refuge_mission_list): zone Descent, given by Lt. Hatch
- **TR MMO DB quest series** [Into The Refuge](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/): Choosing Sides (level 45, reward 4800) → Holding Point (level 45, reward 9600) → Into the Refuge (level 45, reward 4700) → Race to the Finish (level 45, reward 9600) (series order as listed on the page; reward unit not stated)
- **PlanetTR** [planettr.com:80/forums/archive/index.php/t-1365.html](https://web.archive.org/web/20071209022816/http://planettr.com:80/forums/archive/index.php/t-1365.html): “* Fluxite Mines - Capturing Supply Lines: Fixed typo in mission. / * Refuge - Choosing Sides: Fixed typo in mission. / * Refuge - Holding Point: Fixed typo in mission. / * Refuge – Race to the Finish: Fixed typo in mission. / * Bane Conscription Facility: Fixed typo in Lt. Humphries greeting text.”
- **PlayTR EU** [eu.rgtr.com:80/en/news_article/patchnotes_and_known_issues_23rd_octobe …](https://web.archive.org/web/20071219124331/http://eu.rgtr.com:80/en/news_article/patchnotes_and_known_issues_23rd_october_2007): “air and do 5 – 6k worth of damage to anyone that dares get too close. Best to take them out before they take you out. / • While in the Refuge mission “Holding Point” you are no longer able to take cover, then leave cover and get stuck behind the cave-ins. / • Issue that prevented completion of Refuge mission “Holding Point” has been thrown out like yesterday’s garbage. Systems are go for completing this mission.”
- **NPCs (TaRapedia NPC pages):**
  - [Lt. Hatch](https://tabularasa.fandom.com/wiki/Lt._Hatch): The Refuge, Contact (named as giver/receiver)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 6
  - Requires: Race to the Finish (id 1552) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Holding_Point)
- **TR MMO DB quest series:** "Into The Refuge", row 2 of 4 ([list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)). The row order is an ESTIMATE of the play order. The list does not say which mission unlocks which.
- **Requires an instance mission:** Race to the Finish (1552) — source: the chain links above

### 1557 — Pretty Distraction


- **Instance mentioned:** The Refuge — the name appears in the client mission text or the TaRapedia page; not shown to happen there (ESTIMATE)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 4800 credits; choose 1 of: Weapon Module: Debuff Sonic Resist [5], Armor Module: Health Regen Bonus [5], Weapon Module: Steal Health [5], Weapon Module: Armor Piercing [5] — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 4,800 credits; lvl 45 Recipe: Debuff to Sonic Resist; lvl 45 Recipe: Regen Health Bonus; lvl 45 Recipe: Steal Health; lvl 45 Recipe: Armor Piercing — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Pretty_Distraction)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Gain access to a hidden room.
  - objectives (client): Head to hidden room
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Holographic Eloh
  - reward: 4800 credits; choose 1 of: Weapon Module: Debuff Sonic Resist [5], Armor Module: Health Regen Bonus [5], Weapon Module: Steal Health [5], Weapon Module: Armor Piercing [5]
- **TaRapedia** [Pretty Distraction](https://tabularasa.fandom.com/wiki/Pretty_Distraction): giver: Eloh Hologram; at: The Refuge; zone: The Refuge; requires: None; follow-up: None; XP: None; credits: 4,800; items: lvl 45 Recipe: Debuff to Sonic Resist; lvl 45 Recipe: Regen Health Bonus; lvl 45 Recipe: Steal Health; lvl 45 Recipe: Armor Piercing
  - overview: Gain access to a hidden room.
  - objectives: • Head to hidden room
  - walkthrough: Head back the way you came and hug the right wall. It should open up to another passage and an Eloh door. Inside are two reliquaries. Simply open one or both and return to the hologram. If you feel you don't have time time, you can return to this quest later.
- **PlayTR EU** [eu.rgtr.com:80/en/news_article/patchnotes_and_known_issues_23rd_octobe …](https://web.archive.org/web/20071219124331/http://eu.rgtr.com:80/en/news_article/patchnotes_and_known_issues_23rd_october_2007): “ps in the Eloh hallways. Being a higher level instance, it is still difficult and the spawns keep going until you find a way to stop them. / • Refuge – Pretty Distraction: Category in mission log no longer appears as “unknown.” / • Added additional 1 liner for Bootcamp mission that explains UI mode.”
- **RGTR official site** [www.rgtr.com/news/patch_notes/patch_notes_and_known_issues_1_1.html](https://web.archive.org/web/20081117130557/http://www.rgtr.com/news/patch_notes/patch_notes_and_known_issues_1_1.html): “in the Eloh. hallways. Being a higher level instance, it is still difficult and the spawns keep going until you find a way to stop them. / • Refuge – Pretty Distraction: Category in mission log no longer appears as “unknown.” / • Added additional 1 liner for Bootcamp mission that explains UI mode.”

### 1558 — Into the Refuge [instance]


- **Instance:** The Refuge — NPC Lt. Hatch (named as giver/receiver) is in The Refuge — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Lt._Hatch)
- **Rebuild summary:**
  - level: 45 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 45 — source: [TR MMO DB](https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 75000 XP; 4700 credits; Class IX EMP Bomb ×2, Class IX Armor Charger ×2, Class IX Cryogenic Grenade ×4, Class IX Incendiary Grenade ×4 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 4700 credits; Class IX EMP Bomb; Class IX Armor Charger; Class IX Cryogenic Grenade; Class IX Incendiary Grenade — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge)
  - reward: 4700 (the page gives no unit; probably credits — ESTIMATE) — source: [TR MMO DB](https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Fortuna Corman: Descent, Block AA-23, /loc 545, 418, 164 — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Fortuna_Corman)
- **Client:** Jump down into the Refuge.
  - objectives (client): Gain Control of the Phi Resonators at the 4 Control Point Then Enter the Refuge
- **This PR:** revision `descent_1_16_5`, level 45, solo, category 10000050 (Battlefield (Descent)), giver Fortuna Corman → Lt. Hatch
  - reward: 75000 XP; 4700 credits; items: Class IX EMP Bomb ×2, Class IX Armor Charger ×2, Class IX Cryogenic Grenade ×4, Class IX Incendiary Grenade ×4
  - prerequisites: Requires completed mission 1465; Special Deliveries route
- **TaRapedia** [Into the Refuge](https://tabularasa.fandom.com/wiki/Into_the_Refuge) [stub]: giver: Fortuna Corman; at: Descent; zone: Descent; requires: Fortuna Smiles; follow-up: Race to the Finish; credits: 4700; items: Class IX EMP Bomb; Class IX Armor Charger; Class IX Cryogenic Grenade; Class IX Incendiary Grenade; reward from: Lt. Hatch
  - overview: ???
  - objectives: • Gain Control of the Phi Resonators at the 4 Control Points then enter the Refuge.
- **TaRapedia mission list** [Block AA-23 mission list](https://tabularasa.fandom.com/wiki/Block_AA-23_mission_list): zone Descent, area Block AA-23, given by Fortuna Corman
- **TaRapedia mission list** [Merrick's Quarters mission list](https://tabularasa.fandom.com/wiki/Merrick%27s_Quarters_mission_list): zone Descent, area Merrick's Quarters, given by Commander Merrick
- **TaRapedia mission list** [The Refuge mission list](https://tabularasa.fandom.com/wiki/The_Refuge_mission_list): zone Descent, given by Commander Merrick
- **TR MMO DB** [Into the Refuge](https://web.archive.org/web/20081202023159/http://tr.mmodb.com/quests/into-the-refuge-344.php): level: 45; starts at npc: Commander Merrick; starts in zone: Descent; objectives: Speak with Lt. Hatch in the Refuge; reward: 4700; series: Into the Refuge
  - related mob Lt. Hatch (not in the archived bestiary pages)
- **TR MMO DB quest series** [Into The Refuge](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/): Choosing Sides (level 45, reward 4800) → Holding Point (level 45, reward 9600) → Into the Refuge (level 45, reward 4700) → Race to the Finish (level 45, reward 9600) (series order as listed on the page; reward unit not stated)
- **NPCs (TaRapedia NPC pages):**
  - [Fortuna Corman](https://tabularasa.fandom.com/wiki/Fortuna_Corman): Descent, Block AA-23, /loc 545, 418, 164 (named as giver/receiver)
  - [Lt. Hatch](https://tabularasa.fandom.com/wiki/Lt._Hatch): The Refuge, Contact (named as giver/receiver)
  - [Commander Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick): Descent, Merrick's Quarters, /loc 382, 389, 277 (listed under this NPC on a TaRapedia mission list)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 4
  - Requires: Fortuna Smiles (id 1465) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge), this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - Leads to: Race to the Finish (id 1552) — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Into_the_Refuge), [TaRapedia](https://tabularasa.fandom.com/wiki/Race_to_the_Finish)
- **TR MMO DB quest series:** "Into The Refuge", row 3 of 4 ([list](https://web.archive.org/web/20120731162020/http://tr.mmodb.com/quests/seriesname-into_the_refuge/)). The row order is an ESTIMATE of the play order. The list does not say which mission unlocks which.

### 1561 — Merrick and his Mercenaries


- **Rebuild summary:**
  - level: 47 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 130000 XP; 9400 credits; choose 1 of: Reflective Armor Boots, Hazmat Armor Boots, Stealth Armor Legs, Motor Assist Armor Boots — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: NPC Fortuna Corman: Descent, Block AA-23, /loc 545, 418, 164 — source: [TaRapedia NPC](https://tabularasa.fandom.com/wiki/Fortuna_Corman)
  - location: Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
- **Client:** Locate Commander Merrick in Mal Dys. Try to convince him to stop colluding with the Bane.
  - objectives (client): Eliminate Commander Merrick; Speak to Commander Merrick on Fortuna's behalf
- **This PR:** revision `descent_1_16_5`, level 47, solo, category 10000050 (Battlefield (Descent)), giver Fortuna Corman
  - reward: 130000 XP; 9400 credits; choose 1 of: Reflective Armor Boots, Hazmat Armor Boots, Stealth Armor Legs, Motor Assist Armor Boots
  - prerequisites: Requires completed mission 1465; Delivered the package to Kath; Requires level 47
- **Where (locations / coordinates):**
  - Commander Merrick, zone Descent — Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to … — source: [Ellatha boss NPC](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79)
- **NPCs (TaRapedia NPC pages):**
  - [Fortuna Corman](https://tabularasa.fandom.com/wiki/Fortuna_Corman): Descent, Block AA-23, /loc 545, 418, 164 (named as giver/receiver)
  - [Commander Merrick](https://tabularasa.fandom.com/wiki/Commander_Merrick): Descent, Merrick's Quarters, /loc 382, 389, 277 (named in client text)
- **Ellatha boss NPC** [Commander Merrick](https://www.ellatha.com/tr/bossnpcview.asp?key=Commander+Merrick&id=79): zone Descent; Storyline Bosses. To get to them easily, enter a teleporter at 650, 120, then take a quick left and enter another teleporter. Fortuna is here, to get to Merrick, go forward into another teleporter. You must be level 47 to complete the appropriate quest, and have finished the delivery mission for the commander in Fort Virgil.; needed for: Descent Targets of Opportunity (boss named in client text)

- **Chain** (explicit prerequisite links): Just the Artifacts, Man chain (22 missions), step 4
  - Requires: Fortuna Smiles (id 1465) — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)

### 1563 — Destroying Dystopia


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 280000 XP; 9400 credits; choose 1 of: Reflective Armor Boots, Hazmat Armor Boots, Stealth Armor Legs, Motor Assist Armor Boots — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Eliminate 15 members of the Mal Dys Elite Kael Guard and report back to Specialist Crowley in Antaeus Hollow.
  - objectives (client): Eliminate members of the Mal Dys Elite Guard
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Specialist Crowley
  - reward: 280000 XP; 9400 credits; choose 1 of: Reflective Armor Boots, Hazmat Armor Boots, Stealth Armor Legs, Motor Assist Armor Boots

### 1770 — Il Spiritu Sanctus Grotto [instance]


- **Instance:** Sanctus Grotto — client objective/log text: "Head into Sanctus Grotto"
- **Rebuild summary:**
  - level: 50 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`); 50 — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Il_Spiritu_Sanctus_Grotto); 50 — source: [TR MMO DB quest list](https://web.archive.org/web/20120731172426/http://tr.mmodb.com/quests/startingzone-descent/)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 150000 XP; 7500 credits; Class X EMP Bomb, Class X Standard Med Pack ×3, Class X Concussion Grenade ×3, Class X EMP Grenade ×3 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - reward: 7,500 credits; Class X EMP Bomb; Class X Standard Med Pack x3; Class X Concussion Grenade x3; Class X EMP Grenade x3 — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Il_Spiritu_Sanctus_Grotto)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Sanctus Grotto was a spiritual retreat for the local Foreans, until the Bane came along and took control of the area. The AFS sent in Captain Danny Bowers to gather intel. Bowers sent word that the Bane are there searching for a hidden Eloh artifact located somewhere inside the Grotto. The AFS …
  - objectives (client): Head into Sanctus Grotto; Find Captain Bowers — Find Captain Bowers in Sanctus Grotto and speak with him for more information.
- **This PR:** revision `descent_1_16_5`, level 50, solo, category 10000050 (Battlefield (Descent)), giver Archeologist Ford → Captain Danny Bowers
  - reward: 150000 XP; 7500 credits; items: Class X EMP Bomb, Class X Standard Med Pack ×3, Class X Concussion Grenade ×3, Class X EMP Grenade ×3
- **TaRapedia** [Il Spiritu Sanctus Grotto](https://tabularasa.fandom.com/wiki/Il_Spiritu_Sanctus_Grotto) [stub]: giver: Archeologist Ford; at: Village of Fortuna; zone: Descent; level: 50; credits: 7,500; items: Class X EMP Bomb; Class X Standard Med Pack x3; Class X Concussion Grenade x3; Class X EMP Grenade x3; reward from: Captain Danny Bowers
  - overview: •; Sanctus Grotto was a spiritual retreat for the local Foreans, until the Bane came along and took control of the area. The AFS sent in Captain Danny Bowers to gather intel. Bowers sent word that the Bane are there searching for a hidden Eloh artifact located somewhere inside the Grotto. The AFS …
  - objectives: • Head into Sanctus Grotto • Find Captain Bowers • Find Captain Bowers in Sanctus Grotto and speak with him for more information.
  - walkthrough: Il Spiritu Sanctus Grotto is a mission Sanctus Grotto instance. It involves finding Captain Bowers within the instance.
- **TaRapedia mission list** [Sanctus Grotto mission list](https://tabularasa.fandom.com/wiki/Sanctus_Grotto_mission_list): zone Descent, given by Archeologist Ford
- **TR MMO DB NPC** [Archeologist Ford](https://web.archive.org/web/20080905082152/http://tr.mmodb.com/bestiary/archeologist-ford-770.php): Quest NPC, zone Descent (starts this quest)
- **TR MMO DB NPC** [Captain Danny Bowers](https://web.archive.org/web/20081121082541/http://tr.mmodb.com/bestiary/captain-danny-bowers-771.php): Quest NPC, zone Sanctus Grotto (related to this quest)
- **IGN TR Vault** [tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto): “d it lead into three missions inside the instance. / The mission that sends you to Sanctus Grotto can be found from a researcher in Village Fortuna. / Il Spiritu Sanctus Grotto / Head Into Sanctus Grotto / Find Captain Bowers”

### 1771 — Baneful Excavations


- **Instance mentioned:** Sanctus Grotto — the name appears in the client mission text or the TaRapedia page; not shown to happen there (ESTIMATE)
- **Rebuild summary:**
  - level: 50 — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Baneful_Excavations)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–47 (median 46, 10th–90th percentile) — derived from 39 missions in this file with a sourced level
  - reward: 10,000 credits — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Baneful_Excavations)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** The Bane are obviously here looking for the Temple, and new intel suggests that they've Baneified the local Foreans to get them to excavate the area. Investigate the excavation site and I'll update you as you find out more.
  - objectives (client): Investigate Bane Excavation Site — Investigate the area and try to find out what the Bane have already dug up.; Search Excavated Cave System — It looks like the Bane dug up some sort of underground cave system. Search the cave system and see what you can find.; Jump Into Excavated Hole — It looks like those stalkers are distracted with something. If you run, you might be able to make it into one of the excavated holes ahead before they start …; Shut Down the Force Field; Reprogram Stalker Targetting — Use the console to reprogram the Stalkers' targetting A.I. and put them to good use.; Excavation Operations Center Located
- **TaRapedia** [Baneful Excavations](https://tabularasa.fandom.com/wiki/Baneful_Excavations) [stub]: giver: Headquarters; at: Sanctus Grotto; zone: Descent; level: 50; requires: Level Requirement 50; credits: 10,000; reward from: Headquarters
  - overview: 32px Objective(s): • Investigate Bane Excavation Site
  - objectives: • Investigate Bane Excavation Site
- **TaRapedia mission list** [Sanctus Grotto mission list](https://tabularasa.fandom.com/wiki/Sanctus_Grotto_mission_list): zone Descent, given by Headquarters
- **PlayTR EU** [eu.rgtr.com:80/en/news_article/patch_notes_and_known_issues_29th_novem …](https://web.archive.org/web/20071201203306/http://eu.rgtr.com:80/en/news_article/patch_notes_and_known_issues_29th_november_2007): “Valverede Divide: Sanctus Grotto: Mission rewards have been added to the new missions “Baneful Excavations”, “Nothing But Nests”, “The Hidden Grotto”, and “A Holy Cave”.”

- **Requires (name not matched to a mission):** Level Requirement 50 — source: [TaRapedia](https://tabularasa.fandom.com/wiki/Baneful_Excavations)

### 1772 — The Secret of Sanctus Grotto [instance]

Captain Danny Bowers offers this level 50 mission in Sanctus Grotto and pays 12,500 credits. [TaRapedia](https://tabularasa.fandom.com/wiki/The_Secret_of_Sanctus_Grotto) gives the level and the puzzle solution. Its level requirement does not identify a prerequisite mission.

The [archived Grotto walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) describes the four rare armor choices, the fight before the Logos and the rear shortcut. The [designer’s account](https://www.engadget.com/2008-02-28-tabula-rasa-dev-journal-sanctus-grotto.html) describes the jump into the hidden area. Client conversation 17663–17667 and objective text 17698–17705, 17727–17732 and 17742–17743 identify the steps.

- Find the hidden path and locate the temple. Discover the entrance on the bridge, solve the puzzle and enter the chamber.
- Defeat the Protector and both soldiers, retrieve the artifact, exit at the rear and return to Bowers.
- **ESTIMATE 0.3** for objective order 1 → 3 → 2 → 4 → 5 → 8 → 7 → 6, positions and trigger sizes, pool 820054, Function 402 as the artifact, 150,000 XP and templates 120579–120582. See [reconstruction notes](descent-research.md) for the bridge height correction and remaining traversal checks.

## Divide

### 1773 — Nothing But Nests

The Divide heading and low level estimates below come from the patch label. Client 17669–17671 and the [Grotto walkthrough](https://web.archive.org/web/20080723153725/http://tabularasavault.ign.com/wiki/index.php/Sanctus_Grotto) place this mission in Sanctus Grotto. The walkthrough gives 10,000 credits and four choices. See [Set 11](descent-research.md) for the level 50 estimate.


- **Instance mentioned:** Sanctus Grotto — the name appears in the client mission text or the TaRapedia page; not shown to happen there (ESTIMATE)
- **Rebuild summary:**
  - level ESTIMATE from zone: the Divide zone level range is 12-18 — source: [TaRapedia: Divide](https://tabularasa.fandom.com/wiki/Divide) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: the Divide zone level range is 12-18 — source: [Ellatha map: Divide](https://www.ellatha.com/tr/Divide_Maps_Logos.asp) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Divide missions are level 9–20 (median 10, 10th–90th percentile) — derived from 22 missions in this file with a sourced level
  - reward: not found (not critical)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Divide only
- **Client:** Two points for jumping down the hole, but it looks like there's nothing but nests down here... warnets nests. That's probably the reason for all of the heavy machinery brought in by the Bane. They're trying to keep the warnet problem from spreading as they continue their excavations. You need to …
  - objectives (client): Find the Warnet Queen's Nest; Kill the Warnet Queen — Kill the Warnet Queen and her soldiers.; Destroy 10 Warnet Hives
- **Web:** zone: Foreas / Concordia / Divide (Sanctus Grotto) — Patch 2007-11-29 lists it among new Sanctus Grotto (Valverde Divide) missions that received mission rewards, alongside Baneful Excavations, The Hidden Grotto and A Holy Cave. Sources: [Updates/2007-11-29 - TaRapedia](https://tabularasa.fandom.com/wiki/Updates/2007-11-29)
- **PlayTR EU** [eu.rgtr.com:80/en/news_article/patch_notes_and_known_issues_29th_novem …](https://web.archive.org/web/20071201203306/http://eu.rgtr.com:80/en/news_article/patch_notes_and_known_issues_29th_november_2007): “Valverede Divide: Sanctus Grotto: Mission rewards have been added to the new missions “Baneful Excavations”, “Nothing But Nests”, “The Hidden Grotto”, and “A Holy Cave”.”
