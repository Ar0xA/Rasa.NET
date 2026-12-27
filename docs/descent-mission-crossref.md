# Valverde Descent missions: sources (cross-reference)

The 3 missions of the Valverde Descent quest branch, taken from the full mission cross-reference of the 1.16.5.0
client. For each mission: the client text and objectives, the sources found (TaRapedia, TR MMO DB, Ellatha,
Ten Ton Hammer, archived fan and official pages, patch notes) and a rebuild summary with the source of each
value. Values without a source are marked ESTIMATE. "This PR" rows (where present) show the data this PR adds.

Playtest status and the deviations from the original game: `docs/descent-playtest.md`.

| Zone | Missions |
| --- | ---: |
| Descent | 3 |

## Descent

### 1496 — Filling the Duty Roster

Client conversations 13349, 13406, 13354, 13357 and 13360 locate this mission at Fort Virgil, Descent.


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–50 (median 45, 10th–90th percentile) — derived from 19 missions in this file with a sourced level
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Report in for duty with the main Fort Virgil officers.
  - objectives (client): Report in to Supply Sergeant Chen — He can be found in the Armor shop at Fort Virgil.; Report in to Chief Medical Officer Reynolds — He can be found in the Hospital at Fort Virgil.; Report to Captain North — She can be found in the HQ building at Fort Virgil.; Report to Reception Officer Arvis — She can be found underground, greeting new arrivals to Fort Virgil from the wormhole.
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent))
  - reward: 60000 XP; 3450 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet

### 1539 — Mox-a-million


- **Rebuild summary:**
  - level: 46 — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - level ESTIMATE from zone: the Descent zone level range is 46-48 — source: [Ellatha map: Descent](https://www.ellatha.com/tr/mapsview.asp?key=Valverde+Descent) (a zone range, not this mission's own level)
  - level ESTIMATE from zone: most Descent missions are level 45–50 (median 45, 10th–90th percentile) — derived from 19 missions in this file with a sourced level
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
  - level ESTIMATE from zone: most Descent missions are level 45–50 (median 45, 10th–90th percentile) — derived from 19 missions in this file with a sourced level
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet — source: this PR's World data (`mission_content_definition` / `mission_reward_*`)
  - drops / mission items: not found (not critical, or not a collect mission)
  - location: zone Descent only
- **Client:** Collect samples from 10 Bane Treebacks, then intercept Science Officer Lerch and collect the control sample. Report back to Science Officer Burr with all the samples.
  - objectives (client): Collect Bacteria Samples from the Bane Treebacks; Collect the 'control' sample from Science Officer Lerch; Collect the 'control' sample from Science Officer Lerch
- **This PR:** revision `descent_1_16_5`, level 46, solo, category 10000050 (Battlefield (Descent)), giver Science Officer Burr
  - reward: 130000 XP; 6900 credits; choose 1 of: Mech Armor Legs, Graviton Armor Gloves, Stealth Armor Legs, Bio Armor Helmet
- **Web:** zone: Foreas / Valverde / Descent (Antaeus Hollow); giver: Science Officer Burr — Listed under Science Officer Burr at Antaeus Hollow. Sources: [Antaeus Hollow mission list - TaRapedia](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list)
- **TaRapedia mission list** [Antaeus Hollow mission list](https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list): zone Descent, area Antaeus Hollow, given by Science Officer Burr
