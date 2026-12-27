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
