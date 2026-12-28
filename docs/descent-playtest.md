# Valverde Descent playtests

## Set 1 · Fort Virgil and Antaeus Hollow

Normal client passes are unchecked until verified. A harness test or assisted completion does not close a box.

- [ ] 1496 Filling the Duty Roster. At Descent arrival decline the radio call. Walk out and back within 15 m of the wormhole for a second offer. Accept, speak to Arvis underground, use the Connection Hub to go up, talk to Chen, Reynolds and North, then collect the reward from Montefell. Check the return pad, wrong contacts and relog.
- [ ] 1539 Mox-a-million. Accept at Burr in Antaeus Hollow. Travel to the Village of Fortuna and walk down to the two Mox markers. Kill Maximillian and ten other Altered Mox. Check refill, counter independence, attacks, return travel and one payout.
- [ ] 1542 Treebacteria. Accept at Burr. Loot ten Altered Treebacks near the Village of Fortuna. Check that the kill alone gives no sample. Return to Antaeus, speak once to Lerch and verify the control item. Abandon and reaccept to check that the ten samples persist and the control is reissued. Turn in both stacks to Burr.

### Day-one findings

The four-map scan used the pre-Descent World on 27 December 2026. Each row lists island pools, blocked sight lines near pools, terrain more than 10 m above floor and partially walled pads.

| Map | Island pools | Blocked near pools | High terrain | Walled pads |
|---|---:|---:|---:|---:|
| Descent 2047 | 88 | 6.4% | 2.0% | 2 of 25 |
| Inferno 2163 | 0 | 0% | 0.1% | 0 of 0 |
| Refuge 2156 | 2 | 9.4% | 0.4% | 0 of 0 |
| Grotto 1823 | 8 | 7.2% | 2.7% | 0 of 1 |

No completely closed pads. Approach hospital 183 from east or north and 185 from east or west. Validate local sight lines in the field. The underground reception, upper fort and Antaeus waypoint are on separate navmesh regions 932, 774 and 1880. Verify travel between regions in the client before signing off.

### Verification on 27 December 2026

Migration 20271227000100_Descent_fort_virgil ran against a fresh private SQLite World. The scratch checkout used SDK 10.0.403 because pinned 10.0.404 was unavailable. The 41 focused tests passed, including SQLite rollback, migration parity checks and readiness using the separate zone_readiness tooling. A deliberately incorrect pin failed before restoration. All eleven route checks passed after moving the two encounters. MySQL execution and the full suite are outstanding.

| Mission | Assisted bot result | Assistance |
|---|---|---|
| 1496 | Rewarded in 1m24s | GM assignment after radio packet, one jump |
| 1539 | Rewarded in 2m33s | Two jumps, GM kills, natural refills |
| 1542 | Rewarded in 2m37s | Two jumps, GM kills, corpse pickups 1–10, one Lerch interaction, control 111194 and Burr turn-in |

In the muted real client, 1496 appeared on map arrival. Declining, walking out and returning triggered a second call. Accepted, walked to Arvis and used hub 363 to reach 384. Reverse travel also worked. Repeating the ascent from the west stalled near the crafting stations at (-322.36, 714, -646.90). Retest the direct approach from Arvis and the western route manually. Used GM travel to resume upstairs, walked to Chen, Reynolds, North and Montefell and took reward choice 1. Verified completion in character history. Both hunts appeared at Burr and accepted with separate counters.

### Real client follow-up on 40363933

All three missions had one completion each in the test character's history. Travel and protection were assisted. Keep the boxes open.

- 1496 repeated the ascent successfully from beside Arvis via (-323.43, 714.12, -648.16). Allow time for the transfer to register. Starting inside Arvis or trying to walk directly through the crafting stations can stall the helper.
- 1539 the first ability from about 11 m did no damage. Closer primary fire defeated Maximillian, leaving ordinary Mox at zero. Primary fire and natural refills brought the second counter to ten. Burr paid reward choice 1.
- 1542 three primary-fire kills left the item count at zero. Looting the corpses incremented it. Used GM kills for the remainder and looted each corpse. Verified ten 111193 before Lerch, ten 111193 plus one 111194 after one conversation, and neither item after Burr paid reward choice 1. Abandon and reaccept covered in harness only.

## Set 2 · Officer's Club

- [ ] 1351 The General's Daughter. Accept from Cannell by the landing pad. Speak to Sara. Walk through the upper hub before distracting Bernstein to check failure, clear and retry. Distract Bernstein on the second attempt. Verify Sara follows the correct owner, including through the hub, after relog, and with a second player on the same step. Meet Murray in the tunnel and turn in.
- [ ] 1348 Take a Flying Leap. Verify one telechute on acceptance and cleanup on abandon. Walk to (-335, -611) in X/Z. Check that walking does nothing, then jump and verify the return to Cannell. Check missed jumps and retry. Try stopping after one or two jumps and completing all three on independent characters. Check no payout while continuing, the third bonus and removal at turn-in.
- [ ] 1359 The Skeletons in your Closet. Visit the landing pad, armor shop and hospital in order, then claim armor from Cannell. Accept directly from the telechute return point (-330, -619) in X/Z and walk straight to the first marker. Verify credit without a detour.

### Set 2 verification on 27 December 2026

47 targeted checks passed in the SDK 10.0.403 readiness checkout. The six-mission scan covered 28 walk legs with no flagged failures or risks. The SQLite harness exercised prerequisite order, owner-bound follow and arrival actors, clearing the failed escort, retries, three dialogue paths, transfer destinations, telechute cleanup, bonus amount, reload and duplicate turn-in rejection. Confirmed a regression when continuing after jump one initially allowed payout. Requiring hidden outcome 6 only on stop or final report fixed it. The harness simulates completion of each pending map transfer. This baseline predates the route fixes below. Provider parity compares migration operations. MySQL execution remains open.

### Route fixes · 20271227000300

**Assisted bot** All three missions paid out in a private SQLite World upgraded from set 2. The bot used one assisted move in 1351 and four in 1348, including simulated jump heights. It walked 1359. These runs used the original 6 m arrival marker.

**Assisted client** The test character used GM travel to Fort Virgil, invisibility and scripted controls. After distracting Bernstein, the player used the hub and walked with Sara through the tunnel to Murray. Three client jumps at the pad returned the player to Cannell. Both continue choices worked. The final report enabled the reward. In 1359 the direct walk after accepting inside the first marker missed credit. Re-entering from Cannell worked, followed by the armor shop, hospital and turn-in. The character database recorded one completion per mission and zero remaining telechutes.

**Regression checks** 48 checks passed before the final 1359 radius change. The final focused run passed 38 checks including the crossing from the telechute return to the 3 m marker, SQLite rollback, paired migration operations and 29 readiness walks with no flagged risks. Repeat the direct approach with the final marker in a fresh client. All normal checks, two-player visibility, MySQL execution and the full suite remain open.

## Set 3a · Dig sites and Fortuna

- [ ] 1405 Thieves in the Night. Accept from Daro. Check the Light Benders at the peripheral site, ranged sight lines, personal corpse loot and natural refill. Count ten pickups, time the hunt, check no eleventh drop and return to Daro. Try abandon and retry with pieces held.
- [ ] 1406 Just the Artifacts, Man. Accept at Montefell. Use the village waypoint and speak to Daro while 1405 is also available. Check one artifact, full inventory, abandon cleanup, relog and one turn-in at Montefell.
- [ ] 1462 Defender of the Weak. Accept from Ford, reach Albert at the dig, walk the worker back to Fortuna and turn in. Watch for stuck or missing followers, including after relog, abandon and retry, waypoint travel and two players on the same step. Record any arrival credit without the worker.

### Automated verification on 27 December 2026

All 45 focused checks passed after a deliberate wrong Daro package pin failed and was restored. Generated SQLite scripts reproduced the upgrade and restored all 25 compared tables on rollback. The harness exercised the stolen-item cap, wrong source, actual loot pickup, retained items on retry, Daro's issue and cleanup, failed turn-ins, owner follow, abandon cleanup, escort retry and single rewards. Readiness checked 37 walk rows and four pools. The dig missions have no assisted or normal client passes yet.

## Set 3b · Pieces of History

- [ ] 1463 Accept from Curator Yardley at Beatrice Falls. Check that the ten personal Artifact Storage Kits are visible and reachable. Try a full mission bag, repeat an opened kit, relog midway and meet a second owner at the same kit. Confirm ten distinct shards in any order, no credit for the 1405 pieces, cleanup on abandon, fresh kits on retry and one reward from Yardley. Verify the final route across the bridge and back via the east bank without GM travel.

### Automated verification on 27 December 2026

49 focused checks passed on the updated layout. Readiness covered 49 walk rows, ten interactions and ten object states without a flagged risk. The harness rejected use argument 1, opened with 3, preserved state 201 after detach and reload, isolated two owners, retried a full bag and a failed reward, and cleaned up on abandon and payout. Deliberately changing the expected name to 175 failed against the actual 176. Restoring it passed all three kit tests. Generated SQLite upgrade, rollback and reapply matched 25 tables. Migration operations matched between providers. MySQL execution remains open.

### Assisted dig runs on 27 December 2026

These runs used the private SQLite upgrade from 20271227000400 before replacing the northern kit. Normal checks are still open.

- Bot 1463 finished in 3m47s. The bot initially lacked its client lookup file and tried 1 before succeeding with 3. Restored the tester's use-arguments file, which explicitly lists 7112 as 3. The real client independently sent 3.
- Bot 1405 finished in 3m02s with GM kills and natural refills. The bot printed zero new items on some pickups that increased an existing stack. The private inventory reached ten before payout. Combat time and visibility still need a normal run.
- Bot 1462 finished in 3m14s. The private worker followed from the dig toward Fortuna. Bot 1406 finished in 19 seconds with three assisted moves.
- Real client 1463 showed “Artifact Storage Kit” and used action 80 with argument 3. GM travel to Yardley and the old northern kit, invisibility, immunity and scripted movement were used. The return from the bridge needed a detour via (-478, 590, 419) and the open kit near (-474.5, 458) in X/Z needed a sidestep west. Ten shards enabled the handoff and payout removed all ten.
- Real client 1406 used GM travel between the contacts. Daro offered both the 1406 continuation and 1405. Choosing 1406 gave one artifact and enabled the handoff. Montefell removed it. Database history showed one completion per tested character and mission, with no remaining dig items. Real client 1405 and 1462, a repeat on the final 1463 layout and all normal passes remain open.

## Set 4a · The package and Mal Dys

- [ ] 1464 Special Deliveries. Verify no offer before 1406 and one package afterward. Visit Kath by Camp Cato tower pad 853 and North inside Fort Virgil. Check travel in both directions via waypoints 186 and 361, including discovery on a fresh character. Decline both requests, relog and reopen. Check abandon cleanup and retry. Hand over to different officers on two characters. Confirm one package consumed, both conversations closed, one radio reward and only the chosen follow-up.
- [ ] 1465 Fortuna Smiles. Return to Kath after her delivery. From Camp Cato take 361 to 303 if available. Use the first two Mal Dys pads below and find Fortuna at (545, 417.6, 164). Verify her dialogue, marker and reward and that North's route stays locked.
- [ ] 1471 Eloh Down and Dirty. After North's delivery, take all three pads to Merrick at (382, 387.6, 277). Return via the same pads and travel from 303 to 301 if available. Hunt the soldiers near (492, 333) in X/Z. Verify personal pickups, sight lines, natural refill, no twenty-first item, full inventory, reload at ten, hand-in at twenty and the four armor options. Confirm other characters can talk to Fortuna safely.

### Automated verification on 27 December 2026

The two branch tests start with the actual 1406 handoff. They exercise reconsideration, abandon, reload, radio payout, prerequisite rejection, both follow-ups, failed turn-ins and item cleanup. Two clients on one map also delivered to opposite officers. The secondary test client initially lacked the attributes needed for leveling. Initializing it like the primary player allowed both characters to receive their rewards. The deliberate 36360 reward pin failed against 36359. The final layout passed 56 walk rows and five hostile pools. The direct walk from Fort Virgil to the tower is disconnected. The scan used the 186–361 waypoint link in both directions. Normal client checks remain open.

All 53 focused tests passed, including a failed save during the 1464 radio reward. The generated SQLite scripts took a copy of the previous World from 10 to 13 missions, back to 10 and again to 13. Comparisons covered 25 tables and the integrity check passed. MySQL execution and the full test suite remain open.

### Set 4a · Assisted bot, 27 December 2026

Two level 50 characters in a private loopback server with a copy of the 00900 SQLite World completed 1406 through Montefell and Daro. The bot used GM travel, invisibility and immunity. It chose the first response at North (1464/3/1) on one character and at Kath (1464/1/1) on the other. The second run explicitly moved to Camp Cato before choosing. Both consumed the package. Database flag 1464001 was 2 for North and 1 for Kath. Both initial radio requests omitted the mandatory armor selection and were rejected. Both retries selected the first reward and paid once. The harness now reloads after both missing and out-of-range reward selections and checks the package, locked follow-ups, flag and reward totals on both paths.

Kath offered 1465. The bot spoke to Fortuna on package 1460 and collected the first reward. North's character accepted 1471 from Merrick. The first four soldiers refilled about 31 seconds after the last kill. The bot reports inventory slot changes, so several successful pickups printed zero new items. After disconnecting at ten, the inventory stack (111208) and objective counter (26470) both held ten. The mission was present in the login packet on reconnect. The original bot then automatically discarded the assignment and used GM reissue in the field. The character kept the ten samples and reached fourteen after four more pickups. The stack and counter reached twenty together. Merrick paid the first of four choices once and the stack cleared. Treat this as assisted recovery. For uninterrupted relog checks use a driver that resumes active missions and fails if an expected offer is absent.

The 161 passing targeted tests include both an uninterrupted reload and an abandonment, reload and reacceptance at Merrick after ten pickups. While abandoned, a soldier dropped no marker. Both variants required all twenty for completion. The existing concurrent deadline test remained skipped under issue 132.

### Set 4b · Normal play, Mal Dys travel

- [ ] From Lower Resonator 303 walk to (647, 367, 104). Ride to the junction, step off and go west 12 m for the second ride. Check visibility, floor, facing, camera and the exit from each pad.
- [ ] From the second arrival walk to Fortuna or follow the corridor 11 m to the quarters pad. Walk from the third arrival to Merrick. Check both rooms allow interaction. Return all the way to Lower without a warp. Test standing still, stepping off and back on, relogging and two concurrent players.
- [ ] Repeat with undiscovered or contested waypoints. Record overland stops separately. Verify 1471 can be completed and turned in without assistance.

### Set 4b · Assisted play

The invisible bot used one GM move to (643, 367.2, 104), walked onto 936 and rode 936→937, 938→939 and 940→941. It walked to Merrick at (382, 387.6, 277), then rode 941→940, 939→938 and 937→936. After each acknowledgment, server position and bot position agreed within 1 cm with the destination pad plus 1 m vertically. Changing the last recorded client X by 2 m failed the comparison. The server ignored trailing movement packets during transfers. All six landings held. The approach from 303 and real-client camera remain open.

### Set 4b · Automated verification on 27 December 2026

The 56 focused tests included provider operation parity, the mission branches, the zone scan and a server transfer test. The test walked in steps of at most 1 m, advanced the passage clock, acknowledged six transfers and checked for unintended returns. The first zone scan flagged three direct overland walks. Explicit waypoint routing cleared those floor checks. The exterior approach still crosses hostile territory near (528, 352, 87). Check 531154 and 531148 in both directions. The in-memory SQLite upgrade, rollback and reapply matched 27 tables. Redirecting exit 941 to junction 938 deliberately failed the link check. Restoring it to 940 passed.

### Set 4b · Normal play, Merrick and his Mercenaries

- [ ] 1561. Deliver to Kath and finish Fortuna Smiles. Check the first offer from Fortuna at level 47. Compare with a level 46 character and North's path. Decline, reopen and accept. Ride 940 to the quarters. Confirm only the talk objective appears first.
- [ ] Speak to Merrick with a second player on 1471 beside him. Check the hostile copy attacks only the speaker, the second player keeps the public contact and neither can damage the other's mission actors. Abandon mid-fight and retry. Relog during the fight. Confirm one opponent, one elimination and no extra mercenary objective.
- [ ] Take the return pad 941. Test full inventory, the four armor previews, one reward from Fortuna and no repeated payout. Record fight duration, damage and any target or visibility problems.

### Set 4b · Assisted play, 1561

After 1465 the bot accepted 1561 from Fortuna, spoke to public Merrick (package 1457) and used GM kill on a separate hostile entity with the same class 3846 and name 9333. It returned to Fortuna and received one reward. The database shows exactly one rewarded entry for each of 1406, 1464, 1465 and 1561 on this character. Both trips used GM travel. Fight balance, bystander visibility in a real client and normal travel remain open.

### Set 4b · Automated verification, 1561

All 184 targeted tests passed, including combat regressions and provider operation parity. The two-character test follows opposite deliveries. It checks the 46/47 gate, the public conversation for the second character, the personal hostile for the first, damage in both directions, abandon, detach and resume, one kill, failed save and single payout. All 59 zone walks passed with the documented waypoint routes. The farm scanner expects automatic pools. Its single accepted exception is 1561 objective 1, whose opponent appears once from the conversation. SQLite upgrade, rollback and reapply matched 27 tables. Substituting package 1460 for 1457 failed the independent check. The scan found all 14 implemented missions. MySQL execution and the full suite remain open.

### Set 4b · Normal play, Betrayal of Fortuna

- [ ] 1466. Finish Eloh Down and Dirty on North's delivery path. Verify the level 47 offer at North and no initial offer at Merrick. Decline and reopen. Check that the trip to Block AA-23 consumes none of the chase time.
- [ ] Speak with Fortuna. Check the message objective completes first, the 30-second timer appears and the opponent runs down the ramp without firing back. Keep a second character on the other path beside the public Fortuna. Confirm they can speak to her and cannot hit the runner.
- [ ] Let time run out. Verify the runner disappears, the public contact returns and there is no reward. Check retry at Merrick after relogging. Also abandon during the chase and check the same cleanup. Reconnect during another attempt and inspect the time remaining.
- [ ] Eliminate Fortuna before the deadline. Confirm one counter update, no later timeout, a single turn-in at Merrick, all four armor choices, full inventory handling and no repeated payout. Record weapon, time to kill and where the runner stopped.

