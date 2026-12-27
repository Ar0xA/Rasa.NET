# Valverde Descent mission implementation plan

## Resume here · 27 December 2026

Branch `descent_quests` starts at `abyss_quests` fa02104c (PR #234), including upstream development 633781a7. The dropship branch is separate. Refresh both refs before integration and check migration ordering with other open content PRs. Keep gameplay work in this branch.

**Status** Sets 1 through 4 implemented on descent_quests. Set 1 (40363933) added 1496, 1539 and 1542 in 20271227000100_Descent_fort_virgil. Set 2 (05859fba) added 1351, 1348 and 1359 in 20271227000200_Descent_officers_club. 20271227000300_Descent_club_routes (44470349) corrects the tunnel escort and landing pad jumps. 20271227000400_Descent_digs (858846df) adds 1405, 1406 and 1462. 20271227000500_Descent_artifact_kits (bd50ea77) adds 1463. 20271227000600_Descent_mal_dys (140fe08e) adds 1464, 1465 and 1471. 20271227000700_Descent_mal_routes (523797a0) adds the three local passages, relocates both contacts and moves the 1465 indicator. The six transfers and SQLite round trip passed. 20271227000800_Descent_merrick (add09e8b) adds 1561 on the Kath route. 20271227000900_Descent_fortuna (c11e6320) adds 1466 on the North route. Of 41 IDs reviewed, 1631 was already enabled and 1913 is deferred. 24 candidates remain, including possible variants. Only isolated SQLite environments have been migrated. No PR or deployment.

**Next action** Start Set 5 with 1470 using the new preflight notes. The two Set 4 assisted bot paths reached payout, including six pad rides and the offline 1466 timeout and retry. The bot discarded and GM reissued 1471 after reconnecting at ten. The harness covers both uninterrupted reload and reacceptance at Merrick. Keep [normal playtests](descent-playtest.md) separate. Assisted real-client checks remain open. Check the first walk without discovered waypoints and the 303 approach through pools 531148 and 531154. The 15-mission scan and SQLite upgrade, rollback and reapply passed. MySQL execution and the full suite remain open. Trace the armor and charm alternatives in the [research ledger](descent-research.md). Resolve the two Seismic Situation variants and both follow-up IDs from evidence before connecting them.

## Before set 1

1. Reconcile the 31 client IDs under Descent, four under The Refuge, five under Unknown zone and 1773 under Divide. Search the rest of the client for related dialogue, aliases and packages. Check old Grotto titles A Holy Cave and The Hidden Grotto before treating them as aliases. Do not duplicate 1503, the upstream Targets of Opportunity or existing NPCs. Add only mission-required actors and objects.
2. Build an evidence sheet for each mission. Decode client 1.16.5.0 missionconversation, missionobjective, objectiveconversation, marker names, item templates, creature names, usabledata and map assets. Record exact keys, hidden steps, variants, prerequisites, channels, failure and retry, reward choices, levels, drops and places. Check server seeds and available mechanics. Fill gaps from archived official notes, TaRapedia, Ellatha, walkthroughs and player accounts. Record source and confidence per value. Client 1.0, wiki 0.5 or lower, reconstruction **ESTIMATE** ≤0.3 explicitly passed to Evidence. The Abyss helper defaults non-client entries to 0.5. When evidence conflicts or is missing, check the research notes and online sources first. Choose the most likely behavior, record alternatives and test the decision.
3. In an isolated readiness worktree combine the current content with the zone_readiness tools. Run DayOneScanTests.ScanAllMaps using READINESS_MAPS set to the actual navmesh file stems for 2047, 2163, 2156 and 1823. Confirm four maps in the report. Record missing assets, islands, cover, walled pads, floor mismatches and both directions of instance travel. Keep local workarounds out of commits. Inspect both Howling Maw endpoints before 1554.
4. Reserve unused mission support IDs and migration timestamps after inspecting the migrated World. Record allocations and the predecessor migration. Prototype the 1348 leap, 1351 detection, control-point ownership, personal branch actors and squad entry early. Continue independent sets while resolving uncertain mechanics.

## Proposed work order

Rows group related tests and locations. They do not assert prerequisite order. Move or regroup unresolved candidates to keep each build at 3–5 missions. For each row record research decisions, migration, commit, test results, client evidence and outstanding stops.

| Set | Client IDs | Work and acceptance checks |
|---|---|---|
| 1 | 1496, 1539, 1542 | Fort Virgil intake and field objectives. Verify ten Mox kills, Treeback samples, both Lerch objective rows and actual travel. Check existing pools first. |
| 2 | 1351, 1348, 1359 | Officer's Club. Verify first through third initiation, guard detection, distraction, escort recovery, all seven leap rows and three reporting sites. Test a failed jump and retry. |
| 3 | 1406, 1462, 1463, 1405 | Dig sites and Fortuna. Confirm 1405 ownership, distinguish shard kits from stolen artifacts, test escort loss and artifact handoff. |
| 4 | 1464, 1465, 1471, 1466, 1561 | Kath and North decisions, Mal Dys and both targets. Walk both teleporter paths. Exercise reconsideration, opposite choices, timeout and independent players with conflicting outcomes. |
| 5 | 1470, 1488, 1550, 1489, 1490 | Crowley and Karloff. Trace armor, charm and flags. Test all three consoles, radio reward then offer, timeout, relog and one valid continuation per branch. |
| 6 | 1467, 1468, 1563 | Resonators and Mal Dys. Test one console, four distinct technicians and Elite Guard credit. Verify patrol locations and access under both ownership states. |
| 7 | 1461, 1528, 1505 | Reinforcement escort into the Inferno chain. Prove Richardson to Kayle travel, outpost recapture, Sarbuk credit, Dockery and exit. |
| 8 | 1502, 1503, 1504 | Inferno generators and Albright. Test three unique destructions, discovery, secret message and squad reset. |
| 9 | 1553, 1558, 1552 | Both Refuge lead-ins and Hatch. Resolve the four-point rule and ID routing first. Verify fall, timed drill, retry, return and squad re-entry. |
| 10 | 1556, 1557, 1554 | Refuge interior and Howling Maw handoff. Test material accounting, six detonators, cover, hidden room and either receiver exactly once. |
| 11 | 1770, 1771, 1772, 1773 | Sanctus Grotto. Verify Ford, Bowers, HQ updates, excavation, nest, queen, ten hives, temple sequence and exit. Check shortcuts cannot bypass progression. |

## Repeat for each set

- Use versioned C# data in src/Rasa.DBL/Services/Preloader/Missions/Descent and paired SqliteWorld and MySqlWorld migrations. Freeze migrated classes. Apply subsequent fixes as deltas. Verify generated SQL on a pre-migration copy, rollback and reapply. Use unnamed indicator IDs unless backed by the exact objective. Pin the client's use argument independently. Use counter 0 for kills and 1 for distinct scene results.
- Extend DescentMissionTests, global coverage and migration pins, and area tests on WildernessRuntimeTestHarness. Check literal client IDs, NPC packages, prerequisites, wrong actors, previews, decline, abandon, inventory limits, corpse pickup, drop boundaries, reload, failed save and retry, packet order and single payout. Prove a wrong pin fails and restore it. Test per-member items, keyed locks, restored states and natural squad respawn without forced resets. Use PublicSpawn for bosses and refill-dependent squad objectives.
- Run the new tests and shared pins, then audit. Record implemented missions unchecked. Require readiness or a reason for each exception. Check every pool polygon, client-floor routes with body clearance, line of sight, aggro, usable points within 6 m, object states, alternate offer after teleport and farms over ten minutes. Measure routes against all hostile pools. Use 60 m hostile spacing, 100 m from warcry pools, 30 m route, 34 m placement and 35 m boss clearances. Test area entries in ≤1 m steps.
- Run the fake client through acceptance, counts, refills and payout before real-client testing. Keep several ready missions queued. Use isolated databases and a muted private client. Document assisted finishes separately. Only check normal-play passes. Record stops with build, objective, evidence, fix and retest. Prepare the next set during audit. Batch deployments at tester pauses with backups, migration verification and handoff updates.
- Before a zone PR, refresh the local cross-reference from the correct database, add Descent to the zone exporter, generate docs/descent-mission-crossref.md and docs/descent-playtest.md, review deviations, test fresh and upgrade paths on both engines, run the full suite and final review. Keep dropship work separate. Open a PR only on request.

## Handoff convention

After each session update Resume here with the latest commit, DB migration, last verified step, exact next task and blockers. Keep branch research and playtest records current. Record local environment paths, raw logs and tester issues in the workspace notes. The Abyss playtest sheet is the precedent for distinguishing normal and assisted runs.