### Set 4b · Assisted play, 1466

The bot accepted at North after 1471. No deadline was present before the conversation with Fortuna (package 1460). Objective 1 activated at 17:41:00 UTC, with expiry at 17:41:30. The bot stopped after objective 2 and disconnected. The deadline was still pending on disk while offline. After login the bot saw objective 1 failed, objective 2 complete and no reward. Its first resume attempt correctly reported failure. A fresh request at Merrick (1457) accepted the retry without a GM grant. The bot talked to Fortuna, used GM kill on her hostile copy and returned to Merrick for reward one of four. History still showed one unpaid failure and one rewarded attempt after the second deadline passed. Normal travel, combat and chase pacing remain open.

### Set 4b · Automated verification, 1466

160 targeted tests passed. The existing concurrent deadline test was skipped under [upstream issue 132](https://github.com/InfiniteRasa/Rasa.NET/issues/132). All 62 waypoint-assisted floor walks passed. The cross-reference found 15 missions. SQLite upgrade, rollback and reapplication matched 27 tables. Changing the timer to 31 seconds failed the independent check as intended. Provider operation parity passed. MySQL execution and the full suite remain open.

The first timeout and abandonment tests left the runner alive. The corrected scene removes her when the deadline fires and the mission service cancels the scene on abandonment. The test verifies a chase of over 50 m without retaliation after taking damage, an active mission at 29.999 seconds, failure at 30 seconds, cleanup and retry at Merrick after reload. Detaching and resuming 12 seconds into the next chase leaves 18 seconds. A kill then survives expiry of the old deadline. Failed turn-in and single payout passed.

## Set 5a · Normal play, Take it or Leave it

- [ ] 1470. Find Corporal Max Dobeck near (157.84, 239.84, 40.16) outside the Bane tunnel on 01100. Check that he lies still, is named correctly and can be selected. Decline the PDA offer, reopen it and accept. Check the nearest tunnel entrance and record the compass direction to the drill.
- [ ] Walk to the Drill waypoint 305, travel to Antaeus Hollow 211 and find Specialist Crowley at (128.1, 382.6, 588.1). Check the marker and terrain. Repeat with the control point contested and without discovered waypoints.
- [ ] Use separate characters to return the armor or report only the note. Check that the decision survives relog, Crowley offers one payout with four choices and the body stops offering. Check full inventory and retry. Record the later charm and follow-up checks separately once enabled.

### Set 5a · Assisted play

Private 01200 SQLite copies, loopback only. Two level 50 characters started beside Dobeck with GM invisibility and immunity. Both accepted 1470 from the body, jumped to Crowley and took the first reward. Choice 1 opened 1550 and choice 2 opened 1488 on the next login. The bot refused missing offers and never used a mission grant. The optional missioninfo command was unavailable. All normal client checks remain open.

### Set 5a · Automated verification

The first contact used object class 21081. It has NPC augmentation 52 and lacks creature augmentation 1. The public pool test found no NPC. The replacement uses a human contact in the lying-down pose. The two runtime cases verify the pose, offer, abandonment and reacceptance, wrong contact, invalid response, both valid responses, replay, reload, failed turn-in and single payout. Adding 1470 exposed two positional Mox counter checks. Those now look up 1539 by mission and objective.

193 targeted tests passed including provider operation parity and NPC poses. The concurrent deadline test remained skipped under issue 132. The 64 walk rows passed with waypoints. The two-way candidate probe could reach Drill 305 but did not find a direct floor walk to Crowley. The scan used 305→211. The nearest recorded hostile pool on the approach was 531142 at 36.6 m. SQLite 00900→01000→00900→01000 matched 28 tables with 16, 15 and 16 Descent missions. Substituting package 1778 on the second choice failed the independent check as intended.

## Set 5b · Normal play, Seismic Situation

- [ ] 1488. Tell Crowley only about the note, collect the 1470 reward and check her next offer. Confirm no lucky charm. Visit all three consoles, starting at master. Check each label, interaction prompt and download response. Retry a completed console. Relog between downloads. Collect the radio reward after all three.
- [ ] 1550. Return the armor and note on another character. Check the extra briefing line and one lucky charm. Abandon and reaccept to verify cleanup. Check lower, upper and master in that order. Compare armor previews and test a full bag, retry and single payout. Verify charm cleanup.
- [ ] Travel from Antaeus Hollow 211 to Drill 305. Check the tunnel entrance (177.5, 240.5, 37), the ascending ramp near (265.5, 240.5, 37), both high banks and the lower bank. Check targeting at each keyboard with another player present. Repeat the trip with the control point contested. Check the matching Wolves Den offer after payout on 01200.

### Set 5b · Assisted play

1550 accepted from Crowley, one assisted jump to the upper bank, then keyboard conversations 1 → 2 → 3 using Converse argument 0. For 1488 the bot jumped to each bank in order 3 → 2 → 1 and used argument 1. Both runs saw packages 1774–1776. In both runs the bot tried radio completion without a selection first. The server logged an invalid selection, then paid once on the first armor choice. The matching Wolves Den offer arrived after payout and repeated on login.

### Set 5b · Automated verification

The runtime cases start from 1470. They require a recorded choice and payout, refuse acceptance of the opposite variant and check charm counts across abandonment and reload. Each keyboard receives Converse 142 argument 1, a wrong objective request, the correct one and a duplicate. The two paths use different orders with scene detach and reload after each download. The radio checks include early claims, full inventory and inbox, failed save and single payout.

SQLite upgrade, rollback and reapplication matched 28 tables with 18, 16 and 18 Descent missions. A deliberately incorrect upper package on 1550 failed the independent check. All 70 walk rows passed with waypoints. The six keyboard use points were within 0.5 m of a stand on the client floor.

301 targeted tests passed. The existing concurrent deadline case was skipped under issue 132. The route scan sampled 30 hostile pools with 1500 draws. The 1470 and seismic approaches via Drill 305 came within 0.2 m of a possible Thrax spawn from 531142. Four detours through X 68.8–140.07 still crossed the same pool. Expect combat near (-20, 241, 145). Verify on foot with the control point owned and contested. The paths between all three keyboards passed both ways. MySQL execution and the full suite remain open.

## Set 5c · Normal play, Operation Wolves Den

- [ ] 1489. Return the armor and finish 1550. Verify exactly one immediate call for 1489. Leave the call unanswered and enter the tunnel area. Verify the reminder, marker and ten-minute timer on acceptance.
- [ ] 1490. On another character report only the note and finish 1488. Verify exactly one immediate call for 1490. Repeat the tunnel check and verify the timer on acceptance.
- [ ] Relog during the timer. Let it expire, return to the tunnel entrance and retry. Also check abandonment and re-entry to Descent. Confirm no duplicate while active or after completion.
- [ ] Time the run from each final keyboard to Karloff at (121, 258, 463) under friendly and contested control. Record combat near (-20, 241, 145). Talk before expiry and wait beyond the deadline before claiming.
- [ ] Check the four armor previews, full bag handling and a single payout. Check the extra fixed rifle on 1489 only. The branch mapping and rifle template are estimates.

### Set 5c · Assisted play

Both characters accepted by radio after relog, walked the Karloff leg with invisibility and immunity and turned in to package 1778. No jumps on either timed leg. Session logs and private Char history agree on one reward per mission, a Bio Armor Vest from Karloff on each route and no remaining charm. The rifle appeared in both previews of 1489 only and reached that character's inventory. Normal combat and client UI remain unchecked.

| Choice | Mission sequence | Acceptance to Karloff objective | Fixed rifles |
|---|---|---|---|
| Returned armor | 1470 → 1550 → 1489 | 172.233 s | 1 |
| Reported note | 1470 → 1488 → 1490 | 171.689 s | 0 |

### Set 5c · Automated verification

Both routes initially blocked a repeat radio offer after abandonment. The entry check now allows failed journal entries through admission checks. Both cases passed abandonment, retry, relog after four minutes, expiry exactly at 600 seconds, re-entry and late payout after timely conversation. They also cover the opposite branch, wrong contact, failed save and duplicate claims.

SQLite upgrade, rollback and reapplication matched 28 tables with 20, 18 and 20 missions. The wrong predecessor was detected. All 72 waypoint walk rows passed. Separate client-floor checks from upper, lower and master keyboards to Karloff passed both ways at 971, 940 and 975 m respectively. Each approach came within 0.2 m of a possible spawn from pool 531142.

297 targeted tests passed. The existing concurrent deadline case was skipped under issue 132. MySQL execution and the full suite remain open.

Follow-up after assisted runs. Both paths now assert that an omitted selection leaves totals and charm unchanged and issues no follow-up. Both check four selectable items and the fixed reward before and after reconnect. The initial test reused the same mission session, so the pending offer correctly suppressed a second packet. Invalidating that session before reload reproduced the bot's reconnect. 35 targeted tests passed with the existing issue 132 skip.

## Set 6a · Normal play, Beacon in the Night

- [ ] 1467. Find Field Sergeant Tick near Crowley at (124, 382.6, 588.1). Check visibility, offer, decline and reoffer at levels 45 and 46. Verify the four weapon previews.
- [ ] Choose a different first switch on each run. Try Virgil's west approach (-573.07, 715.13, 83.07), Mal Dys Upper (544, 470.15, 302.7), Lower (259.2, 333.1, 54.4) and Drill (105.6, 240.75, 208). Check the marker, label, activation prompt, collision, proximity to the capture point and line of sight. Compare AFS and Bane control.
- [ ] Activate one switch, relog and check the remaining markers and switches. Check that another player can still use their own switch and control ownership stays unchanged. Abandon and retry.
- [ ] Return to Tick. Test a full inventory, retry and confirm one selected weapon, 140000 XP and 7050 credits. Check whether the cryogenic grenade launcher matches the intended RPG.

### Set 6a · Assisted play

An isolated level 50 bot took 1467 from Tick, teleported to the Drill site, used one class 7468 beacon with argument 1 and returned to Tick by teleport. The client received one ten-second use start, one objective completion and one 7,050-credit reward. Shotgun 11964 appeared once in saved inventory.

All Set 6 assisted runs used private SQLite copies in a loopback-only network namespace, explicit contact coordinates, GM invisibility and immunity. The bot's mission information command was unavailable. It took actual NPC offers and selected the first reward. XP gains were not verified on the capped character. Normal travel, combat balance and real-client presentation remain open.

### Set 6a · Automated verification

The initial counter text in slot 1 failed content validation. The first client counter uses text slot 0 even though the scene result uses scenario 1. The four new markers bring the zone total to 55. The initial Virgil's placement failed the hostile-distance check, so the switch moved farther west.

47 final targeted tests passed, including paired provider operations and global mission and marker checks. Each of four switches completed the mission under Bane and AFS ownership without changing the owner. Cases covered wrong argument, abandon and fresh state, relog after activation, a second switch, failed save, retry, all four reward selections, duplicate turn-in and two players' separate switches. The isolated SQLite migration matched 28 tables across upgrade, rollback and reapplication (21 → 20 → 21 missions). Changing the target from one beacon to four failed the independent check as expected.

The revised 21-mission scan passed 77 route checks using waypoints. The scanner visits all markers in sequence, so the probe specified the local waypoint for each alternative. Independent two-way client-floor walks from 299, 301, 303 and 305 measured 156, 50, 74 and 99 m respectively. Each use point had a stand within 0.6 m. Direct walks from Tick to each beacon failed to find a connected route without waypoints. Check waypoint discovery and travel while contested.

The final Virgil's position passed after the intermediate position failed the return walk to 299 at (-550, 70). The approach from 299 still passes within 5.6 m of a possible 531162 spawn and 15.2 m of 531157. Expect combat near (-482, 717, 131). No hostile draw came within 40 m of the other three local approaches in the 30-pool survey with 1500 draws per pool requested.

## Set 6b · Normal play, Drill Instructors

- [ ] 1468. Find Captain Maddox near Crowley at (132,382.6,588.1). Check offer and decline at levels 45 and 46. Verify all four module previews and kill markers.
- [ ] Find Vaasti northwest of Drill, Maalev at Upper, Kai Zul south of Lower and Gissa on the approach to Virgil's. Compare the [estimated positions](descent-research.md#1468-implementation--20271227001400_descent_drill) with the compass, actual paths and marker radii. Watch Maalev complete a loop.
- [ ] Approach each from the associated waypoint under AFS and Bane ownership. Check access from the Lower hospital and whether nearby garrisons interfere. Expect additional combat near (-505,715,162) on the way from 299 to Gissa.
- [ ] Kill a regular Hunter, a technician and a summoned pet. Check no named credit. Repeat a named kill and relog halfway. Check all four names independently, abandon and retry, then verify one payout and the selected module with room and with a full bag.

### Set 6b · Assisted play

The same character accepted 1468 from Maddox and used five teleports including the return. GM kills of Vaasti, Maalev, Kai Zul and Gissa advanced counters 1–4 once each. Maddox awarded 9,400 credits separately from the 23 looted credits. Saved inventory contained one module 122967.

### Set 6b · Automated verification

The client order and reverse order both passed. The cases start with opposite owners, repeat the first kill, reload and change ownership after two distinct kills. They check all four module previews, full inventory and inbox, failed save and single payout. The public pools use normal one-second worker ticks in the isolated harness.

74 final targeted tests passed with no skips, including provider parity and global coverage. Both ownership orders verified each preceptor was absent for 49 seconds and returned at 50. Adjusted Maalev's three patrol heights to the sampled client floor. All three straight legs passed both directions with 0.4 m half-width. The zone scan passed all 82 walk rows with waypoints, including 211 → 305 → 301 → 303 → 299 → 211. The approach from 299 came within 2.3 m of a possible 531157 spawn and 17.9 m of 531162. SQLite upgrade, rollback and reapplication matched 29 tables (22 → 21 → 22 missions). Giving Gissa Vaasti's trigger subject failed the independent check, and restoring it passed. MySQL execution and the full suite remain open.

## Set 6c · Normal play, Destroying Dystopia

- [ ] 1563. Check Specialist Crowley at Antaeus Hollow before 1470 and after each branch. Verify the offer, decline and reoffer, objective label and four reward previews.
- [ ] Visit Mal Dys from waypoint 301. Check three patrols near (585,483,414), (648,487,460) and (578,495,514). Watch each complete a loop. Check the armor, name, movement and difficulty of the Kael under both ownership states. Repeat the approach during 1467 and 1468.
- [ ] Check a Thrax Soldier gives no credit. Kill seven Guards, relog and check the count. Test abandonment separately. Time refills, record any competition for kills and confirm completion only on kill 15.
- [ ] Return to Crowley with a full bag, free space and retry. Confirm a single payout and the selected reward. Record XP and credit balance changes.

### Set 6c · Assisted play

Crowley offered 1563 and paid once after 15 GM kills. The bot teleported among all three public patrols and back to Crowley. No spawn reset or credit grant was used. Saved inventory contained one pair of boots (36359), and the client received one 9,400-credit mission payment.

The first run stopped at three because the bot excluded reused entity IDs. The second stopped at eight to correct targeting of old corpses beside live guards. After allowing a second nearby target the bot finished. Both reconnects preserved the counter. Across the three logs, objective updates ran from 1 through 15 without gaps or duplicates. The three sites contributed 4, 7 and 4 deaths, with at least 35.1 seconds between credited kills at the same site (rounded). The bot deliberately waited between circuits, so this measures observed returns only.

### Set 6c · Automated verification

The original 820029 spawn interfered with both other Set 6 routes. Moved all three patrols, preserving public respawns and separate control point ownership. The initial harness runs passed both ownership orders through five waves and a reload after seven kills.

78 final targeted checks passed without skips. The harness rejected Maddox as giver and receiver, ignored the local soldier, reset credit on abandonment without replacing the killed guard, and verified the three public respawns at 30 seconds in each of four refills. Both ownership orders passed through 15 kills, reload at seven, full bag and inbox, failed save and single payout.

The final 23-mission survey passed 86 waypoint walk rows. All six endpoints passed in both directions from 301. Patrol segments passed both ways at 0.6 m half-width and stayed at least 71.17 m from previously sampled hostiles and 75.29 m apart. The return from the last guard to 301 passes 29.6 m from the first guard's spawn. Watch for a second encounter. The estimated two minutes of refill time excludes travel and combat. SQLite upgrade, rollback and reapplication matched 29 tables (23 → 22 → 23 missions). The independent check detected a wrong Thrax Soldier subject and passed after restoration. MySQL execution and the full suite remain open.

### Set 6 · Concurrent missions

On e4796b33 with the new regression, the harness accepted all three offers together. Killing Vaasti left Crowley's count at zero. After one Guard kill, abandoning and retaking 1468 across a reload reset all four preceptors, retained one Guard credit and left the beacon objective incomplete. Neither dead enemy respawned on reacceptance. All 76 targeted checks and three additional Guard and migration probes passed.

## Set 7 · Normal play, Outpost Inferno access

- [ ] Walk the route from Fort Virgil past Camp Cato to Inferno without GM movement. Record stops and which paths were open.
- [ ] Enter together, check that the squad sees the same occupants and a separate group has its own copy. Step away from the door and back through it. Return to the squad, then have the leader leave first.

### Set 7 · Assisted play

No assisted run yet.

### Set 7 · Automated verification

DescentInfernoTests loads links 107 and 129 from the migrated World. It moves a leader and member toward each door in steps of at most one metre and processes the live link worker and map load. The member leaves and rejoins before the leader leaves. All six crossings used the expected maps and protected the arrival from an immediate return. The outsider lookup created a separate squad instance. The harness supplies squad membership directly. It does not exercise party invitations.

See the [floor survey](descent-research.md#inferno-route-and-abandonment-checks) for the candidate approaches. Escort behavior and full normal travel remain unverified.

## Set 7a · Normal play, Raging Inferno

- [ ] 1461. Accept from Captain Maddox at Antaeus Hollow. Record the route to Shaw at (-170, -113) in X/Z. The [Camp Cato bends](descent-research.md#inferno-route-and-abandonment-checks) cover the lower approach.
- [ ] Speak with Shaw. Verify the ten-minute timer starts here and expires cleanly on a separate attempt. Check that the two placeholder objectives stay hidden and two reinforcements follow. Test a second player taking the same route, abandoning and retrying. Check for stragglers and duplicate soldiers after relogging.
- [ ] Reach Richardson at (27, -299) before entering the door. Check that both followers disappear and one reward is paid. Test sprinting ahead separately.

### Set 7a · Assisted play

An isolated level 50 bot took the actual Maddox offer and used one GM teleport to Shaw, invisibility and immunity. From Shaw it walked to Richardson with both soldiers. The saved deadline was ten minutes from dispatch. The client saw objective 3 then 2 complete 54.47 seconds apart. Both actors moved more than 240 m and disappeared on the player's arrival. Last reported distances to Richardson were 14.26 m and 11.62 m. This confirms player-based delivery even when the soldiers trail behind. Richardson paid 6,900 credits and one Electric module 123167. The saved history showed one reward. XP gains and the initial approach remain unverified in normal play.

### Set 7a · Automated verification

The harness checked premature arrival, wrong contact, Shaw dialogue, reload, both followers on the walk in steps up to 1 m, cleanup, wrong receiver and single payout. A second test abandoned and retook the mission with another player's two followers present. The SQLite up/down/up comparison matched 29 tables (24 → 23 → 24 missions). An independent check rejected a substituted Shaw package and passed on restoration.

The 24-mission readiness survey recorded 91 walk rows. Shaw to Richardson passed. The giver to Shaw remained NOLEG, including a failed automated approach via waypoint 187. No normal pass claimed. The previous missing public farm exception for the personal 1561 encounter remains. MySQL execution and the full suite are open.

Rechecking with the sourced ten-minute timer exposed two regressions. Expiry and abandonment kept the private actors alive. Both now run the removal sequence on the timed failure transition. The retest waited fifteen minutes before Shaw, reloaded during the timed leg, checked the last millisecond and expiry, verified no payment and cleared the failed attempt for retry. The two-player test also passed with timed abandonment.

An additional route probe reached Shaw from Virgil's Resonator waypoint 299 via X/Z (-254, -161), (-278, -125) and (-304, 20). The outbound floor check passed 2,716 samples over 1,433 m at 0.6 m half-width. It passed within 3 m of possible draws from pools 531156, 820028, 531155 and 531157. Expect combat if using this approach. The reverse probe failed near (-268, -166) or farther west near (-659, -130) and (-678, -91) depending on the bend. The direct walk from Antaeus Hollow waypoint 211 ended early. Access to 299 and the full giver-to-Shaw route remain open.

The final targeted run passed 81 checks without skips. The additional route probe above is separate.

## Set 7b · Normal play, Inferno at the Outpost

- [ ] 1528. Accept from Richardson outside the gate. Check that the entrance marker appears on Descent. Enter with a squad and confirm the objective changes on arrival.
- [ ] Check that Kayle's marker appears only inside. Walk ten metres into the hall and talk to Kayle. Verify the four supplies, credits and XP, then check exit and reentry.

### Set 7b · Assisted play

A private level 50 bot resumed at Richardson from the 1461 save on a new isolated World. It used GM invisibility and immunity. It accepted Richardson's offer and walked through link 107 without a GM teleport. The server ignored two movement updates during transfer. The client received map 2163 before completion of objective 1 and activation of objective 2. Kayle's package 1791 completed step 2. The 17-second run paid 4,800 credits, two advanced med packs, two power chargers and four of each grenade once. Inventory and rewarded history matched. XP gain remains unverified on this capped character.

### Set 7b · Automated verification

The first two-map readiness run put the entrance marker inside the instance. Explicit map metadata corrected it. The status snapshot now shows the door on 2047 and Kayle on 2163. The harness called the arrival service after the map load, as the real transfer does. It checked independent acceptance, abandonment, retry, wrong dialogue, approach in sub-metre steps, reload, failed save and single payout.

82 targeted checks passed without skips. The 25-mission survey covered 94 walk rows on two maps with no failures. The 1461 approach still lacks a verified route. SQLite upgrade, rollback and reapplication matched 29 tables (25 → 24 → 25 missions). The independent check detected a wrong Kayle package and passed on restoration. MySQL execution and the full suite remain open.

## Set 7c · Tenacity

### Normal client

- [ ] 1505. Finish 1528 and take Tenacity from Kayle in a squad. Reach the lower chamber, clear all three attackers, approach Dockery, defeat Sarbuk and return to Dockery. Check the second player's credit, independent report and choice of one weapon. Check an early boss kill in another copy, return to the entrance and confirm reset.

### Assisted play

Pending. Resume from 1528 in an isolated copy. The harness directly positions actors and forces deaths. It cannot verify combat balance or travel.

### Automated verification

The default navigation path stops between regions at the Eloh corridor. The [route table](descent-inferno-route.csv) gives world X,Y,Z from Kayle to the attackers with shared endpoints repeated at leg boundaries. Each of ten legs was checked both ways against client geometry with 0.6 m lateral clearance. Sampling the entire line without stopping at leg boundaries found a floor gap near (661,-232) and knee obstruction near (516,14) in X,Z. Recheck both in play. The chamber walks between the attackers, Dockery and Sarbuk passed independently.

84 targeted checks passed without skips. Two characters took 1528 and 1505 in the same instance. The non-killer received credit for the attackers and Sarbuk and still had to report independently. Both combat orders, partial clear, early boss clear across reacceptance, reload, failed save, payout retry and all four selection indices passed. The two-map survey checked 98 walk rows with zero failures and one unresolved approach (1461). SQLite upgrade, downgrade to 01700 and reapply matched snapshots across 29 tables. MySQL migration generation was checked without executing a MySQL server.

### Set 7c · Entrance correction

01900 passed 84 targeted checks, including a walk from Kayle to the interior bend against the actual return link. SQLite upgrade, rollback and reapply matched all 29 tables. A separate probe passed the adjusted entry track and generated floor samples for the onward trip. The assisted 1528 replay from Richardson walked through 107, down the ramp and spoke to Kayle at his new position. Rewarded once. No normal pass recorded.

### Set 7c · Assisted completion on 01900

The private level 50 bot took 21 seconds for 1528 and 11 minutes 25 seconds for 1505. After reconnecting on 2163 it accepted at Kayle, walked the ten legs, cleared three soldiers, entered Dockery's report radius, defeated Sarbuk, returned to Dockery and walked the route in reverse through 129. No GM jump or teleport. The server ignored two movement updates entering and one exiting during map transfer. Both previously flagged stretches and the corridor passed in this sampled movement run. The server recorded rewarded history once each, 4,800 and 7,200 mission credits, one Pulse Chaingun (third choice) and a final save on 2047.

GM invisibility, immunity and four GM kills were used. This leaves XP at level cap, real-client collision, normal combat and the revised 02000 camp open. The harness separately checked Sarbuk after 50 seconds, the soldier group before and at the configured squad refill time and a new camp after closing an empty copy with simulated disconnect hold expiry.

## Set 8a · Interception and Betrayal

### Normal client

- [ ] 1503. Confirm Rogers offers Interception after 1528. Find Albright in the workstation room, check the approach marker and choose one reward. Confirm the correct Interception in the mission log.
- [ ] 1504. Take the letter, abandon and reaccept, relog and reach Dockery without accepting Tenacity. Watch for soldiers while standing at Dockery. Check package 1790, letter removal and all four reward stacks. Repeat alongside 1505, watch for the two groups pulling together and check each member's letter and payout.

### Assisted play

On 02000 the private level 50 bot walked 1528 → 1503 → 1504 with invisibility and immunity, reconnecting between missions. The four objective completions arrived in order. The three missions paid once each (4800, 7200, 4800 credits). The saved inventory had one rifle 11937, stacks 111234 ×3, 118816 ×3, 111020 ×6 and 45448 ×6, and no letter 111175. No GM kills or teleports on this run. XP at cap and hostile reactions remain unverified.

### Automated verification

The harness checked the 1528 gate, wrong receiver, 1 m discovery steps, reward preview, abandonment, reissue, reload, wrong speaker and flag, letter consumption and a failed save followed by a single payout. The two-map survey covered 102 walk rows. Shaw's approach on 1461 still lacks a verified leg. The new placement cleared both 1504 aggro failures. A wandering soldier sample 19.6 m from Dockery remains a risk against the 20 m readiness threshold and 30 m route target. Check with hostile AI active. The original 01900 approach passed through the soldiers directly.

87 targeted checks passed with no skips, including two-map readiness and sampled routes to Rogers, Albright, the revised assault and Dockery. SQLite upgrade, rollback to 01900 and reapply matched 29 tables. A deliberate flag 2 substitution failed the independent 1790/1 check and was rolled back. MySQL execution and the full suite remain open.

### Assisted Tenacity retest on 02000

A separate private run walked 1528 → 1505 through links 107 and 129. Three soldiers stood 3.5–10.4 m from the attack position. Sarbuk was 18.7 m away there and 5.7 m away at the boss approach. The three kills preceded the report to Dockery and Sarbuk's kill. Objective order, 4800 and 7200 credits, one Pulse Chaingun 12033 and the final save on 2047 passed. The level 50 bot used invisibility, immunity and four GM kills. Normal pulls, damage and XP remain unchecked.

## Set 8b · Power Grab

### Normal client

- [ ] 1502. Check the offer at Scout McCallister independently of 1528. Find three different Bane Generators. Verify the markers, powered effect, device visibility, use prompt and destroyed mesh. Confirm a direct shot does nothing and the counter reaches three only at the last distinct site. Try a different order with a late squad member. Reconnect, leave and re-enter, abandon and retake. Return to the scout, choose one armour reward and verify XP below cap.

### Automated verification

02100 passed 89 targeted checks with no skips, including the two-map survey and Power Grab walk probe. All seven new marker legs and three device positions passed. Across 109 walks the Shaw approach still lacks a leg and the Dockery risk remains. SQLite upgrade from 02000, rollback and reapply matched 29 tables. A deliberate substitution of argument 3 for device 2 failed the independent check. The shared indicator test allows name 243 only on 1502 rows 2–4 within Descent.

The harness checked wrong use argument, direct fire, stale device reuse, out-of-order credit, reload, closing the empty squad copy and restoring the scene in a new copy, abandon and retake, a late member finishing their missed site, full gear bag and inbox, failed save and retry. The first bag fixture filled the wrong category. Gear filler 3869 reproduced the expected refusal.

### Assisted play

Discarded one setup attempt that opened the prior isolated Albright save and could not take 1528 again. Corrected both private database paths and verified the open files. On fresh 02100 the level 50 bot used invisibility and immunity, walked through 107, finished 1528 and reconnected inside Inferno. It accepted 1502, used three separate 7334 devices with argument 1 and walked back to the scout without GM kills or teleports. The client received objective completions 2, 3, 1, 4. The aggregate and final site completed together. Both missions paid once, with 4800 and 7200 credits and one Mech helmet 33620 from choice three. The saved map was 2163. This leaves normal play and visual checks open.

## Set 9a · Into the Refuge

### Normal client

- [ ] 1553. Complete North's delivery and 1471. Confirm Merrick offers this briefing and Fortuna does not offer 1558. Use local pads 941→940, 939→938 and 937→936 to leave the quarters, then travel 303→305. Check the hostile approach to 303, waypoint discovery and the route without waypoints.
- [ ] 1558. Complete Kath's delivery and 1465. Confirm Fortuna offers this briefing and Merrick does not offer 1553. Check pads 939→938 and 937→936, then 303→305.
- [ ] For each route, check the exterior marker. Approach the lip, jump west and check the catch volume with normal movement and fall damage. Verify denial and safe recovery with a missing point, then retry. Check the landing, water, return volume and visibility of Hatch. Reconnect and verify the interior marker. Talk once, verify the stacks and XP below cap. Exit after control changes and rejoin the squad after recapture.

### Assisted play

Two private 02200 runs used separate copies of the same level 50 save. Seeded 1464, the matching prior mission and the delivery flag, started beside the giver and used invisibility, immunity and one GM move to the pit rim. The bot sent movement over the edge, used map link 820101 to enter a squad copy, walked to Hatch and completed package 1938. Each event log and save showed one objective completion for the selected ID, one reward, 4700 credits, two EMP Bombs, two Armor Chargers, four Cryogenic Grenades and four Incendiary Grenades. Both saved on 2156. This leaves the full approach, actual jump physics, normal combat and XP unchecked.

### Automated verification

The first runtime run exposed a missing exterior marker because the two contacts span maps. Explicit Descent scope restored the pit marker. Both variants now check the marker before entry and after an interior reload, delivery flag, abandonment, wrong contact, wrong reply, failed save and single payout. The transfer harness stepped over the lip in 1 m increments, denied each missing point with 34 held, admitted both members without 34, then proved exit after loss and re-entry into the same occupied copy after recapture.

The first readiness route via 187 failed near (326, -109). Both approaches passed the client floor using 303→305. The three-map report covers 115 walks, with the older Shaw leg and Dockery risk still open. **Sight-line exception for these two noncombat missions only.** The cover terrain blocked 127 of 239 nearby samples, above the 25% threshold. All 19 samples along the actual landing walk had clear terrain sight lines to Hatch in both directions at 1.6 m eye height. Recheck combat separately before adding enemies here.

SQLite upgrade, rollback to 02100 and reapply matched 30 tables. A deliberate flag 2 substitution on 1558 failed the independent check. Restoring flag 1 passed.

165 targeted checks passed without skips, including Descent, three-map readiness, shared map instances, secret passages and provider migration parity. MySQL execution and the full suite remain open.

## Set 9b · Sanctuary crossing (02300)

### Normal client

- [ ] Walk from Hatch to the western endcap. Step on pad 942, check the teleport effect and landing clearance from the projector, then walk to the Eloh Sanctuary vendor. Return via 943. Check that the landing does not immediately send you back and that two squad members remain in the same copy. Check return after disconnect.

### Assisted route test

A private bot reloaded the assisted 1558 save on 2156. The route took 77 seconds from Hatch through 942 to the sanctuary vendor and back through 943 to Hatch. The log showed one map load and exactly two local teleport packets. No GM jump, movement rejection or quest payout occurred. The saved position matched Hatch. The probe label 942 identifies the pad. This run does not count as a 1552 completion or a normal client pass.

### Automated verification

The harness walked both legs in steps of at most 1 m and checked the pad hold, acknowledgement, arrival, absence of an immediate return and squad copy identity. Both navmesh directions passed the static client floor with 0.6 m lateral clearance. SQLite upgrade from 02200, rollback and reapply matched 30 tables. Removing the reverse link failed an independent check, which passed again after restoration. The wider Refuge terrain exception for the lead-ins still needs a separate combat check.

103 targeted checks passed without skips, including local teleporter regressions, three-map readiness, the Refuge approach probes and paired migration checks. Full-suite and MySQL execution remain open.

## Set 9b · Race to the Finish · World 02400

### Normal play pending

- [ ] 1552. Enter from each lead-in, accept from Hatch, watch the drill pause, walk to pad 942 and confirm one Hatch crosses with you. Try the reverse pad and re-enter with a squad. Check visibility of each player's companion. Confirm one runner can abandon while another continues. Check the last runner restarts the drill. Time out, clear and retry. Speak to Ezekiel before expiry, then claim one of four choices. Check the inventory, XP and credit changes after reconnecting.

### Assisted runs

Private loopback, level 50, invisible and immune, using the previous assisted saves with seeded earlier history. The first 1558 run paid but left Hatch at the pad. The follower now rejoins across disconnected navmesh on 2156. The retest required Hatch within 12 m of Ezekiel before the conversation.

| Prior | Elapsed | Choice | Saved result |
|---|---|---|---|
| 1558 | 53 s | 3 | One 123262 and rewarded history |
| 1553 | 53 s | 1 | One 123277 and rewarded history |

Both retests stayed on 2156, crossed once to (-29, 11.96, 47), saw drill states 55 → 56 → 56 on arrival → 55, and recorded one objective, completion, reward and 9,600 credit increase each. The level cap limits XP verification to the harness.

### Automated verification

The harness checked the two lead-ins, offer choices, both directions of follower recovery, deadline reload, the last millisecond, timeout, retry, wrong response, delayed claim after a timely conversation, failed save and single payout. Two runners abandoned separately with drill state isolated by map copy. SQLite upgrade from 02300, rollback and reapply matched 30 tables. A 180-second clock failed the independent check.

Readiness passed the 1552 route through 942→943. The wider sample now includes Ezekiel, so the earlier terrain warning near Hatch still warrants a local check before adding combat. The 1461 approach to Shaw and 1504 soldier sample remain open. MySQL execution and the full suite remain pending.

All 133 targeted tests passed without skips, including the shared escort, teleporter, usable and provider checks.

## Set 10a · Choosing Sides · World 02500

### Normal play pending

- [ ] 1554. Accept from Ezekiel after 1552. Check one DNA sample appears. Abandon and reaccept. Leave via 943 and the Refuge exit. Travel normally to Howling Maw and inspect the two markers. On separate characters, walk from Gangus Outpost (213) to Sherk and from Moroyo Highlands Post (252) into the Gangus Forward Base bunker to Welling. Check the named officer takes the data. Confirm the other conversation closes and the hidden objective stays hidden. Claim by radio, reconnect and check one reward. Test with and without discovered waypoints.

### Automated verification

The runtime harness tested both choices with a map transfer and reload, missing prerequisite, abandon and reissue, premature claim, wrong officer and reply, and rejection of the other turn-in after reload. A failed reward save followed by retry paid exactly 75,000 XP, 4,800 credits and four stacks. Repeating the claim failed. SQLite 02400 → 02500 → 02400 → 02500 matched across 30 tables, including the original Welling spawn on rollback. Substituting Sherk's package for Welling's failed the independent check.

All 122 targeted regression checks passed without skips, including four-map readiness with the Pools exit exception below. MySQL execution and the full suite remain pending.

The generic route checker treats the alternative officers as consecutive stops and uses the Pools exit (link 71) as the first available arrival on 2051. That exit is within 5.4 m of a Miasma spawn sample. The mission never directs players through it. Separate waypoint paths passed the client floor at 0.6 m lateral clearance with 101 and 140 samples respectively. The largest step was 0.58 m or less and neither approach came within 60 m of a hostile pool after subtracting its radius.

### Assisted runs

Two initial client runs teleported directly to the seeded NPCs. After the location correction, both were repeated from the waypoint approaches on isolated loopback with earlier assisted 1552 saves, level 50, invisibility and immunity. Each accepted at Ezekiel, used GM travel to the waypoint location on 2051 and walked the remaining path without a movement correction.

| Earlier branch | Walk | Elapsed | Saved choice |
|---|---|---|---|
| 1553 | 213 to Sherk | 21 s | 1554001 = 1 |
| 1558 | 252 to Welling | 24 s | 1554001 = 2 |

Each log recorded one officer conversation, one radio completion, one reward and a 4,800 credit increase. The pre/post saves confirmed one rewarded history, no net extra DNA, three fragmentation grenades, one EMP bomb, three cryogenic grenades and three standard med packs. Both objective rows close on delivery. Check how this looks on the real client. XP was checked in the harness.

## Set 10b · Pretty Distraction · World 02600

### Normal play pending

- [ ] 1557. From Hatch, skirt the west side of the exit and follow the tunnels to the projector near (-127, 2, 1). Accept from the hologram with and without 1552 active. Backtrack to the Eloh door. Pass through the centre of the corridor without credit, then enter the side room near (-101, 11, 65). Check that the journal shows only the entry objective. Open neither, one or both personal reliquaries across different characters. Check the animations, squad isolation and return conversation. Reconnect and verify one payout.

### Automated verification

The harness checked the four reward choices, entry in 1 m steps, both reliquary orders, no use and one use, wrong argument, duplicate use, abandon, reload, failed save and single payout. Two squad members received distinct objects. Using another member's object failed and abandoning removed only the owner's objects. The initial test expected the player to remain outside at exactly 4 m. The inclusive boundary test passed after correction.

Readiness passed the walk in both directions and both use points. Class 10308 has no transition list for static verification. The harness tested argument 1 and the 200 → 201 state change. SQLite 02500 → 02600 → 02500 → 02600 matched across 30 tables. A deliberate reassignment of the area to map 2047 failed the independent check.

All 126 targeted regression tests passed without skips. The four-map readiness and migration export checks ran separately. MySQL execution and the full suite remain pending.

### Assisted playtest

The first automated approach from Hatch reached the exit cylinder and transferred to Descent before acceptance. The revised path and all six survey paths for 1556 stay at least 6 m from the exit centre. On an isolated level 50 save after 1553, the invisible, immune client walked to the hologram, entered the side room, opened both reliquaries with argument 1 and returned on foot in 2 minutes 26 seconds. No map changes occurred. Packets showed one visible objective and two separate objects changing to state 201 once each and becoming unusable. The character saved one rewarded completion and one Armor Piercing module 123147 (choice 4). Credits increased by 4,800. Zero XP was checked in the harness.

## Set 10c · Holding Point reinforcements · World 02700

### Normal play pending

- [ ] 1556. Verify two squad members can progress separately. Kill a soldier and watch for a replacement after 30 seconds. Try taking cover while another player is planting charges. Verify the last person taking cover ends the fight. Return through the tunnels after the blasts and re-enter the copy. Check 1552 and 1557 with a squad member doing 1556.

### Automated verification only

The wave harness supplied simulated 1556 journal states on a real squad copy. With no assignment, both pools stayed dormant. With an active runner, each supplied one soldier. In 21 cycles both pools remained empty for 29,999 ms after the kills and refilled at 30,000 ms. The base map stayed dormant. Taking cover while another member was active kept the soldiers present. The last member taking cover, leaving or abandoning withdrew the survivors. Re-entry restored the waves. Separate 1552 tests verified the escort identity, package and visibility changes on both branches.

Both exact spawn points passed the client floor and navmesh checks. All 21 and 11 walkable 8 m rays respectively had clear sight at 1.5 m. SQLite upgrade from 02600, rollback and reapply matched 30 tables. The independent check rejected a deliberate change to automatic spawning. The four-map readiness report still covers 34 enabled missions. No assisted or normal 1556 completion is claimed.

All 204 targeted regression checks passed without skips. The five follow-up checks included the expanded leave and re-entry case, Hatch visibility and the six site surveys. MySQL execution and the full suite remain pending.

## Set 10c · Holding Point · World 02800

**Automated checks.** The harness completed 1556 with public Hatch after 1552 and with the escort during 1552. It checked the prerequisite, wrong use argument, early dialogue, sample count, duplicate uses, reloads during both item stages, cover boundary, six final blast states, failed turn-in and retry, and the first and fourth weapon choices. Two squad members shared both soldiers. One could neither open nor get credit from the other's crate. Abandon removed only the owner's items and objects. The last abandonment withdrew the soldiers. Reacceptance restored fresh crates, one reference sample and both soldiers.

The SQLite 02700 to 02800 upgrade, rollback and reapply matched all 30 tracked tables. The independent check rejected a deliberate substitution of package 1940 for 1938. The refreshed cross-reference covers 35 missions.

**Walking checks.** Continuous sampling flagged knee-height obstructions on all six tunnel branches. The four-map readiness rerun checked each surveyed waypoint to the next in both directions with 0.6 m half-width and the ramp-floor checks enabled. All 489 branch segments and both approach segments passed. Adjacent branch endpoints coincide horizontally. The cover approach splits near (-178, 12, -66). This establishes a segmented route. Continuous movement, combat and visibility of the final effects in the game client still need testing. Neither object class supplies an independent client state chain. The earlier 1461 and 1554 route gaps and 1504 proximity risk remain.

**Regression run.** 131 of 132 targeted checks passed on the first run, with no skips. The only failure was the continuous route check described above. The separate readiness rerun passed with the segmented routes. MySQL execution and the full suite are pending.

**Assisted playtest.** In an isolated loopback copy, a post-1552 character took the public Hatch offer and completed 1556 in 3m09s using invisibility, immunity and 16 GM jumps. The bot used argument 1 on six crates and six charges, spoke to Hatch, walked across the cover boundary and claimed choice three. Packet checks confirmed counter slot 0 from one through six in each stage, objective order 1, 3, 2, 4 and single completion and reward calls. The credit change was 9,600. Saved history and inventory showed one reward, a Leech Gun (115842), and no net mission items.

**Normal playtest.** Pending. The assisted run bypassed combat and most travel.

## Set 11a · Sanctus Grotto access · World 02900

**Automated checks.** Two squad members entered through 820103. The leader died near the medic, received a single recovery option, revived at the entrance in the same copy, and stayed there until deliberately crossing the exit. Leaving and rejoining preserved the member's copy. Both players returned through 820104. The first harness run lacked the graveyard because the harness initialized teleporters before loading 1823. Loading the migrated row for that map resolved the fixture issue.

SQLite upgrade from 02800, rollback and reapply matched 30 tracked tables and retained all 35 missions. A separate check rejected a return link to 407 and a change of graveyard 595 back to a local pad.

**Geometry.** The client floor checker passed the exterior corridor to (-539, 630.63, 719) and the interior corridor to (355, 212.93, -134) in both directions at 0.6 m half-width with ramp checks. The direct navmesh return failed at (428.4, -164.9). Turn through (424, 235.6, -169) to clear the bend. The seeded Bowers position failed pathfinding from the medic in both directions.

**Assisted playtest.** No bot completion attempted for 1770.

**Normal playtest.** Pending. No normal route or mission pass claimed.

The five-map readiness and regression run passed 122 checks. Three focused migration and squad checks passed after the fixture fix. Existing route gaps for 1461 and 1554 and the proximity risk for 1504 remain. A separate grid survey reached (290, 201.56, -183) from the medic using individually checked segments in both directions. Check the interaction spot and sight lines before choosing a new Bowers location. MySQL execution and the full suite remain pending.

## Set 11b · Il Spiritu Sanctus Grotto · World 03000

- [ ] 1770. Accept from Ford, reach the entrance on foot and verify the marker changes on entry. Follow the medic route to Bowers and verify one payout. In a separate attempt let the ten-minute search expire and check the retry.

**Automated checks.** All 58 final targeted checks passed without skips, including five-map readiness. An earlier build saved the deadline but failed to expire the search and projected the exterior marker inside the Grotto. Giving the mission a scene on 1823 with an explicit exterior marker on 2047 corrected both. The tests pin the marker change, an untimed eleven-minute wait before entry, an active search at 599.999 seconds and failure at 600 seconds with no rewards. Death, revival, exit, re-entry and reload preserve the original deadline. A squadmate without the assignment gets no credit. Finding Bowers stops the clock. A failed debrief and retry pay once.

The 02900 to 03000 SQLite upgrade, rollback and reapply matched 30 tables. Independent checks rejected a 601-second deadline and incorrect stack sizes. The refreshed cross-reference has all 36 enabled missions. MySQL execution and the full suite remain pending.

**Route checks.** The direct exterior navmesh route failed knee clearance in both directions. All 391 surveyed exterior segments and 59 segments from the medic to Bowers passed client floor and ramp checks in both directions with 0.6 m half-width. The nearest exterior hostile pool centre was 31.9 m away with 4 m spawn radius. The earlier 1461 and 1554 gaps and 1504 proximity risk remain.

**Assisted playtest.** A level 50 character in isolated loopback used GM travel to Ford and one jump to the entrance approach, with invisibility and immunity. The bot took Ford's offer, walked into the instance and followed the full interior route through the medic to Bowers without movement corrections. The first objective completed on arrival, the second about 40 seconds later. Bowers paid once. A separate check of the packets, saved history and inventory confirmed 7,500 credits and the four expected stacks.

**Normal playtest.** Pending. The assisted run skipped most exterior travel and combat.

## Set 11c — Grotto machine groups (03100)

**Automated checks.** 176 targeted checks passed including migration parity, spawning, squad instances, targeting and five-map readiness. SQLite passed 03000 → 03100 → 03000 → 03100 with 36 missions, 30 tables checked and a clean quick_check. A substituted Predator failed the encounter check as intended. The readiness report retains two undeclared legs (1461 and 1554) and the 1504 proximity risk. MySQL execution and the full suite remain pending.

**Simulated journal.** In a two-player squad copy the machines stayed dormant until an active 1771 entry. Six hostile pair respawns passed the 120-second boundary. A squadmate completing objective 5 switched the wounded survivor without healing it or changing the base map. After journal removal the returning Stalker also targeted its hostile partner. This uses synthetic mission state. The actual console, immediate claim and mission flow still need integration tests.

**Assisted playtest.** Pending for 1771.

**Normal playtest.** Pending for 1771.

## Set 11d — 1771 claim timing

**Automated checks.** 149 targeted tests passed including mission architecture, progress, squad spawns and both Stalker regressions. The new test feeds the journal publication code synthetic snapshots. A batch containing a retired assignment and a validation-only call both leave the pools asleep. A matching console completion takes effect immediately. Setting the journal to Completed before the first spawn tick still produces two friendly Stalkers and two hostile partners.

**Assisted playtest.** Pending. The test simulates claim state and does not issue a reward.

**Normal playtest.** Pending. The three candidate shafts have terrain overhead in the extracted geometry.

## Set 11e — excavation shafts (03200)

**Automated checks.** 102 targeted tests passed plus the ramp probe and five-map readiness. The squad test entered each upper passage in turn, walked the lower tunnel and returned through the opposite shaft. All four transfers stayed in the same copy without immediate bounce or a 1771 assignment. SQLite passed 03100 → 03200 → 03100 → 03200 over 30 tables with quick_check. A deliberately crossed upper link failed verification. The existing 1461 and 1554 undeclared legs and 1504 proximity risk remain. MySQL and full-suite checks are pending.

**Client floor.** All four sites passed 49 samples each with 3 m overhead clearance. The lower tunnel, upper walk between shafts and valley (140, 163.44, -75) to south shaft passed both ways at 0.6 m half-width. The direct north return clipped a knee near (127, 162, -69). Use the south route for now. Navmesh movement alone missed this obstruction. The Bowers approach and valley exit also failed direct floor checks. The x 312 ramp has stacked surfaces at z -47.5 (171.08 and 163.47 m) and a second step near -38. No end-to-end route is verified yet.

**Assisted playtest.** Pending for 1771. The automated test starts in the valley.

**Normal playtest.** Pending for 1771, including combat, recovery and the actual client transfer.

## Set 11f — Bowers to south shaft

**Automated checks.** Eight targeted Grotto, Stalker and passage tests passed. DescentGrottoFloorTests checks 20 legs in both directions against client collision, including 0.6 m half-width, ramp steps, overhead clearance to 2.2 m and unwanted pad proximity. The endpoints match Bowers and pad 1002. The separate track export produced 1,165 sampled points each way, about 603 m. The closest approaches to machine pool centres 820048 and 820049 are 8.64 and 12.52 m. Combat could interrupt the walk.

**Assisted playtest.** Pending for this route. Verify actual server movement across the navmesh break and passage acknowledgement. The floor test does not send movement packets.

**Normal playtest.** Pending, including hostile pulls, return travel and death recovery.

## Set 11g — lower tunnel, ascent and recovery

**Automated checks.** 19 targeted tests passed, including both Grotto floor tests, squad transfers, Stalkers and movement checks. The new test connects both lower landings to the same loop and validates the walk in both directions. The southern approach stays at least 2.51 m from the north pad centre (trigger under 2 m). The surveyed route from the lower south pad covers about 699 m to the first monitor and 270 m to the operations console. The floor tests also check server collision and ground support on these walks and the Bowers approach using the Grotto cover mesh. These checks cover geometry only. The last database migration remains 03200.

**Assisted playtest.** Pending for 1771. No movement packets, console interaction or reward claim exercised this batch.

**Normal playtest.** Pending, including combat, the ledge return and recovery after death.

## Set 11h — Baneful Excavations (03300)

- [ ] 1771 Baneful Excavations. Enter the first cave after Bowers, decline and retry at the next cave. Investigate the valley. Enter a shaft and walk forward into the tunnel. Search the cave, clear the monitors and reach the operations centre. Disable the field, reprogram the Stalkers and claim one reward by radio. Repeat on the other route with a squadmate.

**Automated checks.** All four reward selections passed with 150,000 XP, 10,000 credits, the selected piece only and no second payout after reload. Tested early entry, wrong deck, reversed switches, wrong argument, premature claim, abandon and reacceptance. A second player shared both switches and claimed separately. A real pair of local transfers in the harness before acceptance allowed another radio offer on cave re-entry. SQLite upgraded 36 → 37 missions, rolled back to 36 and reapplied to 37 with 30 tables checked. Provider comparison, global coverage, indicator checks and mission load passed. MySQL execution and the full suite remain pending.

**Readiness exceptions.** The initial scan lacked the Set 11g cave legs. Adding them verified the walk. The generic radio check only recognizes an NPC or map arrival as recovery. The shaft test verified re-entry instead. Four seeded hostile pools overlap the climb. Pools 531640, 531641 and 531639 guard the three 10424 monitors in order. Pool 531638 guards the bunker. Treat these as expected fights and test them in normal play. Their existing level 27–28 Plateau templates are much lower than mission level 50. No spawn balance changes made. The unrelated 1461 and 1554 gaps and 1504 proximity risk remain.

**Assisted playtest.** Passed on isolated SQLite in 4m56s with invisibility, immunity and one GM jump to Bowers. The bot walked from there, accepted the first cave radio, investigated the valley, took the south shaft and followed the lower loop to both switches. Both accepted use argument 1. Packet order was 1 → 3 → 2 → 6 → 4 → 5. The radio claim paid once for choice 0. Verified one completion, one reward, 10,000 credits, one saved rewarded row and one extra 120571 with no increase in 120572–120574. Combat and the physical barrier remain unverified.

**Normal playtest.** Pending, including combat, alternate shaft, decline and recovery, and a return through the cave loop.

### Set 11i — Nothing But Nests preparation

- [ ] 1773. Test both landing offers, ten distinct sites, surviving spawners, queen discovery and kill, re-entry and a single payout.

**Automated geometry checks.** Twelve proposed 21805 mounts. Check the floor, roof, eight radial clearances and an unobstructed line from the shared walk on both collision meshes. The terrain height grid blocked every sampled ray underground. Verify creature sight and hostile pulls before relying on this route in combat.

**Assisted playtest.** Pending world rows and mission wiring.

**Normal playtest.** Pending separately.

### Set 11j — Underground combat preparation

**Automated checks.** Reproduced the actor sight failure before the fix. Verified clear tunnel sight and blocked rock, separate decks, surface ridge and missing ceiling controls. The isolated survey checked 64 angles at each of twelve proposed hive positions. All 768 samples landed on the lower deck with sight to a player on the nearby path. These checks use actor positions and the hatch placement function. Actual hatch, chase, damage and rearm still need verification.

**Assisted playtest.** No new run. Repeat the 1771 route with 1773 after seeding the hives.

**Normal playtest.** Still pending, including pulls from both approaches and combat balance.

### Set 11k — Nothing But Nests world rows

**Automated checks.** In an isolated Grotto squad copy, twelve spawners loaded. Walking distance was simulated by moving the harness player. A nearby intact hive produced two soldiers on the lower floor and stayed at rest while they lived. After their deaths it produced two more. Destruction stopped the next brood through the rearm window. The queen spawned within 2 m of her candidate point. SQLite upgrade, rollback and reapplication matched across 32 tables. SQLite and MySQL migration operations matched for all 34 Descent pairs. MySQL execution remains pending.

**Assisted playtest.** Pending the 1773 objectives and payout. Include a repeat of 1771 with the new enemies present.

**Normal playtest.** Pending separately. Check overlapping pulls, soldier and queen damage, nest durability and whether the route stays viable after a wipe.

### Set 11l — Nothing But Nests 1773

**Automated checks.** Tested both radio entries, the 1771 shaft objective alongside the 1773 offer, a missed offer followed by another shaft transfer, wrong deck, early queen kill, ten of twelve distinct hives, a repeated site after journal reload, an extra GM hive, late squad credit, abandonment and reacceptance. Tested a squad with a 45-minute respawn clock at 44 and 46 minutes after a pre-accept clear. All four choices paid 150,000 XP, 10,000 credits and the selected item only. Reload blocked a second claim. SQLite up, down and up again matched across 32 tables.

**Assisted playtest.** Pending on 03500. Check actual shots against hanging targets and the queen on the way to the 1771 switches.

**Normal playtest.** Pending separately. Include overlap between hive pulls, the lair approach and recovery after a wipe or a late offer.

**Readiness.** The 38-mission scan initially missed the queen's region. Using the Grotto arrival and the verified upper walk from Bowers to the shaft connected the lower legs to the entrance. All eleven queen pool polygons passed floor and route checks. Two exceptions remain documented. The queen is an expected hostile on 1771's walk. The 1773 radio has no NPC or map-arrival fallback, but the alternate landing test verified a repeat offer after local transfers.

### Set 11m · Joint 1771 and 1773 run on 03500

**Assisted only.** Isolated SQLite, invisible and immune, 18 GM jumps. The first run finished 1771 but mistook an ammunition change at hive four for objective progress. Nine hives and the queen did not pay 1773. Switching to the mission counter fixed that. A shortened retry paid 1773 but skipped the valley trigger, leaving 1771 objective 1 active. Neither control advanced it.

The corrected route accepted both radio offers via the south shaft. Twelve weapon hits took the first hive from 600 HP to zero. GM commands finished nine more hives and killed the queen. All ten increments arrived in order. 1773 completed 3 → 1 → 2. 1771 completed 1 → 3 → 2 → 6 → 4 → 5 with use argument 1 at both controls. Each radio claim rejected an empty selection before accepting index zero. Packet and persisted character checks confirmed one completion and reward each, two 10,000 credit payments and one each of 120575 and 120571 with no alternative choices added.

**Normal playtest.** Both remain pending. Verify hostile pulls, hive and queen combat, field approach and both claims without jumps or GM help.

### Set 11n · Grotto barriers

**Automated checks.** 58 passed including the local navigation probe. The excavation walk toward the fallen statue crossed the Bane sheet. The bridge walk toward the temple crossed the cavern door. In a separate polygon traversal, splitting connected walkable polygons at each closed sheet prevented reaching the destination in region 165 (statue) and 131 (door). Restoring the connections reached both destinations. This checks local walking routes, excluding jumps and transfers between disconnected regions.

The squad tests checked placement only on the copy, repeated initialization, movement and shots in both gate states, sealed targets, shutdown before targeting, returning-member history and opening the door only on the sixth correct word. Puzzle input came directly from the test. Actual pedestal interactions remain pending.

**Assisted and normal playtests.** Neither run for the new barriers. Check collision and visual alignment from both sides, a squad member already in view at shutdown, late arrivals, and the complete hidden path. A half-metre floor survey found a possible climb over the broken colossus toward the western cave. The candidate crosses surfaces outside the navigation mesh and needs body clearance and slope checks before use.

### Set 11o · Pedestal interactions and partial ascent

**Automated only.** All 100 targeted regressions passed. Both squad members used class 10202 through object requests. Check six distinct instances, no duplication on repeated placement, pre-shutdown refusal, argument 3, 7 m range, moving away during windup, an already lit word, an incorrect third word and replay after solving. The wrong word must clear both prior states. Only the sixth correct word opens the door.

The 548-point western cave candidate failed 56 individual legs at 0.6 m half-width. A quarter-metre floor search instead found a partial line from (−8,176.50,−55) across the colossus to (−53.25,204.75,−52). The continuous forward floor check passed 114 samples with slope, step, knee, chest and head checks including both sides. Extending directly toward the torch failed at 56°. The remaining cave approach, return route and connection to the bridge are unverified.

**Assisted and normal playtests.** Neither performed for this batch. Verify the climb in motion, pedestal selection and visible state resets for both clients, including a member arriving after partial progress. Wrong words still need holograms.

### Set 11p · Wrong-word encounter · 28 December 2026

**Automated only.** Seven bridge and squad tests passed. The wrong pedestal request reset two lights and created two hostile Gunners with the user's character on their hate lists. No guards appeared on the template or after correct words alone. Repeated mistakes left the wave intact, including after one kill. Killing both allowed a new wave at 120 seconds and held it back at 119,999 ms. Both spawn points passed client floor and headroom checks, with paths, sight and shot range to all six interaction positions.

Another 62 checks passed including migration parity, attack animations, Descent pins and script export. Generated SQLite up, down and up scripts matched the initial and reapplied snapshots across 32 tables with 38 missions. SQLite integrity passed. MySQL execution remains pending.

**Route survey.** The quarter-metre western search could not connect the verified ascent to the cave at (−97,200.66,−165). Allowing downward steps to 2.4 m also failed to reach the nearer region 17 shelf. Floors near (−81,196.43,−73) lie several metres below that shelf. No transfer or marker inferred from this result.

**Assisted and normal playtests.** Neither performed for this encounter. Check the gun model and shot, simultaneous squad input, threat, wipe recovery and the frequency of additional waves. Keep normal combat separate.

### Set 11q · Protector chamber · 28 December 2026

**Automated only.** 63 data checks passed, including SQLite and MySQL operation parity, attack animations, rollback and export. Generated SQLite scripts upgraded, rolled back and reapplied across 32 compared tables, with integrity checks and 38 missions. MySQL execution remains pending.

20 targeted Grotto checks passed. The chamber stayed empty before shutdown, after a mistake and after five correct words. The sixth brought one Elder and two Gunners into the squad copy on the spawn tick. The bridge guards remained outside this pool. Killing the Elder and one Gunner left one survivor through 46 simulated minutes. Killing the last Gunner recorded the clear. The pool stayed empty at 44 minutes and returned together at 45. Using the Function shrine twice from (254,170.93,−284) with argument 6 gave one Logos. This tests shrine acquisition independently of 1772.

Both directions of the inner approach from (201,172.09,−284) to the shrine approach passed 107 floor samples each at 0.6 m half-width. The pool disc intersects one navigation polygon in region 131. Its sampled approach and clearance passed.

**Assisted and normal playtests.** Neither run for the Protector. Test a wipe, re-entry, boss attacks, a guard killed last, a late arrival and the shrine after a clear. Check that the rear exit is reachable.

**Western gap survey.** The route via navigation region 1 fails clearance at both tested seams. The walk from (−55,204.65,−53) to (−62,204.46,−59) passed, as did the walk from (−63.75,200.29,−69.5) to (−70,200.3,−73). Between these legs the ground drops 4.17 m across 10.64 m horizontally. Sampled arcs across the gap cleared the collision geometry. Actual jump speed, landing, the earlier link from the torch approach and onward travel remain unverified.

### Set 11r · 1772 The Secret of Sanctus Grotto · 28 December 2026

- [ ] 1772. Play through Bowers, the hidden path, temple and rear exit. Confirm markers, puzzle, all three enemies, prior Function ownership, wipe recovery and single payout.
- Assisted play remains pending. Earlier assisted 1771 and 1773 results do not cover 1772.

**Automated only.** On isolated SQLite 03800 the harness moved in 1 m increments across area boundaries and repositioned between them. It supplied 1771 history and puzzle inputs directly. Both closed gates withheld credit. Killing the Elder first left both guards required. Function shrine use advanced the objective. Abandon and reaccept after clear recognized both existing facts. All four choices passed failed-save recovery, payout, reload and duplicate rejection. The mission now references 820054 as a public spawn. The 11q squad timer result is superseded. With one guard alive the group stayed depleted. After the last death it remained empty at 119,999 ms and refilled at 120,000 ms.

**Readiness remains open.** The 39-mission scan reported four failures on 1772. Three walks lack continuous evidence from Bowers to the colossus, from there to the bridge and from the rear stairs back to Bowers. The pool scan considers only zero-radius stops and arrival for region connectivity, leaving region 131 outside that set. A separate client-floor walk checked the sole spawn polygon from the anchor through (242.6,171.13,−280.4) to the shrine approach. Eleven measured paths passed both directions with 0.6 m lateral clearance from the bridge at (30,176.06,−286) through the chamber and up to (352,212.31,−190). This does not prove a continuous playable route. Earlier missing legs on 1461 and 1554 and the 1504 aggro risk remain.

**Migration and regression checks.** The first upgrade failed a foreign key when an action referenced the next objective before it existed. Creating the objectives first fixed it. SQLite upgrade, rollback and re-upgrade reproduced 39 → 38 → 39 definitions and identical snapshots across 32 tables. A deliberate substitution of 403 for Function 402 failed the trigger check. The correct pin passed. The combined run passed 74 tests including paired provider operations, migration, inventory, indicator and Grotto cases. Actual MySQL execution and the full suite remain pending.

The rear path continues from (352,212.31,−190) to (352,212.58,−172). A separate walk from (352,199,−164) joins the entrance route at (328,202.68,−169). The drop between those two walks needs verification before using it as a shortcut.

### Set 11s · 1772 late squad entry and rear shortcut · 28 December 2026

**Automated only.** 22 Grotto regression cases passed on 03800, including three new two-player cases. The first player solved the puzzle, cleared 820054 and acquired Function. A late member taking 1772 from Bowers received credit for the still-empty chamber. If the group refilled before objective 5 activated, the member needed a new clear. The first test checked too soon. The spawn worker publishes the clear on its next pass. After that pass a present member advanced, while a member outside stayed on 5 until the arrival hook ran back in the same copy. All three required personal shrine use and reached the return and payout offer. These tests reposition between area approaches and simulate departure and arrival. They do not cover a wipe, a replacement copy or a full client transfer.

- [ ] Assisted run in an isolated client. From (352,212.31,−190) approach via (352.8,212.73,−182), then jump north from (353,212.69,−172.5) toward (353,199,−164). Record collision, health and landing. Check the walk via (352,199,−164) and (328,202.68,−169) to Bowers.
- [ ] Normal play remains separate. Verify without repositioning or immunity and record the actual route, fall damage and turn-in.

### Set 11t · Protector recovery · 28 December 2026

**Automated only.** Both 03800 scenarios accepted 1772 first, finished 1771 through the radio and switches, reloaded the journal, used all six pedestals and killed the Elder first. The harness repositioned between objective areas and used 1 m steps at the 1772 boundaries.

- With two players dead at once, hospital 595 offered the entrance. Both revived in the same copy at (438,234.95,−168). The chamber stayed open with two Gunners remaining.
- After exiting, simulating expiry of the empty copy's hold, closing it and reloading the journal, the replacement copy restored field access from 1771. Stalker targeting and puzzle progress reset. The chamber stayed empty until the puzzle was solved again, then all three enemies spawned.
- In both runs objective 5 remained active until the surviving group was cleared. The player then collected Function, triggered the exit and return and received the selected Bowers reward.

- [ ] Assisted client check of actual combat deaths, revive, re-entry and encounter state.
- [ ] Normal play and payout without assistance.

**Regression and route checks.** 32 Grotto cases passed. The final focused run passed 13 Secret and Stalker cases, including the measured field crossing in both directions before and after shutdown and the uphill objective boundary. The 39-mission readiness scan now accepts the Bowers-to-statue walk. All 1,013 declared legs passed. Three findings still fail on 1772, covering the Protector region, the walk from the statue to the bridge and the rear return to Bowers. The direct descent from the 1771 switch to the valley also needs independent investigation.

### Set 11u · Western approach and bridge discovery · 28 December 2026

**Automated only.** On 03800 both recovery tests reproduced premature credit for objective 2 by moving from x=85.5 to 86.5 at y=162.65, z=−286. The new 03900 checks use measured steps of at most 1 m at the western tunnel, under the bridge, on the deck at y=167.10 and through the solved doorway. The harness repositions between these sections.

**Readiness.** The new western sections add 107 floor samples to the torch and launch ledge and 752 from the landing through the cave to the bridge. All 1,025 declared walking sections passed. Three findings remain on 1772. The scanner still cannot join the two walks across the western gap or the rear drop. The Protector pool remains outside the regions reached from zero-radius stops. Keep the separate chamber floor result from 11r.

- [ ] Assisted client run on an isolated copy. Check the western jump with low Sprint and Hazmat armor, then Motor Assist and higher Sprint. Record takeoff, landing, any damage, route back after a miss and the first marker that advances.
- [ ] Normal play from Bowers through the hidden approach and temple without assisted movement or combat. Record the equipped armor and Sprint rank.

**Verification.** Both 03900 recovery scenarios ignored the underside and awarded entrance discovery on the deck. The initial regression run exposed an assertion expecting one reconstruction note per mission. It now checks both notes on 1772 and keeps the single-note requirement elsewhere. The reruns passed 94 mission and migration cases plus five global and geometry checks. The SQLite upgrade, rollback and re-upgrade compared 32 tables. The deliberately incorrect 3 m pin failed. Fresh and upgraded databases matched across 19 mission tables. Actual MySQL execution remains pending.

### Set 11v · The Secret of Sanctus Grotto 1772 · 28 December 2026

**Assisted only.** Isolated SQLite 03900, scripted client, slot 3 with 1771 completed. Used invisibility, immunity, GM teleports and three GM kills. The first run (20261228-082614-A, 15 teleports) finished the mission but logged a collision near (−17,181,−50) during a straight-line approach. The server allowed that step in log mode. The bot also printed six misleading no-change messages. The event trace showed one ForceState(56, 0) per pedestal in solution order. The objective changes on entering the opened doorway.

**Assisted retest.** On a fresh copy of the same starting save, run 20261228-082907-A used the measured statue climb and a single use request with argument 1 at each pedestal. It also walked the two sections between the targeting switch and valley, teleporting across the drop. The server logged no movement collision on the retest. The bot used 17 teleports in total.

Both packet traces show 1 → 3 → 2 → 4 → 5 → 8 → 7 → 6, six distinct lights, then one reward. Each isolated character database shows Function 402, one rewarded 1772 history row and one selected item 120579. The mission credit packet was 12,500 in each run, separate from 8 and 17 combat credits respectively. The level 50 character remained at 103,410,000 XP. These runs cannot verify the uncapped XP gain.

**Automated checks.** 33 focused checks passed. Both squad clients received resets for precisely the two lit objects after a mistake, then one immediate light change for each correct input. Reusing the solved puzzle emitted no additional light change.

- [ ] Normal play remains open. Test the targeting ledge, western gap and rear exit with actual client physics, normal combat and no GM assistance.

### Set 11w · Database tests · 28 December 2026

**Automated only.** Three focused tests passed with MySQL enabled. Both engines checked 39 enabled mission IDs, 118 indicators and the 1772 bridge area before rollback and after reapplication. The intermediate steps check restoration through the last Abyss migration.

To repeat, use a disposable private MySQL 8.4 instance with passwordless root restricted to its Unix socket. Set RASA_DESCENT_TEST_MYSQL_SOCKET to the absolute socket path and run the following from the repository root.

```sh
dotnet test src/Rasa.Test --filter 'FullyQualifiedName~DescentMissionTests|FullyQualifiedName~DescentMySqlTests'
```

The MySQL test creates and drops its own unique world database. Without the variable it reports inconclusive. A scratch expectation of 3 m failed against the actual 2 m bridge extent. Restoring 2 m gave two passes and the expected MySQL skip without the socket. No assisted or normal playtest ran in this batch.

### Set 11x · Raging Inferno 1461 · 28 December 2026

**Automated checks.** Seven focused checks passed, including a scratch obstruction probe. The client-floor test checks 0.6 m half-width, ramp transitions, server support and server collision both ways. The five-map audit now accepts 1461 via 211 to 361. All 1,027 declared legs passed. The overall audit still fails on the 1772 pool and two walks. The 1554 arrival still lacks a verified route. No new assisted or normal completion.

- [ ] With both waypoints available, walk west from Maddox via X/Z (98.8, 587.8), climb the ramp through (104, 604) and use Antaeus Hollow 211 to Camp Cato 361. Follow the [surveyed bends](descent-research.md#set-11x--maddox-to-shaw--28-december-2026) via (−301.5, −270.9), (−335, −205), (−410, −177), (−380, −171), (−254.8, −161), (−278, −125) and (−304, 20) to Shaw. Check the timer starts at dispatch. Test travel without discovered waypoints separately.

### Set 11y · Choosing Sides 1554 · 28 December 2026

**Automated checks.** Ten focused checks passed on the final batch, including both officer choices through server wormhole selection and reload, the Shaw and Gangus floor tests, and a separate probe reproducing the Pools obstruction. All four Howling Maw walks passed both directions at 0.6 m half-width with ramp, support and server collision checks. The five-map survey passed all 1,031 declared legs with no missing legs. The overall survey still fails on the 1772 pool and two walks. The 1504 proximity risk remains. No assisted or normal playtest ran in this batch.

- [ ] Leave the Refuge with the DNA sample and travel to Fort Virgil. Use wormhole 406 to reach Gangus 346. Verify both markers and walk to Sherk on one character.
- [ ] On another character walk from 346 to 213, travel to discovered 252 and enter the bunker to talk to Welling. Verify inventory, the exclusive choice and the single radio reward. Check travel without discovered waypoints separately.
- [ ] If arriving from Pools instead, check the pull near link 71 and find a safe route past X/Z (739.4, 595.5). The wormhole route does not cover this arrival.

### Set 11z · The Secret of Sanctus Grotto 1772 · 28 December 2026

**Automated only.** A scratch expectation of 48 grid positions failed against the actual 49. After restoring the count, all 18 focused tests passed, including the Protector, Grotto floor, Secret and migration tests. Both the individual walks and the combined sweep passed. Keep the whole-route finding open until the chamber can be reached from outside.

**Isolated client preparation.** The tester launcher passed its shell syntax check and all 35 offline controller tests passed. A private authenticated Xvfb display ran at 1280 × 800 with TCP disabled and was stopped. The loopback-only network namespace check passed separately. For the next session follow the tester repository's tools/real-client.md with the muted test profile and private server copies on that same isolated network. No game or server started in this check. No assisted or normal completion.

- [ ] Verify both jumps and the targeting drop on the client. Record armor, Sprint rank, landing, health change and every assisted reposition. Repeat the full route without assistance before marking normal play complete.

### Set 12a · Assisted real-client movement · 28 December 2026

**Assisted only.** A muted private client entered Grotto through 820103 on a loopback-only network. The level 50 GM wore Mech armor, had Sprint rank 1 and did not activate Sprint. Each trial used a teleport to the run-up and GM invisibility. The isolated test character also had unrelated quarantined Ashen assignments. No quest completion was tested.

| Section | Result | Health observation |
| --- | --- | --- |
| Western gap | One short landing below the route, then three crossings | The miss logged 6,793 environmental damage despite GM immunity. For the last crossing immunity was off and sampled health remained 20,000. |
| Rear jump | Reached the lower passage. Repeated after an interrupted recording. | Immunity off. The final run showed 20,000 before, during and after the jump. |
| Targeting drop | Walked off the ledge to the lower floor | Immunity off. Health was 20,000 before and after. |

No damage message appeared for the successful trials. The tester had accelerated health recovery. Sampled readings do not establish that a normal character takes zero damage. See the [movement notes](descent-research.md#set-12a--real-client-movement-samples--28-december-2026).

**Build and verification.** The private 03900 kit used a scratch Game DLL (SHA-256 prefix 8dd74582bcbd) with an extra ApplyShutdown call in GrottoStalkers. The movement trials did not exercise mission progression. The first 32 checks passed. After synchronizing the scratch source with the branch, 30 overlapping checks passed including the recorded landings, Stalker, Secret and fall damage tests. The private kit now contains the rebuilt DLL. The client, servers and display have stopped.

- [ ] Repeat on the synchronized build with Hazmat and Motor Assist armor and different Sprint ranks. Check normal health and recovery, then test the continuous mission route. Leave all three global readiness findings open until the route is verified.

### Set 12b · Assisted armor trials · 28 December 2026

**Assisted real client.** Two muted, loopback-only sessions on 03900 with the synchronized Game DLL (SHA-256 prefix 167ec6d390bc) used the same level 50 GM character from separate copies. Both entered through link 820103. GM positioning, invisibility, modified equipment and skills, and a spawned hologram killed by GM command to fill adrenaline make these assisted trials. The client confirmed immunity off before the crossings. Both sessions stopped.

| Configuration | Western jump without Sprint | Western jump with Sprint | Rear jump without Sprint | Targeting drop |
| --- | --- | --- | --- | --- |
| Motor Assist, Sprint 1 | −62.82, 200.84, −71.93 | −62.70, 200.55, −73.86 | 353.72, 199.01, −164.63 | 113.21, 161.37, −69.67 |
| Hazmat, Sprint 5 | −62.88, 200.90, −71.07 | −62.76, 200.69, −72.93 | 353.72, 199.01, −164.66 | 113.23, 161.28, −69.32 |

Landings are X, Y, Z. The western starts were (−63.75, 204.21, −57). With Sprint active, jump after 0.32 s and hold forward for 1.94 s total in Motor Assist, or 0.26 s and 1.55 s in Hazmat. These are recorded inputs. Timing can vary. Each crossing showed 20,000 health in the sampled readings with accelerated recovery. An unrelated GM setup teleport to (12, 227, −113) caused a fall and a 20,000 environmental damage message. Avoid that setup point.

**Automated checks.** 48 focused checks passed for personal waypoints, shafts, movement and Sprint. Five overlapping checks passed with the new landing traces, including the corrected waypoint ID check. The original full suite is running on an earlier revision and has reported the old ID assertion.

- [ ] Walk the complete route with 1772 active and record the actual jumps, damage, puzzle, encounter, shrine and return in the same copy. Verify normal play separately. None of the eight individual crossings counts as a mission completion.

### Set 12c · Bowers to the western jump · 28 December 2026

**Automated only.** 22 Grotto floor, Secret and Excavations checks passed. The harness accepted 1772, finished 1771 through the switches, checked the field was down and repositioned once at Bowers. It then fed consecutive outbound floor samples to the mission service through the valley and past the colossus to the western run-up. Objective 1 advanced to 3. Both walking directions passed clearance, support, collision and passage checks.

- [ ] Walk the approach and cross the gap in the same private client session with 1772 active. The harness stops before the jump. No new assisted or normal playtest.

**Migration regression.** All 10 StandingSpawnHeightTests passed after checking six relocated pools at their current coordinates and retaining the historical height checks. The older full suite requires a fresh run after final changes.

### Set 12d · Assisted approach and western jump · 28 December 2026

**Assisted only.** Isolated SQLite 03900, scripted level 50 Hazmat character, Sprint off, invisible, with 1771 completion copied into the test history. Entered via link 820103. Two GM teleports in this run.

1. Positioned at Bowers, accepted 1772 through his dialogue and walked down the east ramp and across the valley. The move to (301, 179.43, −98) stopped short twice. Continuing to (305, 178.81, −98) worked. The client completed objective 1 on the climb and offered 3. At the colossus, a jump from (−15.12, 181.94, −46.96) at yaw 270 reached (−22.10, 184.60, −47.80). Walking the next steep seam failed near X = −37. Backing out and trying to return to the ledge dropped the character to Y = 178.77 with 4,477 environmental damage despite the initial GM immunity setting.
2. Repositioned at (−31, 191.6, −45.75). Walked to (−35.39, 195.01, −41.86), used yaw 253 and jumped 0.10 s into 0.85 s of forward movement. Landed at (−38.42, 197.91, −42.63) and walked to the run-up. Turned immunity off and confirmed 20,000 HP. From (−63.55, 204.24, −57.19), yaw 180, jumped 0.43 s into 2.2 s forward and landed at (−64.47, 200.71, −71.55). The tunnel walk stopped at (−88.65, 204.80, −126.73). Going via (−91, 204.8, −132) cleared it.
3. Continued through the tunnel via (0, 181, −292). The journal advanced to 2 on the approach and to 4 on the bridge. Stopped at (99.82, 167.10, −286) with 20,000 HP. The saved journal confirmed 1, 3 and 2 completed and 4 active. No further GM positioning after the recovery ledge.

**Automated checks.** 16 floor and Secret tests passed. The harness combines sampled walks with the recorded western jump and verifies objectives 3, 2 and 4 become active in order. The real client needed extra jumps on the climb.

- [ ] Repeat from Bowers using both climb jumps without the recovery teleport. Continue through the puzzle, encounter, shrine and rear exit. Normal play remains unverified.

### Set 12e · Assisted climb and temple approach · 28 December 2026

**Assisted only.** Private SQLite 03900, scripted level 50 Hazmat character without Sprint, 1771 completion copied into the test history, invisible, initial immunity disabled before the western jump. One GM teleport to Bowers before acceptance. No recovery teleport.

- Reissued the walk toward (305, 178.81, −98) after three short stops. Completed objective 1 on the uphill approach. The previous statue detour slipped off. Walked back via the field and (2, 172.3, −64), then climbed back to the turn.
- From (−16.94, 181.72, −51.50), yaw 301, jumped 0.07 s into 1.18 s forward and landed at (−22.05, 184.56, −48.06). From (−35.44, 194.99, −42.04), yaw 253, jumped 0.10 s into 0.85 s forward and landed at (−38.58, 197.89, −42.85).
- From (−63.73, 204.20, −57.03), yaw 180, jumped 0.43 s into 2.2 s forward and landed at (−64.64, 200.63, −71.30). Used the tunnel detours at (−91, 204.8, −132) and (0, 181, −292). Reached the bridge with 1, 3 and 2 complete and 4 active.
- From about 4 m toward the centre line the client rejected Function, Through and Choice as out of range. The helper still printed “used”. Retried Neph, Function, Through, Control, Not and Choice from about 3 m. Six use completions (80, 1) arrived. Walked through the gate and received objective 5.
- Three GM kills. The journal stayed on 5 after killing the Protector first and one Hologram, then advanced to 8 after the last Hologram. Starting at X = 254, the client stepped to (257.00, 171.18, −283.99) to use Function. Completion (80, 6) arrived about 11 seconds after windup. Walked via (270, 170.93, −282) and the rear corridor to objective 6.
- Rear jump from (353.00, 212.42, −175.97), yaw 0, Space after 0.43 s and 1.71 s forward. Landed at (352.54, 199.01, −168.45). No damage message observed. Health readings before the rear climb and after landing were both 20,000 with accelerated recovery.
- The direct return from (328, 202.68, −169) stopped beside the torch at (323.6, 203.9, −174.7). Backed out to (329.43, 202.68, −172.70), targeted (329, 204, −184) then Bowers. All eight objectives completed. Turned in to the same Bowers entity at 09:40:37. The client showed mission completed, SQLite showed one rewarded history row and inventory contained choice 1, template 120579.

**Automated checks.** 16 floor and Secret tests passed with the two recorded climb traces and 5 m pedestal approaches. Reran both affected tests successfully after changing the approach to 3 m to match the successful client pass. The harness simulates kills, verifies Function use from the floor and follows the rear corridor to objective 6.

- [ ] Verify normal play, especially combat and the wrong-input guards. Test late acceptance, wipe and replacement copy in the private client.

### Set 12f · Automated return and zone audit · 28 December 2026

**Automated only.** Replayed the rear ramp, the Set 12e jump and the lower passage to Bowers after the temple sequence. The mission stayed incomplete before the final walk. Turn-in from the sampled floor awarded 150,000 XP and 12,500 credits. A second claim failed without changing totals. Reload found one reward item 120579.

**Local readiness audit.** All 39 missions, 158 route segments, 1,040 walking legs, two forward jump traces and 16 pools had zero failures. The scratch audit used the ten Set 12d western samples and twelve Set 12e rear samples as directed edges after checking endpoint support, sample spacing and client and server obstruction. The western jump connected regions 25 to 17 and the rear jump connected 1216 to 809. Both previously disconnected 1772 segments now traverse their respective crossings. Pool 820054 went from 100% to 0% outside reachable regions. The same eight accepted findings and one risk remain, including the 19.6 m approach to pool 820038 on 1504. No new exceptions.

- [ ] Verify the adjusted rear turns in the client. The jump and turn-in evidence comes from earlier assisted play. No new assisted or normal playtest.

### Set 12g · Assisted rear route and targeting ledge · 28 December 2026

**Assisted movement only.** Isolated SQLite 03900, invisible level 50 Hazmat character without Sprint. Disabled immunity before walking. Two GM teleports, one to each starting point. Neither route needed further positioning. No quest acceptance, switch activation or combat in these checks.

- **Rear return.** Started at (351, 185.81, −265). Used both revised turns via (351, 195, −234) and (350.75, 212.003, −208.5). At (353.00, 212.43, −176.03), yaw 0, jumped 0.43 s into 1.71 s forward. Landed at (353.71, 199.01, −164.81). Walked via (328, 202.68, −169) and (326, 203.56, −178). Reached Bowers at 0.2 m without getting stuck by the torch.
- **Targeting ledge.** Started on the floor at (114, 178.12, −141.5) near console 10422. Walked to (113.53, 173.43, −73.07). At yaw 0 held forward for 0.55 s without jumping. Landed at (113.76, 161.37, −69.40) and walked back to the valley junction at (114.92, 161.90, −72.92).
- All five health readings were 20,000 with accelerated recovery. No environmental damage message appeared. Normal fall damage and hostile pulls remain unverified.

**Automated checks.** Eight landing, cave route and Excavations checks passed. The new targeting trace connects the two walking legs through a forward drop.

### Set 12h · Assisted 1772 return and replacement · 28 December 2026

Isolated loopback protocol client, level 50, GM teleports and kills. Only the disposable server used an 18-second empty-instance timeout. The default keeps empty copies until reset.

- Solved the six signs in Grotto 2 and killed the Protector first. Crossed 820104 to Descent, paused 1.5 seconds and walked through 820103. About seven seconds elapsed between crossings. Grotto 2 streamed Protector 2707 dead (5) and Gunners 2708 and 2709 idle (18). Objective 5 stayed active.
- Exited again and paused 25 seconds before approaching 820103. About 31 seconds elapsed between crossings. Grotto 3 opened with objective 5 still active.
- Solved the six signs again, cleared three fresh defenders, claimed Function and turned in. The packet log showed 1772 in the journal after each transfer and completions in order 1, 3, 2, 4, 5, 8, 7, 6. One reward event. SQLite confirmed rewarded history, Logos 402 and one item 120579. Credits rose by 12,500 plus four smaller gains totaling 21. XP stayed at 103,410,000 at the level cap.

This run used 29 in-map jumps and four GM kills. Normal movement, combat and uncapped XP remain unverified here.

### Set 12i · Assisted solo late acceptance of 1772 · 28 December 2026

One isolated protocol client stayed in Grotto 2. With 1771 complete, the character solved all six signs and killed the Protector and both Gunners before accepting 1772 from Bowers. The journal gained 1772 at 47.894 seconds, 7.383 seconds after the final kill. Objectives 4 and 5 completed together at 74.084 seconds. Function completed separately at 89.404 seconds. The client finished in order 1, 3, 2, 4, 5, 8, 7, 6.

One reward event. SQLite confirmed rewarded history, Logos 402 and item 120579. Credits rose by 12,500 plus three smaller gains totaling 15. XP stayed at the level cap. The run used invisibility, immunity, 15 in-map jumps and three GM kills. The respawn variant passed in the harness only. A second player's late acceptance, squad wipe and normal combat still need separate client trials.

### Set 12j · Assisted late squad member on 1772 · 28 December 2026

Two level-50 protocol clients started near link 820103 in isolated Descent. Both joined party 1 and crossed into Grotto 2 at different times. Only the leader had completed 1771. The leader solved the six signs, killed all three defenders, accepted 1772 and acquired Function. The guest entered 5.8 seconds after that acquisition and accepted from the same Bowers. The existing clear counted at the doorway. Function remained active for another 15.3 seconds until the guest acquired it separately.

Both journals completed 1, 3, 2, 4, 5, 8, 7, 6. The guest received the reward 133 ms before the leader. Each had one reward event, one rewarded history record, Logos 402, one item 120579 and a 12,500-credit payment. The leader gained 15 additional credits. Neither character gained XP at the cap.

Assistance included starting positions set in the disposable database, invisibility, immunity, 16 leader and nine guest jumps within maps, and three GM kills by the leader. This run covers late entry and acceptance by an existing party member. Squad wipe, normal combat and normal travel remain open.

### Set 12k · Assisted 1772 squad wipe · 28 December 2026

Two level-50 protocol clients entered the same isolated copy, accepted 1772 and reached objective 5. The leader killed the Protector first. After clearing both clients' NPC selections and confirming immunity was off, the probe applied simulated fall damage (29.95 m). The guest received 13 nonzero Gunner hits totaling 4,825 against 28,350 armor. Both players survived that interval. A second simulated fall (30 m) forced both deaths. Neither death packet named an attacker.

Both players were dead before either revived. Both requested the default destination, returned to hospital 36 at (438, 234.95, −168) and kept objective 5. On returning to the chamber, both saw the Protector dead and the original Gunners 3003 and 3004 alive. The leader killed those two and both journals advanced to Function.

This was an assisted recovery test with teleports, temporary invisibility and immunity, GM kills and simulated falls. It does not establish normal combat difficulty, physical fall damage or unassisted recovery.

**Competing shrine requests.** The guest started using Function first and finished the mission. The leader received UserActionFailed (80, 6, 14), remained on 8 and could not finish on the first attempt. Resuming the saved journal in a separate copy of the stopped test environment, the leader used Function again and completed the exit without repeating the encounter. Each character received one 12,500-credit payout, one item 120579, Logos 402 and one rewarded history record. The leader also gained 13 credits from combat. Both were at the XP cap.

### Set 12l · Assisted Holding Point tunnel combat · 28 December 2026

Isolated solo protocol runs started after 1552. The client jumped to Hatch and the junction at (−206, 11.97, −75). It remained visible, disabled its immunity and enabled death before walking the branches. Walks followed the existing survey, with short movement steps back to the route after knockback. No other movement corrections occurred during either completed round trip.

- East soldier, crate 6. Walked out and back in 36.8 seconds including the crate use. That run later stopped on the western branch when a knockback exceeded the initial 5 m recovery limit.
- West soldier, crate 1. Walked out and back in 87.1 seconds including a GM kill, a wait for the replacement and the crate use. The client saw a soldier at the original spawn position 29.513 seconds after death. An earlier run saw 29.112 seconds. Both times the corpse disappeared before the server reused its entity ID. Check creation times when identifying a replacement.

The worker regression checks the 30,000 ms threshold independently of network and worker tick timing. The combat runs do not establish normal travel, survival or weapon balance. Four other branches, the approach from Hatch and the cover approach still need continuous combat walks.

The western run used seven GM jumps in total, including the remaining five crate approaches. It stopped after objective 1. Packet counters ran from one through six and SQLite recorded seven parts in both the inventory and the assignment ledger. This includes Hatch's reference sample.

**Automated checks.** All 66 selected Holding Point, reinforcement, group credit, Rivasa, Fault Lever and Descent passage checks passed. Two harness characters collected their own parts and exchanged them with Hatch. The first took cover while the second still held five detonators. The eastern soldier returned on schedule, the western soldier remained in place, and the final character taking cover withdrew both. A two-client protocol run of this scenario remains open.

### Set 12m · Assisted paired Holding Point run · 28 December 2026

Two level-50 clients formed a party in Descent and used 820101 to enter Refuge 2. The guest had seeded 1552 history. Each character used invisibility, immunity and 17 in-map jumps. The first paired run stopped short after the observer reacted to the other player's action. The repeat waited for each character's own counter.

Both counters advanced from one through six independently on each client. The assignment ledger showed each player accumulating seven parts including the sample, exchanging them for six detonators and spending them one by one. The leader took cover before the guest planted the last charge. One visible soldier remained until 814 ms after the guest's crossing. Each client completed 1, 3, 2, 4 and received 9,600 credits and one Leech Gun (115842). Neither retained extra parts or detonators. Normal squad combat remains open.

**Solo approach and cover.** Resumed the Set 12l seven-part save in a separate isolated kit. The character returned the parts to Hatch, walked from Hatch to the junction in 62.196 seconds, used GM jumps to reach the six charge sites and returned to the junction by GM jump. The reverse walk took 62.124 seconds. Cover completed 4.852 seconds into that walk, followed by the turn-in at Hatch. Both walks ran with visibility and death enabled and immunity off. Neither saw an attack recovery or knockback. The run used eight jumps overall and paid one Leech Gun.

**Solo crate walks.** Each round trip below started and ended at (−206, 11.97, −75) and included one crate interaction. The clients were visible, vulnerable and able to die. They used GM jumps to reach the junction and skipped other travel. Sets 12l and 12m together cover all six branches across separate assisted runs.

| Crate | Seconds | Knockbacks | Soldier attack recoveries targeting the player |
| --- | ---: | ---: | ---: |
| 4 | 62.4 | 1 | 2 |
| 5 | 50.0 | 0 | 1 |
| 2 | 55.1 | 0 | 0 |
| 3 | 49.4 | 1 | 2 |

The first crate 2 attempt recorded a knockback during use, followed by six more attacks. It earned crate credit but the observer stopped before the return walk. A second attempt stopped after the movement helper approached the crate at X = −257, three metres beyond the survey endpoint. The successful run walked back to X = −260 in half-metre steps before following the reverse path. The successful crate 2 round trip did not reproduce the earlier attacks.

### Set 12n · Assisted Dockery delivery · 28 December 2026

The first setup teleported directly to Albright and left 1503 incomplete. Restarted on a fresh isolated copy and walked the last 60 movement samples into the objective. For 1504 the protocol client used GM travel to (528.68, 10.15, −201.30), cleared its target and confirmed immunity off, death enabled and visibility restored. It walked the last 200 samples to (507, −6.04, −112.73) without correction.

All 100 one-second observations at Dockery included three living class 20757 soldiers. The nearest reading was 27.45 m. No attack windup, recovery or player death appeared from visibility restoration through turn-in. Dockery accepted the letter. Saved history, credit updates and inventory confirmed single rewards for 1528, 1503 and 1504 and consumption of 111175. Seven Albright and Inferno tests passed with no skips.

Normal play remains open for the entire route, including combat and delivery while pursued.

### Set 12o · Automated Mal Dys Lower detour · 28 December 2026

Four route tests and a local spawn comparison passed. From 303 follow the navmesh via (340, 331.40, 60), (450, 329.35, 60) and (510, 356.48, 130) to 936. All eight directional legs passed the client floor checks with at least 20 m horizontal clearance from both normal soldier circles. The harness boarded 936, stepped away from 937 toward 938, returned on 937 and walked back to 303 without any unexpected transfer. The separate quarters test covered the remaining pads.

**Assisted play** Pending for this detour. Check visibility, damage, movement corrections, combat and passage acknowledgements in both directions.

**Normal play** Pending. Check discovery, control point ownership, active defenders and travel during 1465, 1466 and 1471. Keep the direct route as a combat case.

### Set 12p · Assisted Mal Dys Lower round trip · 28 December 2026

A level 50 protocol client used one GM move to waypoint 303 in an isolated copy. The server confirmed visibility, damage and death enabled before departure. The client walked all 1,097 outbound samples, took 936 to 937, stepped six metres toward 938, returned through 937 and walked all 1,087 return samples. The server reported waypoint exit and re-entry. Both passage sequences completed, with 3,102 and 3,101 ms between PreTeleport and Teleport. The only two server moves after setup matched those arrivals.

The closest living class 20757 readings sampled every fifth step were 33.76 m outbound and 28.55 m returning. No attack, death or walking correction was recorded. No mission was advanced. The bot used 1528 as the test entry point only.

**Normal play** Still pending for discovery, active defenses, contested ownership, the direct route and mission travel. This assisted run supersedes the pending assisted check in Set 12o.

**Automated checks** All 22 focused tests passed, including the passage hold and landing assertions and the global scene-use argument check.

### Set 12q · Assisted eastern exit from the targeting ledge · 28 December 2026

An isolated client entered the Grotto through 820103. The Hazmat character used GM travel to the 1771 targeting switch, invisibility and scripted controls. The server confirmed immunity off. From (114, 178.12, −141.5) the client walked to (132.11, 173.01, −75.11). With yaw 0° and about 3.6° error, holding forward for 0.55 s without jumping or sprinting led to (132.32, 162.83, −71.79). The client then walked to (115.04, 161.95, −73.00). All sampled health readings were 20,000 of 20,000. The assisted character had fast regeneration, so these readings alone cannot rule out damage between samples.

This was a movement check. Six older Ashen assignments on the copied character were quarantined on login for a revision mismatch. No quest progress was credited.

**Normal play** Pending with ordinary health and regeneration, hostile exposure and no GM positioning. The reverse valley walk has no client pass. Use the shorter X 113 exit for the main route.

**Automated checks** All 17 focused tests passed. Replaying the two targeting traces at the observed sample times produced no chargeable fall. The eastern landing and six walking legs passed the collision and floor checks. The descent itself is one-way.

### Set 12r · Assisted Refuge pit jumps · 28 December 2026

Two separate isolated copies used a level 50 Hazmat character without either briefing active. GM positioning, invisibility and scripted controls were used. Immunity was off. Starting at (254, 146.30, 225) facing west at yaw 270° with 3.6° error, the client jumped 0.94 s into 2.15 s of forward movement without Sprint.

- All four points held. Entered 2156 through 820101 and settled at (−181, 0.51, 128). After moving toward Hatch and back to the pond the client exited via 820102 and reached (254, 146.30, 220).
- Point 38 held by Bane. Received message 881, Access Denied, and returned to (254, 146.30, 220) without changing maps. Walked back to (254, 146.29, 225). Sampled health remained full. Fast regeneration limits what those readings establish.

**Automated checks** The 35 focused tests passed across Descent and Marshes. After adding the delayed denial trace, all three Refuge tests passed again. Both 1553 and 1558 now replay a denied jump, check the message and exterior marker, restore ownership, retry, verify the pond arrival and cleared fall tracker, then reload and complete at Hatch. The squad test still covers each missing point and exit after ownership changes.

**Normal play** Pending for both briefings, including discovery, contested ownership, unassisted travel to the lip and recovery during combat.

### Set 12s · Assisted Pools exit to Howling Maw · 28 December 2026

**Automated** DescentSidesTests and DescentReinforcementsTests passed 8/8. The new test leaves and re-enters link 71 in the Pools squad instance, checks the Maw destination and return suppression at 108, then samples the walk out of the volume. The ridge via X 714 passed in both directions. The full reverse approach remains open.

**Assisted** Isolated loopback, level 50 client with GM setup. Visibility, damage and death were enabled for observation. No mission taken. The harness label 1528 only selected the script.

- 112326-A resumed outside an expired Pools instance. Two Miasmas targeted the player 456 ms after visibility was restored.
- 112434-A entered Pools through 108 and returned through 71. A Miasma targeted the player 283 ms after the Maw transfer packet. Neither stationary check established a hit.
- 112748-A repeated the crossing and walked all 1,228 samples via (714, 245.73, 596) to (724.8, 248.91, 561.6) without a server movement correction. Three Miasmas targeted the player at 280 ms. Ten later damage updates reduced health from 20,000 to 15,475. Seven came from class 9354 and one each from 20757, 7043 and 20359.

**Normal** Pending. The assisted walk covers the first 633 m only. Keep the Gangus wormhole route for 1554. Normal survival and the remaining walk to Sherk are unverified.

### Set 12t · Pools exit to Sherk · 28 December 2026

**Automated** All four DescentSidesTests passed. The continuous track between the Maw arrival and Sherk measured 2,961 m with 5,775 floor samples in each direction. All samples had server support and all consecutive pairs cleared server collision. The outbound link worker check confirmed the player left 108 without transferring back to Pools. The reverse check covers terrain only.

**Assisted** Replay pending for this line. Set 12s used a different ridge approach.

**Normal** Travel, combat and survival remain open. Keep Gangus 406 → 346 as the recommended route.

### Set 12u · Choosing Sides without discovered Maw waypoints · 28 December 2026

**Automated** All eight DescentSidesTests and DescentReinforcementsTests cases passed. The two branches check that 1554 has no markers on 2156 or 2047, then exactly two officer markers on 2051 after reload. Each branch walks from Gangus 346 and opens the conversation from the final sampled floor position. The wrong topic and wrong reply fail. Both routes passed the reverse terrain checks too. The separate Pools test now runs the map link worker on return until it triggers 108, checks arrival inside the Pools squad instance and confirms 71 does not immediately send the player back.

**Assisted mission runs** Isolated loopback, level 50, GM invisibility and immunity, earlier assisted 1552 saves. The client accepted at Ezekiel and used GM travel to the Fort Virgil wormhole. It selected 346 through the normal transfer packet and walked from the arrival without using the Maw waypoints.

- 113954-A, earlier 1558 choice. Walked 1,467 samples to Welling, completed 1554/2 and claimed by radio. Saved flag 1554001 was 2. Elapsed 2 min 20 s.
- 114251-A, earlier 1553 choice. Walked 248 samples to Sherk, completed 1554/1 and claimed by radio. Saved flag 1554001 was 1. Elapsed 37 s.

Neither client received a movement correction after the wormhole. Each recorded one completion, one reward, a 4,800 credit update, the four expected stack increases and no net change in DNA samples. The saved history showed one rewarded 1554 on each copy.

**Assisted movement only** 113530-A used GM invisibility and script entry 1528 without accepting a mission. Transfers were 2051 → 1763 → 2051 via 108 and 71. The client walked all 5,775 revised samples to Sherk with no further transfer or correction. All 58 logged checkpoints matched the track. After shutdown the saved 2051 position was within 5 mm of the endpoint. Elapsed 8 min 32 s.

**Normal** Pending. Verify the Refuge exit and travel to 406, marker display in the game client, combat, contested ownership and unassisted survival separately.

### Set 12v · Mal Dys overland route · 28 December 2026

**Automated** Nine Mal Dys route and mission tests passed. The new test checked the client floor at 0.6 m half-width, server support and collision in both directions. Kath to 936 measured about 2,244 m with 4,271 samples each way. Pad 936 to the mission soldier pool measured about 3,249 m with 6,283 samples each way. The routes share the road through Lower Resonator and require no waypoint travel. Pad proximity and the passage handshake are separate from these floor checks.

**Assisted** Full replay pending. The Set 12p client run only covered the lower detour. Check the first crossing of 936, the return through 937 and movement corrections before the soldier hunt.

**Normal** Pending. Walk from Kath without waypoint travel. Check 531166 on the shared road, both control-point states and whether nearby garrison soldiers can be distinguished from 1471 targets. Verify twenty markers and Merrick's turn-in on the North branch.

### Set 12w · Mal Dys road and control changes · 28 December 2026

**Automated** All 21 Mal Dys, Guard, Beacon and Drill cases passed. The new ownership test checks that garrison 531168 lands, leaves and returns as point 36 changes from Bane to AFS to Bane. Picking up one 820018 marker under each ownership state and reloading retained all three. A soldier from 531166 on the road gave none. The overland test also checks the southern bend against both complete routes in both directions.

**Assisted combat** Isolated level 50 protocol runs used GM placement, restored visibility, enabled damage and death and used script entry 1528 without taking a mission. Three fixed walks stopped on Knockback with action 397. These are combat interruptions.

| Run | Segment | Enemies targeting player | Stop |
|---|---|---|---|
| 115300-A | Road near 531166 | Three soldiers | Sample 121 |
| 115346-A | Upper Resonator held by AFS | Four mission soldiers | Sample 133 |
| 115458-A | Upper Resonator held by Bane | Four mission soldiers, four other soldiers and a grenadier | Sample 120 |

**Assisted southern bend** Run 115617-A walked 493 samples each way without a target, health update, correction or transfer. The nearest living class 20757 readings sampled every fifth step were 27.81 m outbound and 24.96 m returning. This run covered the alternate segment alone.

**Assisted movement only** Run 114958-A used one GM move to Kath, invisibility and immunity. The original road reached 936 at sample 4,268 of 4,271. The client took 936 → 937, stepped off and returned via 937 → 936. The two passage intervals were 3,100 and 3,001 ms. Both server moves matched the destinations. It then walked all 6,283 samples to the mission soldier pool without further corrections. All 52 intermediate checkpoints matched. The saved position on 2047 was within 1 cm of (491.73, 470.11655, 332.67). Elapsed 15 min 15 s. No mission taken.

**Normal** Pending. Verify the alternate bend on foot during ordinary travel, contested ownership, the 1471 collection and return to Merrick. None of the assisted runs establishes normal survival or completion.

### Set 12x · Mal Dys genetic markers · 28 December 2026

**Automated** The 1471 runtime test rejected a kill at road pool 531166. All six Upper Resonator garrisons yielded markers under Bane control. The original 820018 soldiers yielded markers through Bane → AFS → Bane. Replacing a qualifying source with the road pool before pickup blocked the claim. Restoring the source allowed pickup. Eight markers survived abandon, reload and reaccept. Both soldier types stopped yielding markers at 20. Merrick consumed the markers and awarded 280,000 XP and 9,400 credits.

**Database** SQLite and disposable MySQL 8.4 passed fresh install, rollback to the original 1471 binding on 03900, downgrade to Abyss and upgrade. The separate SQLite comparison covered 32 tables through up, down and up again.

**Assisted** Pending on 04000. Check a road kill and city kills in the protocol client under both ownership states, reconnect with partial progress and verify the collection cap.

**Normal** Pending. Travel to Mal Dys, engage the soldiers during ordinary control changes, collect 20 and return to Merrick without assistance.

### Set 12y · Marker collection through reconnect · 28 December 2026

**Automated** The mixed-source test now checks the saved stack, objective 1 counter 26470 and turn-in state after reload. At 19 markers two corpses rolled the last item. Taking the garrison drop first left the other marker untaken and the count at 20. Reload retained eligibility for Merrick. Substituting 26471 in a scratch build failed the test as expected. Restoring 26470 passed.

**Assisted protocol** Two isolated runs on 04000 used a level 50 character, GM assignment, protection, movement, kills and forced control changes. Run 121624-A found no marker on the road near 531166. A soldier with name ID 238 at the Bane Upper Resonator gave one. After AFS takeover an original soldier gave another. The server stopped with two in inventory and two in the objective.

Run 121755-A resumed at 2/20. After Bane takeover the client collected 15 more around the six garrisons and three from the original group. One further original soldier gave no marker. Across both runs, 20 marker loot packets matched 20 pickups and counter values 1 through 20 in order. The saved stack and counter reached 20 and the mission was ready to turn in. Merrick (package 1457) paid 9,400 credits and choice 1 of 4 (template 36359). The saved stack was gone and one completion was recorded. XP stayed at the level 50 threshold of 103,410,000. The 280,000 XP reward is covered by the automated test.

**Normal** Pending. These runs bypassed the offer, travel, combat and natural ownership changes. Check the return to Merrick and whether players can identify qualifying soldiers in the game client.

### Set 12z · Soldier road to Merrick · 28 December 2026

**Automated** The terrain test follows the southern detour and applies passage proximity checks from the soldier area through all three rooms. It checks boarding distance, hold, arrival, acknowledgement, return suppression and arrival within one metre of Merrick. Substituting 939 for the expected 941 landing in a scratch build failed at arrival. Restoring 941 passed. The alternate Lower crossing also passed the floor, body clearance, support and collision checks both ways.

**Visible assisted trials** Each used a GM move to the start, then enabled visibility, damage and death. No mission progressed. The two Lower trials forced Bane ownership of point 37.

| Run | Segment | Result |
| --- | --- | --- |
| 122614-A | Ridge by 531169, 311 samples each way | Nearest sampled soldiers at 19.64 and 18.96 m. No targeting or damage. |
| 122813-A | Lower road via 303, 910 samples each way | Seven mortar hits from 592305 and eight from 592307. No displacement or death. |
| 123022-A | Alternate crossing, 622 samples each way | Nearest sampled mortar about 22 m both ways. Several defenders targeted the client. No health loss, mortar recovery against the player or movement correction. |

**Protected assisted return** Run 122207-A staged 20 markers at the soldiers. The first replay stopped at 937 because the script counted the start and end packets as two trips. The trace confirmed one transfer. After correcting that check, run 123448-A restarted from the soldier save with invisibility and immunity. It walked the southern bend and the original Lower road via 303. All 31 outdoor checkpoints matched. The only server moves were 936 → 937, 938 → 939 and 940 → 941 after holds of 3,101, 3,100 and 3,099 ms. No GM travel was used during the replay.

The client reached Merrick with 20 markers after the 108-sample final walk. The saved position matched the endpoint within 1 cm. The markers were consumed, one completion was recorded and the client received 9,400 credits and template 36359. Elapsed 9 min 35 s.

**Normal play** Pending. Check the original road and the alternate crossing under changing ownership, including pursuing enemies. Verify discovery, survival, passage use and hand-in without assistance.

### Set 13a · Choosing Sides from Ezekiel · 28 December 2026

**Automated** The new 1554 test takes 943 → 942, enters the Refuge exit on foot, checks the rim and reloads the sample. It walks to Drill, verifies refusal without discovery of 186, then checks the known waypoint, hub passage 384 → 363, tunnel to 406 and transfer to Gangus 346. One sample remains after reload in Howling Maw. Expecting arrival on 384 instead of 363 failed the scratch test. The restored Sides, Refuge, Reinforcements and mission checks passed 14/14.

**Assisted** Both isolated clients started from a prior 1552 save at Ezekiel. Waypoint 186 was added to the test save, Drill was set to AFS ownership, and invisibility and immunity were on. Neither used GM movement. Run 124819-A stopped at Fort Virgil with one sample and newly discovered waypoint 305 saved. Run 124942-A completed the full route to Sherk in 3 min 50 s. The client received one item announcement for 117042 on each of 2156, 2047 and 2051. Sherk received the sample and the radio turn-in paid 4,800 credits. The inventory comparison confirmed all four reward stacks and no leftover sample. One rewarded history row and flag 1554001 = 1 were saved.

**Normal** Pending. Verify the route with natural waypoint discovery, control changes and combat. The first-visit route without 186 remains open. Set 12u covers the Welling branch from the wormhole.

### Set 13b · Choosing Sides via Camp Cato · 28 December 2026

**Automated** Both 1554 cases check refusal at Drill before discovery, then allow the selected destination (Fort Virgil 186 or Cato 361). The Cato case follows the road to 384. Both check passage to 363 and the sample after travel to Gangus and reload. Giving both cases only 186 in a scratch run correctly failed the Cato transfer. After restoring the selected discovery, the Sides, Refuge, Reinforcements and mission checks passed 15/15.

**Assisted** Run 125735-A completed 1554 from Ezekiel to Sherk in 4 min 56 s. The save started with 361 seeded and 418 retained. The client gained Drill 305 and never gained 186. Invisibility and immunity were on and Drill was set to AFS. No GM travel was used. All five Cato road checkpoints matched. The client received one sample announcement on each of 2156, 2047 and 2051. Sherk took the sample and the radio paid 4,800 credits once. The saved inventory showed all four reward stack changes and no extra sample. History recorded one reward and flag 1554001 was 1.

**Normal** Pending. This covers a player who already knows Cato and can use Drill. First-visit recovery without a known return destination and access under hostile control remain open.

### Set 13c · First visit at Drill and loss of control · 28 December 2026

**Automated** Both 1554 return cases reproduced a transfer from a Bane-held Drill when the destination was known. The selection handler now ignores contested departure stations. Both cases check refusal, retention of the sample and successful departure once the station reopens. Sides, Drill, mission, waypoint, dropship, control point link and hospital checks passed 99/99.

**First visit, automated** A separate test passed 1/1. With only 418 and 305 known, Drill lists only itself. Using the Descent hospital rows and simulated availability at the Drill pad, the sole fallback was 306 with all open, 304 with Drill closed and 210 with both Drill and Lower closed. This checks hospital selection only. It does not exercise revival, movement from a hospital or the presence of a usable uphill path.

**Assisted** No new client run. Set 13b used an available Drill and a seeded Cato discovery.

**Normal** Pending. A player with no return discovery still needs a verified way uphill. The contested departure fix enforces the existing control rules without making a hospital trip part of the mission.

### Set 13d · Recovery at Mal Dys Lower · 28 December 2026

**Automated** The first-visit harness sets the character to dead at Drill with 305 and the off-map 418 known. Hospital 306 is closed. ReviveMe selects 304 and restores the character 1 m above the hospital position. The test checks the floor connection, walks east to the road and takes the southern bend past 531166 toward Kath. It verifies both directions on the client floor and server geometry. At Cato the waypoint worker grants 361 for the first time. No waypoint transfer is requested. The combined Sides, Mal Dys route, Descent mission and hospital discovery checks passed 23/23.

**Assisted** No new client run. Set 13b started with 361 already known.

**Normal** Pending. This recovery applies when Lower is open. It does not verify a climb from Drill itself, survival under fire or a normal playthrough of 1554. Do not require death or .unstuck during the mission.

### Set 13e · Arrival and tunnel radio reminders · 28 December 2026

**Automated** The 1496 regression test uses the Gangus wormhole round trip. The harness omits AssignPlayer, so the test sets its deferred arrival flag during transfer. It checks silence in Howling Maw and during loading, one optional call on Descent arrival, silence while walking inside or leaving the circle, and one reminder on reentry a minute later. It compares the offer ID, source, version and expiry before acceptance and checks silence while active. Both Wolves paths verify the correct branch and reward preview at the tunnel after payout and after a fresh arrival. All 169 focused radio, Descent and Marshes checks passed without skips.

**Assisted** No new client run. The old 1496 client observation remains separate from the pending-offer regression.

**Normal** All 39 enabled IDs now have one numbered checklist entry each, cross-checked against the mission cross-reference and World 04000. All remain open. The private real-client database has five GM accounts and the helper enables invisibility and immunity on login. The prior character also has altered equipment. The other inspected Descent snapshots likewise contain GM accounts. No ordinary first-arrival save was established. Check both ignoring and declining the icon on a clean profile. Verify only one usable reminder, acceptance, the full route and one payout.

### Set 13f · Filling the Duty Roster on f29e7d1a · 28 December 2026

**Assisted real client** Muted client on private loopback, World 04000. The copied level 50 character had altered equipment and started at 406 by editing the test save. The helper's automatic GM mode was off. The private Auth row was set to 0, but the game still reported account level 10. Only two automatic flag queries appeared in the GM command log. No GM travel, assignment, invisibility or immunity was used.

- Arrival showed two radio icons. Ignoring the call and walking out past Z −720 and back to −731 left two. Opening them identified 1631 and 1496. Declining both removed both icons. The 1496 offer remained pending at version 3. Crossing the same boundary again displayed just one radio icon for 1496. Accepting consumed version 3 and saved version 4.
- Walked to Arvis, took 363 → 384, spoke with Chen, Reynolds and North, then opened Montefell's menu. Both 1406 and the 1496 turn-in were available. Selected 1496 and reward 1. The save gained 3,450 credits, one 33749 and one rewarded history entry. Reopening Montefell showed 1406 alone. The same deltas remained after disconnect. XP was unverified at the cap.
- The helper stalled on direct lines at the tunnel wall, stairs, upper hub and hospital. The bends recorded in the research notes allowed the character to finish on foot.

**Automated** Added checks for a second acceptance of the consumed offer and retry after payout and reload. The same offer ID is consumed once. The repeated request leaves its version unchanged. The Fort Virgil, Descent mission, Abyss migration and scratch comparison run passed 8/8. The older full run is separate.

**Normal** Pending. The seeded starting position and character history exclude this run from normal coverage.

### Set 13g · Regression and route review · 28 December 2026

**Automated** A clean archive of 5df9394e passed all six tests that had failed so far in the older 4b0a8608 full run. This included the unchanged Abyss rollback guard. The archive used .NET SDK 10.0.403 locally. After adding the two updated route tests to that copy, all 13 focused Descent, Inferno, Albright and reinforcement checks passed. A scratch substitution of the late turn failed at 16.53 m clearance as expected. The full suite remains in progress.

**Readiness** The five-map rerun covered 39 missions, 17 pool checks, 158 walks, 1,040 legs and two assisted jump traces. No failures or missing legs. The eight previously documented exceptions remain. The scan still warns at Dockery's marker (19.6 m). The new test verifies an approach and conversation point southwest of the marker, without changing the marker or suppressing the warning.

**Assisted** No new client run. Set 12n used the later turn. The current Shaw test supplies Cato discovery in the harness.

**Normal** Pending. For 1504 turn southwest from (526.17, −141.54) in X/Z and open the conversation at (505.5, −114.7). Check for pursuit and verify the reward. For 1461 discover Cato before using 211, check the approach and confirm the ten-minute countdown starts at Shaw.

### Set 13h · Early turn toward Dockery · 28 December 2026

**Assisted bot** On isolated World 04000 a copied character took link 107. GM travel, invisibility and immunity were used during setup. After the jump to (528.68, 10.15, −201.30), the bot disabled immunity, enabled death and became visible. It walked 189 samples, turning at (526.17, −5.86, −141.54) and stopping at (505.5, −6.01, −114.7). All 100 one-second observations at the endpoint showed three soldiers. The closest was 25.59 m away. No movement correction, combat call, death or health update appeared from visibility through handoff. Dockery took the letter. History, credits and inventory confirmed one reward each for 1528, 1503 and 1504.

**Regression** The old suite's seventh failure reproduced with a one-slot Descent boss expectation. After updating the roster check, 22 targeted tests passed and the previously failing test passed separately in the clean build. The full rerun is still pending.

**Normal** All 39 checks remain open. This test covers the visible final approach and turn-in from the seeded setup. It skips part of the trip from Albright.

### Set 13i · Descent Pathfinder · 28 December 2026

**Automated** Reproduced the old suite's eighth failure with the eleven-waypoint expectation. The updated title, Descent mission and Choosing Sides tests passed 18/18. The clean build separately passed all nine waypoint title tests. The full rerun is pending.

**Normal** Reviewed 67 private Descent database copies. None contained a character linked to a player-level game account. Copies may share the same characters. No new client run, no changed privileges and no normal check closed. The next route to test starts at Divide 343.

### Set 13j · First arrival from Divide · 28 December 2026

**Automated** The harness starts at Foreas Base pad 249 with no gained Descent destinations. A remote selection fails. After walking the sampled route to 343, the window lists 406 while travel to 348 remains locked. No 1496 call appears before loading. The harness supplies the deferred arrival flag normally set by AssignPlayer. MapLoaded sends one optional call and acceptance succeeds. All 25 Fort Virgil, Choosing Sides and world wormhole checks passed. The clean build separately passed the Divide and Gangus arrival tests.

**Normal** Pending. The harness supplies the starting position. A player arriving on foot from Wilderness still needs to reach Foreas Base. The first automatic paths from links 10 and 11 failed client clearance or navigation checks. No new assisted client run.

### Set 13k · Wilderness entry and Hunter shields · 28 December 2026

**Automated route** Starting at the source of Wilderness link 10, the harness entered Divide and walked to within 2 m of 343. It left return gate 1 without transferring again. The adjusted path passed floor, cover, server support and hostile pool checks. The trip to link 10 within Wilderness remains open.

**Automated migration** On 04000 the world-wide Hunter guard failed at Kai Zul. Sarbuk was unarmed as well. On 04100 the original guard passed. SQLite and socket-only MySQL 8.4.13 both passed fresh migration, rollback to Abyss and upgrade. The round trip also checks that an existing alternative weapon survives upgrading and rolling back 04100. Replaying the SQLite statements twice per direction produced no duplicates. Ten Drill and Hunter tests and five Inferno tests passed. The provider comparison initially failed on the earlier SQLite-only Fort Virgil rollback. All 62 cases passed after checking the exact extra SQL restoring three coordinates and retaining comparison of every shared operation.

**Normal** All 39 checks remain open. No new assisted or normal client run. For 1468 and 1505 verify shield draw and reflection during combat on 04100, then confirm kill credit. Earlier assisted kills predate the shield fix.

### Set 13l · Hunter combat on 04100 · 28 December 2026

**Automated** All 16 targeted checks passed. The clean build also passed the four mission cases. Kai Zul drew and reflected in both control point ownership sequences for 1468. Sarbuk did so before or after the soldiers in 1505. Rear shots landed without reflection. The existing kill helper then triggered objective progression and the missions paid out. The squad member still had to reach Dockery for personal credit.

**Normal** All 39 checks remain open. No assisted or normal client run. For 1468 and 1505 still verify client visuals, survival and kill credit during an ordinary fight. The harness moves the shooter and supplies the lethal step.

**Regression status** The older full run on 4b0a8608 recorded 9,275 passes, five skips and ten failures. One failure came from using a temporary SDK pin of 10.0.403. A separate clean build of Set 13l with the committed SDK 10.0.404 passed the 17 targeted checks including SDK compatibility. All ten previously failing tests also passed when rerun by name and matched against the original report. The full rerun on Set 13l sources is still running with binaries built using 10.0.403.

### Set 13m · Twin Pillars to the roster · 28 December 2026

**Automated** All 20 Fort Virgil, wormhole and first-selection cases passed on SDK 10.0.404. Starting at waypoint 51, the harness walked through link 10 and took 343 → 406 without a prior Descent discovery. No 1496 call preceded arrival. After the harness supplied the deferred arrival flag, loading Descent delivered one optional call and acceptance succeeded.

**Private protocol setup** The initial console registration attempt left no user and login failed. Registration through the private account endpoint succeeded. The bot created one new character and received 1990 in Bootcamp. After shutdown and restart with registration disabled, the same character received 1990 again. Both sessions reported GM commands off. No GM commands, edited saves or mission grants were used.

**Normal** All 39 Descent checks remain open. The new character has yet to accept 1990. No assisted Descent client run this batch.

### Set 13n · Private real client in Bootcamp · 28 December 2026

**Normal prerequisite play** Resumed the new level 1 character on 04100 in the muted real client on isolated loopback. Used keyboard and mouse controls with the quest helper and GM mode disabled. Accepted 1990 from Headquarters, crossed both objective areas and returned to Major McAllister. The client displayed completion and 100 XP. Accepted 1992 and logged out to character selection. The stopped save shows exactly one rewarded 1990 entry, both objectives completed, 100 XP, 100 credits and objective 4 of 1992 active. Both account levels were zero. There were no GM commands or progress edits.

**Automated** Twelve Initiation and Bootcamp chain checks passed with the pinned SDK. They include the transfer to Alia Das. No assisted client session this batch. The real character is still in Bootcamp, so all 39 normal Descent checks remain open.

### Set 13o · Gearing Up for Battle · 28 December 2026

**Normal prerequisite play** Resumed the 04100 save in the isolated client. Took the stairs to Delessio, looted the supply crate and equipped the boots. This alone advanced the tracker to Delessio. Equipped the remaining armor and rifle, then followed Hartmann’s prompts. Shooting a dummy and using Lightning after the next conversation each advanced the tracker. All nine objectives were complete before turn-in. DeSimone awarded 1,250 XP and 200 credits. Accepted Capture the Flag and logged out to character selection.

**Save verification** The stopped save had one reward each for 1990 and 1992, 1,350 XP, 300 credits, four armor pieces equipped, 19 rounds loaded and only objective 4 active for 1994. Both account levels remained zero. No GM commands, helper, save edits or assisted client run. All 39 normal Descent checks remain open.

**Automated** All 34 targeted Gearing Up and Bootcamp end-to-end tests passed on SDK 10.0.404. The separate clean suite was still running.

### Set 13p · Capture the Flag through the breach · 28 December 2026

**Normal prerequisite play** DeSimone awarded 1,750 XP and level 2. The bridge approach triggered the blast and the tunnel advanced the objective to Tizzik Gi. Corin died beyond the second bridge. The client window closed unexpectedly and the server logged a disconnect followed by hospital recovery. On reconnect the tracker still targeted Tizzik Gi and the doorway remained open. An escort was visible at the tent. The full squad count was unverified.

After another fight, Corin logged out to character selection on the first bridge. The stopped save had 3,282 XP, 309 credits, 20 rounds loaded, 1994 objectives 4 and 2 complete, 1 active and 3 pending. Only 1990 and 1992 were rewarded. No GM commands, helper, save edits or assisted client session. All 39 normal Descent checks remain open.

**Automated** Before the fix, 32 Capture the Flag and Bootcamp chain tests passed. The existing escort timing quarantine skipped one. The new disconnect regression restored two escorts on the original client kit’s server binary. The other four recovery cases passed. All five passed on the fixed binary, as did 42 related death, logout and reconnect checks. The separate clean suite was still running against earlier code. The new recovery order still needs a real client check.

### Set 13q · Bootcamp disconnect recovery · 28 December 2026

**Private client recovery test** Started each run from a separate copy of the earned bridge save with two fallen recruits. Stopped the client at hospital selection and reconnected. On 7c2b5738 both defeat records remained. On the corrected server both cleared and three marked recruits followed Corin outside the medical tent. In both runs objective 1 remained active, 2 and 4 completed and 3 pending. Neither run used GM commands, the quest helper or save edits. The deliberate disconnect tests count separately from normal progression. The earlier unexpected exit did not recur.

**Automated** The corrected test failed before the change with two escorts instead of three. All nine targeted recovery and reconnect cases passed after the change. A separate selection of death and logout tests passed 42 checks, including some overlap. Before the change the broader Bootcamp run passed 63 with one existing timing quarantine. The separate clean suite still covers older code.

**Normal play** Resume from the original bridge save with the new server. Tizzik Gi remains alive. No assisted session or new normal Descent completion. All 39 checks remain open.

### Set 13r · Normal hospital recovery and bridge checkpoint · 28 December 2026

**Normal prerequisite play** Resumed the 13p save on 7f3a5ca1 with one surviving escort. Earned 478 XP and 17 credits fighting at the bridge. Died twice in the tunnel and selected Refugee Base Medic and Respawn each time. The first recovery cleared two escort defeats and the second cleared one. Three marked escorts followed Corin back to the bridge. The character stayed connected through both recoveries. No assisted session, GM commands, helper or edits to progress.

**Stopped save** Logged out at (303.29, 120.53, 64.32). Verified 3,760 XP, 326 credits, Firearms rank 2, three points invested in Body, four armor pieces, 20 rounds loaded and no defeated escort records. Mission 1994 retained objectives 4 and 2 complete, 1 active and 3 pending. Tizzik Gi remains alive. All 39 Descent normal checks remain open.

**Automated** On the updated binary 63 Capture the Flag, Calling for Reinforcements and Bootcamp chain checks passed with one existing escort timing quarantine. The separate earlier clean suite was still running.

### Set 13s · First normal entry into the AFS base · 28 December 2026

**Normal prerequisite play** Resumed the 13r save. Crossed the second bridge into Denzil’s Caldera with all three recruits and entered the AFS base. Tizzik Gi remains active. After three deaths across the attempts, each followed by a normal medic return, logged out at the tent. Verified 3,760 XP, 326 credits, 17 rounds loaded, no fallen escort records, and unchanged objectives and reward history. No helper, GM commands, assisted play or progress edits. The preserved 13r bridge save is closer for another attempt. All 39 normal Descent checks remain open.

**Automated** All 19 targeted recovery and navigation tests passed. The recovery cases now use World hospital 598 and check for a complete navigation path from each restored escort to the living boss. Combat survival and actual following still require playtesting. The older clean suite remains in progress.

### Set 13t · Treebacteria reload checks and two bridge attempts · 28 December 2026

**Automated** All six DescentFortVirgilTests passed on SDK 10.0.404. After reloading at nine samples Lerch offered no topic and rejected a direct completion request. At ten he offered only objective 2. A repeat request after reload failed and left exactly one control item. Abandonment preserved the samples and removed the control. After reacceptance and another exchange, a failed turn-in preserved the control and a successful turn-in cleared both items across reload. The older clean suite is still running.

**Normal prerequisite play** Two independent copies of the 13r save reached the second bridge. Corin died there both times and returned to the medic with the squad on the second attempt. Neither attempt tested the south side of the base. Resume 1994 objective 1 from 13r. No assisted run, helper, GM commands or progression edits. All 39 normal Descent checks remain open.

### Set 13u · Maximillian last and Caldera crossing · 28 December 2026

**Automated** The seven Fort Virgil cases passed twice. The first shell exited 143 after the passing report. A separate rerun exited 0 with seven passes and no skips. The new 1539 case checks the two objectives independently after ten Mox, kills Maximillian last, reloads and collects the reward. The older clean suite is still running with no failures reported so far.

**Normal prerequisite play** After a connection failure and client restart, resumed a fresh copy of 13r. Corin reached Denzil’s Caldera under fire, died near the bridge and returned to the Refugee Base Medic. Objective 1 of 1994 remains active. No helper, GM commands, assisted run or progress edits. All 39 normal checks remain open.

### Set 13v · Second bridge firefight and telechute reloads · 28 December 2026

**Normal prerequisite play** Two independent copies of 13r. The first died at the bend. The second started firing from the breach with friendly defenders nearby and fought through to the bridge. The server logged cover warnings on some shots at 45 m and 3 m in its existing log-only mode. These do not prove clear sight lines. Corin gained 500 XP and 23 credits across four kills before dying on the bridge. All three escort defeat records were present before selecting Refugee Base Medic and gone afterward. Logged out to character selection at the tent with 4,260 XP, 349 credits, 20 rounds loaded, 860 spare and 1994 objective 1 still active. No GM commands, helper, assisted run or edited progress. All 39 normal checks remain open.

**Automated** All four Officers Club cases passed. For one, two and three jumps in 1348 the test now reloads the journal and inventory after each simulated landing and checks the jump objective, single telechute and absence of another pending transfer. It reloads before collecting the branch reward and after turn-in to verify item removal. This is separate from real client transfer testing.
