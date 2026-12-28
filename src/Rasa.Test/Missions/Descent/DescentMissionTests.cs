using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Context.World;
using Rasa.Test.Missions.Wilderness;
using Rasa.Structures.World;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentMissionTests
    {
        internal static readonly uint[] MissionIds = { 1348, 1351, 1359, 1405, 1406, 1461, 1462, 1463, 1464, 1465, 1466, 1467, 1468, 1470, 1471, 1488, 1489, 1490, 1496, 1502, 1503, 1504, 1505, 1528, 1539, 1542, 1550, 1552, 1553, 1554, 1556, 1557, 1558, 1561, 1563, 1770, 1771, 1772, 1773 };
        internal const int Indicators = 118;
        private const string Revision = "descent_1_16_5";

        [TestMethod]
        public void DescentMatchesTheClientAndLoads()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var report = h.Manager.LoadMissions();
            var errors = report.Diagnostics.Where(d => d.ContentRevision == Revision).Select(d => d.ToOperatorMessage()).ToArray();
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.IsFalse(report.BlocksReadiness);
            var definitions = h.World.MissionContentDefinitionEntries.AsNoTracking().Where(d => d.ContentRevision == Revision && d.Enabled).ToArray();
            CollectionAssert.AreEquivalent(MissionIds, definitions.Select(d => d.MissionId).ToArray());
            foreach (var d in definitions)
            {
                Assert.IsTrue(h.Manager.LoadedMissions[d.MissionId].IsOperational);
                Assert.AreEqual<uint?>(10000050, d.CategoryId);
                Assert.AreEqual<uint?>(d.MissionId switch { 1772 => 510194U, 1405 => 820011U, 1406 => 820001U, 1461 => 820024U, 1552 or 1556 => 820043U, 1557 => 820045U, 1554 => 820044U, 1553 => 510155U, 1558 => 510156U, 1502 => 820042U, 1503 => 820040U, 1504 => 820041U, 1505 => 820036U, 1528 => 820033U, 1462 or 1770 => 820013U, 1463 => 820016U, 1464 => 820001U, 1465 => 820017U, 1466 => 510153U, 1467 => 820023U, 1468 => 820024U, 1470 => 820021U, 1471 => 510155U, 1488 or 1550 => 510158U, 1563 => 510158U, 1561 => 510156U, 1489 or 1490 or 1496 or 1771 or 1773 => null, 1539 or 1542 => 820002U, _ => 820007U }, d.GiverId);
                Assert.AreEqual<uint?>(d.MissionId switch { 1770 or 1772 => 510194U, 1405 => 820011U, 1406 => 820001U, 1461 => 820033U, 1552 => 820044U, 1557 => 820045U, 1553 or 1556 or 1558 => 820043U, 1502 => 820042U, 1503 => 820041U, 1504 or 1505 => 820037U, 1528 => 820036U, 1462 => 820013U, 1463 => 820016U, 1464 or 1554 or 1771 or 1773 => null, 1465 => 510156U, 1466 => 510155U, 1467 => 820023U, 1468 => 820024U, 1470 => 510158U, 1471 => 510155U, 1488 or 1550 => null, 1563 => 510158U, 1561 => 510156U, 1489 or 1490 => 820022U, 1496 => 820001U, 1539 or 1542 => 820002U, 1351 => 820010U, _ => 820007U }, d.ReceiverId);
                Assert.AreEqual<uint?>(d.MissionId switch { 1772 => 17663U, 1773 => 17668U, 1771 => 17658U, 1770 => 17653U, 1348 => 10992U, 1351 => 11040U, 1359 => 11178U, 1405 => 12086U, 1406 => 12091U, 1461 => 13010U, 1462 => 13023U, 1463 => 13028U, 1464 => 13033U, 1465 => 13038U, 1466 => 13043U, 1467 => 13048U, 1468 => 13053U, 1470 => 13067U, 1471 => 13072U, 1488 => 13287U, 1489 => 13301U, 1490 => 13306U, 1552 => 14086U, 1556 => 14106U, 1557 => 14111U, 1554 => 14096U, 1553 => 14091U, 1558 => 14133U, 1550 => 14034U, 1496 => 13347U, 1502 => 13415U, 1503 => 13423U, 1504 => 13430U, 1505 => 13435U, 1528 => 13635U, 1539 => 13894U, 1561 => 14181U, 1563 => 14261U, _ => 13952U }, d.ClientNameTextId);
            }
            var steps = h.World.MissionObjectiveDefinitionEntries.AsNoTracking().Where(o => o.ContentRevision == Revision)
                .OrderBy(o => o.MissionId).ThenBy(o => o.ObjectiveId).ToArray();
            CollectionAssert.AreEqual(new uint[] { 11002,11004,11019,11021,11027,11032,11029,
                11102,11107,11129,13412,11129,11318,11320,11322,12251,13215,13218,13021,13018,17597,17599,13208,13211,13950,13950,
                14146,14158,14152,14168,13371,13376,13163,13099,13101,13103,13105,13229,14219,13292,13295,13298,14116,14127,
                13352,13355,13358,13404,13420,13668,13670,13672,13428,13827,13440,13615,13633,13640,13642,13944,13947,14212,14214,14217,14039,14042,14045,14204,14269,14275,14277,14279,14226,14244,14241,14259,14192,14192,14272,14189,14186,14266,17744,17746,17706,17710,17708,17714,17716,17712,17700,17702,17698,17704,17727,17729,17731,17742,17718,17720,18062 },
                steps.Select(o => (uint)o.ClientNameTextId).ToArray());
            foreach (var step in steps)
                Assert.AreEqual(step.ClientNameTextId + 1, step.ClientBodyTextId);
            Assert.AreEqual<uint?>(18064, steps.Single(o => o.MissionId == 1773 && o.ObjectiveId == 3).ClientCounter0TextId);
            Assert.AreEqual<uint?>(13422, steps.Single(o => o.MissionId == 1502 && o.ObjectiveId == 1).ClientCounter0TextId);
            Assert.AreEqual<uint?>(13165, steps.Single(o => o.MissionId == 1467).ClientCounter0TextId);
            Assert.AreEqual<uint?>(13946, steps.Single(o => o.MissionId == 1539 && o.ObjectiveId == 1).ClientCounter0TextId);
            Assert.AreEqual<uint?>(13949, steps.Single(o => o.MissionId == 1539 && o.ObjectiveId == 2).ClientCounter0TextId);
            Assert.AreEqual<uint?>(13373, steps.Single(o => o.MissionId == 1466 && o.ObjectiveId == 1).ClientCounter0TextId);
            Assert.AreEqual<uint?>(14191, steps.Single(o => o.MissionId == 1561 && o.ObjectiveId == 1).ClientCounter0TextId);
            Assert.AreEqual<uint?>(14268, steps.Single(o => o.MissionId == 1563).ClientCounter0TextId);
            long Count(string sql) => h.World.Database.SqlQueryRaw<long>("SELECT COUNT(*) AS Value FROM " + sql).Single();
            Assert.AreEqual(1L, Count("creature c JOIN npc_package p ON p.id=c.id WHERE c.id=820011 AND c.name_id=9545 AND p.package_id=1656"));
            Assert.AreEqual(1L, Count("creature c JOIN npc_package p ON p.id=c.id WHERE c.id=820012 AND c.name_id=9688 AND p.package_id=1772"));
            Assert.AreEqual(1L, Count("creature WHERE id=820014 AND name_id=9689"));
            Assert.AreEqual(1L, Count("creature WHERE id=820015 AND class_id=7120 AND level=46"));
            CollectionAssert.AreEquivalent(new uint[] { 36359, 21120, 39876, 28654 },
                h.World.MissionRewardItemEntries.AsNoTracking().Where(r => r.ContentRevision == Revision && r.MissionId == 1471)
                    .Select(r => r.ItemTemplateId).ToArray());
            var evidence = h.World.MissionEvidenceEntries.AsNoTracking().Where(e => e.ContentRevision == Revision).ToArray();
            foreach (var missionId in MissionIds)
            {
                var entries = evidence.Where(e => e.MissionId == missionId).ToArray();
                Assert.AreEqual(1.0, entries.Single(e => e.SourceKind == MissionEvidenceSourceKind.Client).Confidence);
                var estimates = entries.Where(e => e.SourceKind == MissionEvidenceSourceKind.Reconstruction).ToArray();
                Assert.HasCount(missionId is 1471 or 1772 ? 2 : 1, estimates);
                foreach (var estimate in estimates)
                {
                    Assert.AreEqual(0.3, estimate.Confidence);
                    StringAssert.StartsWith(estimate.ReconstructionNote, "ESTIMATE");
                }
            }
            var markers = h.World.MissionIndicatorEntries.AsNoTracking().Where(o => o.ContentRevision == Revision).ToArray();
            Assert.HasCount(Indicators, markers);
            Assert.AreEqual(255U, markers.Single(o => o.MissionId == 1539 && o.ObjectiveId == 1).IndicatorId);
        }

        [TestMethod]
        public void RollbackRestoresHubAndOfficers()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            VerifyRoundTrip(h.World);
        }

        internal static void VerifyRoundTrip(WorldContext world)
        {
            string EncodingBinding() => world.Database.SqlQueryRaw<string>(
                "SELECT bindings AS Value FROM mission_scene_binding WHERE mission_id=1471 AND content_revision='descent_1_16_5'").Single();
            const string HunterWeapons = "creature_appearance WHERE id IN (820027,820039) AND slot_id=13";
            void CheckZone()
            {
                foreach (var id in new[] { 820027, 820039 })
                    Assert.AreEqual(1L, Count(HunterWeapons + $" AND id={id} AND Class_id=10171 AND color=1"));
                Assert.AreEqual(2L, Count(HunterWeapons));
                StringAssert.Contains(EncodingBinding(), "\"creatureIds\":[820018,531024],\"spawnPoolIds\":[820018,531137,531143,531151,531152,531161,531168]");
                var enabled = world.MissionContentDefinitionEntries.AsNoTracking()
                    .Where(d => d.ContentRevision == Revision && d.Enabled).Select(d => d.MissionId).ToArray();
                CollectionAssert.AreEquivalent(MissionIds, enabled);
                Assert.AreEqual(Indicators, world.MissionIndicatorEntries.Count(i => i.ContentRevision == Revision));
                Assert.AreEqual(2d, world.MissionAreaEntries.AsNoTracking()
                    .Single(a => a.MissionId == 1772 && a.ContentRevision == Revision && a.AreaId == 2).ExtentY);
            }

            CheckZone();
            var migrator = world.GetService<IMigrator>();
            long Count(string sql) => world.Database.SqlQueryRaw<long>("SELECT COUNT(*) AS Value FROM " + sql).Single();
            void Check()
            {
                Assert.AreEqual(2L, Count("local_teleporter_link WHERE (from_teleporter_id=363 AND to_teleporter_id=384) OR (from_teleporter_id=384 AND to_teleporter_id=363)"));
                Assert.AreEqual(1L, Count("teleporter WHERE id=363 AND type=1 AND pos_z<0"));
                Assert.AreEqual(1L, Count("spawnpool WHERE id=510157 AND pos_y=714"));
                Assert.AreEqual(6L, Count("spawnpool WHERE id BETWEEN 820001 AND 820006"));
            }
            Check();
            Assert.AreEqual(5L, Count("spawnpool WHERE id BETWEEN 820011 AND 820015"));
            Assert.AreEqual(1L, Count("creature WHERE id=820016 AND name_id=9543"));
            Assert.AreEqual(1L, Count("creature c JOIN npc_package p ON p.id=c.id WHERE c.id=820017 AND c.name_id=9332 AND p.package_id=1456"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1466 AND objective_id=2 AND npc_package_id=1460 AND player_flag_id=1"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1466 AND objective_id=1 AND subject_id=820020 AND counter_id=0 AND target_value=1"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1466 AND objective_id=1 AND duration_seconds=30"));
            Assert.AreEqual(1L, Count("creature WHERE id=820020 AND name_id=9331 AND class_id=6340 AND action1=0"));
            CollectionAssert.AreEquivalent(new uint[] { 122033, 122031, 122032, 122037 },
                world.MissionRewardItemEntries.AsNoTracking().Where(r => r.ContentRevision == Revision && r.MissionId == 1466)
                    .Select(r => r.ItemTemplateId).ToArray());
            Assert.AreEqual(1L, Count("creature WHERE id=820021 AND class_id=3846 AND name_id=9690 AND faction=1"));
            Assert.AreEqual(2L, Count("mission_trigger WHERE mission_id=1470 AND objective_id=1 AND npc_package_id=1777 AND player_flag_id=1"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=820021 AND abs(pos_z-40.16)<0.01"));
            foreach (var mission in new uint[] { 1488, 1550 })
            {
                Assert.AreEqual(3L, Count($"mission_trigger WHERE mission_id={mission} AND npc_package_id=1773+objective_id AND player_flag_id=1"));
                CollectionAssert.AreEquivalent(new uint[] { 26687, 22465, 122508, 45976 },
                    world.MissionRewardItemEntries.AsNoTracking().Where(r => r.ContentRevision == Revision && r.MissionId == mission)
                        .Select(r => r.ItemTemplateId).ToArray());
            }
            Assert.AreEqual(1L, Count("creature c JOIN npc_package p ON p.id=c.id WHERE c.id=820022 AND c.name_id=9693 AND p.package_id=1778"));
            Assert.AreEqual(2L, Count("mission_trigger WHERE mission_id IN (1489,1490) AND objective_id=1 AND npc_package_id=1778 AND player_flag_id=1"));
            Assert.AreEqual(2L, Count("mission_trigger WHERE mission_id IN (1489,1490) AND objective_id=1 AND duration_seconds=600"));
            Assert.AreEqual(1L, Count("creature WHERE id=820023 AND name_id=9705"));
            Assert.AreEqual(4L, Count("mission_indicator WHERE mission_id=1467"));
            Assert.AreEqual(4L, Count("mission_trigger WHERE mission_id=1468 AND subject_id=820024+objective_id AND counter_id=0 AND target_value=1"));
            Assert.AreEqual(4L, Count("mission_indicator WHERE mission_id=1468"));
            Assert.AreEqual(5L, Count("spawnpool WHERE id BETWEEN 820024 AND 820028"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1563 AND subject_id=820029 AND counter_id=0 AND target_value=15"));
            Assert.AreEqual(3L, Count("spawnpool WHERE id BETWEEN 820029 AND 820031 AND creature_1_Id=820029"));
            Assert.AreEqual(6L, Count("spawnpool_patrol WHERE pool_id BETWEEN 820029 AND 820031"));
            Assert.AreEqual(2L, Count("mission_trigger WHERE mission_id=1771 AND objective_id=3"));
            Assert.AreEqual(12L, Count("mission_trigger WHERE mission_id=1773 AND objective_id=3 AND target_value=10"));
            Assert.AreEqual(1L, Count("spawnpool p JOIN creature c ON c.id=p.creature_1_Id JOIN creature_action a ON a.id=c.action1 " +
                "WHERE p.id=820054 AND p.map_context_id=1823 AND p.mode=0 AND c.id=820054 AND c.name_id=10179 AND c.class_id=25605 " +
                "AND a.action_id=203 AND a.action_arg_id=1 AND p.creature_2_Id=820053 AND p.creature_2_min_count=2 AND p.creature_2_max_count=2"));
            Assert.AreEqual(8L, Count("mission_trigger WHERE mission_id=1772"));
            Assert.AreEqual(1L, Count("mission_area WHERE mission_id=1772 AND area_id=2 AND extent_y=2"));
            migrator.Migrate("20271227004000_Descent_encodings");
            Assert.AreEqual(0L, Count(HunterWeapons));
            world.Database.ExecuteSqlRaw("INSERT INTO creature_appearance (id,slot_id,Class_id,color) VALUES (820027,13,3782,7)");
            migrator.Migrate("20271227004100_Descent_hunter_shields");
            Assert.AreEqual(2L, Count(HunterWeapons));
            Assert.AreEqual(1L, Count(HunterWeapons + " AND id=820039 AND Class_id=10171"));
            migrator.Migrate("20271227004000_Descent_encodings");
            Assert.AreEqual(1L, Count(HunterWeapons));
            Assert.AreEqual(1L, Count(HunterWeapons + " AND id=820027 AND Class_id=3782 AND color=7"));
            world.Database.ExecuteSqlRaw("DELETE FROM " + HunterWeapons + " AND id=820027 AND Class_id=3782 AND color=7");
            migrator.Migrate("20271227003900_Descent_bridge");
            StringAssert.Contains(EncodingBinding(), "\"creatureIds\":[820018]");
            Assert.IsFalse(EncodingBinding().Contains("spawnPoolIds"));
            Assert.AreEqual(0L, Count("mission_evidence WHERE mission_id=1471 AND evidence_id=4"));
            migrator.Migrate("20271227003800_Descent_secret");
            Assert.AreEqual(1L, Count("mission_area WHERE mission_id=1772 AND area_id=2 AND extent_y=6"));
            Assert.AreEqual(0L, Count("mission_evidence WHERE mission_id=1772 AND evidence_id=4"));
            migrator.Migrate("20271227003700_Descent_protector");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1772"));
            migrator.Migrate("20271227003600_Descent_holograms");
            foreach (var table in new[] { "spawnpool", "creature", "creature_stat", "creature_action" })
                Assert.AreEqual(0L, Count(table + " WHERE id=820054"));
            Assert.AreEqual(1L, Count("creature c JOIN creature_stat s ON s.id=c.id JOIN creature_action a ON a.id=c.action1 " +
                "JOIN creature_appearance w ON w.id=c.id WHERE c.id=820053 AND c.class_id=25604 AND c.level=50 AND c.faction=0 " +
                "AND s.health=13200 AND a.action_id=1 AND a.action_arg_id=116 AND w.slot_id=13 AND w.class_id=6238"));
            migrator.Migrate("20271227003500_Descent_nests");
            foreach (var table in new[] { "creature", "creature_stat", "creature_action", "creature_appearance" })
                Assert.AreEqual(0L, Count(table + " WHERE id=820053"));
            migrator.Migrate("20271227003400_Descent_warnets");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1773"));
            Assert.AreEqual(12L, Count("world_destructible WHERE map_context_id=1823 AND class_id=21805 AND creature_id=820051 AND creature_count=2"));
            Assert.AreEqual(1L, Count("spawnpool WHERE map_context_id=1823 AND id=820052 AND creature_1_Id=820052"));
            migrator.Migrate("20271227003300_Descent_excavations");
            Assert.AreEqual(0L, Count("world_destructible WHERE map_context_id=1823 AND class_id=21805"));
            Assert.AreEqual(1L, Count("world_destructible WHERE map_context_id=1823 AND id=572006"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id=820052"));
            Assert.AreEqual(0L, Count("creature WHERE id IN (820051,820052)"));
            Assert.AreEqual(0L, Count("creature_stat WHERE id IN (820051,820052)"));
            Assert.AreEqual(0L, Count("creature_action WHERE id=820052"));
            migrator.Migrate("20271227003200_Descent_shafts");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1771"));
            Assert.AreEqual(4L, Count("teleporter WHERE id BETWEEN 1000 AND 1003 AND map_context_id=1823 AND type=1 AND class_id=29648"));
            Assert.AreEqual(4L, Count("local_teleporter_link WHERE (from_teleporter_id IN (1000,1002) AND to_teleporter_id=from_teleporter_id+1) OR (from_teleporter_id IN (1001,1003) AND to_teleporter_id=from_teleporter_id-1)"));
            migrator.Migrate("20271227003100_Descent_stalkers");
            Assert.AreEqual(0L, Count("local_teleporter_link WHERE from_teleporter_id BETWEEN 1000 AND 1003 OR to_teleporter_id BETWEEN 1000 AND 1003"));
            Assert.AreEqual(0L, Count("teleporter WHERE id BETWEEN 1000 AND 1003"));
            Assert.AreEqual(2L, Count("spawnpool WHERE id IN (820048,820049) AND map_context_id=1823 AND mode=2 AND creature_1_Id=820048 AND creature_2_Id=id+1"));
            migrator.Migrate("20271227003000_Descent_ford");
            Assert.AreEqual(0L, Count("spawnpool WHERE id IN (820048,820049)"));
            Assert.AreEqual(0L, Count("creature WHERE id BETWEEN 820048 AND 820050"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1770 AND objective_id=2 AND duration_seconds=600"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=510194 AND pos_x=312 AND pos_z=-183"));
            migrator.Migrate("20271227002900_Descent_grotto");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1770"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=510194 AND ABS(pos_y-231.8)<0.01"));
            Assert.AreEqual(2L, Count("map_link WHERE id IN (820103,820104) AND enabled=1 AND radius=4"));
            Assert.AreEqual(1L, Count("teleporter WHERE id=595 AND type=5 AND map_context_id=1823"));
            migrator.Migrate("20271227002800_Descent_holding");
            Assert.AreEqual(0L, Count("map_link WHERE id IN (820103,820104)"));
            Assert.AreEqual(1L, Count("teleporter WHERE id=595 AND type=1 AND map_context_id=1823"));
            Assert.AreEqual(12L, Count("mission_trigger WHERE mission_id=1556 AND target_value=6"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1556 AND npc_package_id=1938 AND player_flag_id=1"));
            migrator.Migrate("20271227002700_Descent_waves");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1556"));
            Assert.AreEqual(2L, Count("spawnpool WHERE id IN (820046,820047) AND mode=2 AND creature_1_Id=820018 AND map_context_id=2156 AND respown_time=300"));
            migrator.Migrate("20271227002600_Descent_distraction");
            Assert.AreEqual(0L, Count("spawnpool WHERE id IN (820046,820047)"));
            Assert.AreEqual(1L, Count("mission_area WHERE mission_id=1557 AND map_context_id=2156 AND radius=4"));
            migrator.Migrate("20271227002500_Descent_sides");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1557"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id=820045"));
            Assert.AreEqual(2L, Count("mission_trigger WHERE mission_id=1554 AND npc_package_id IN (1487,1792) AND player_flag_id=1"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=510144 AND map_context_id=2051 AND ABS(pos_x+1124.4)<0.01 AND ABS(pos_y-236.92)<0.01 AND ABS(pos_z+671.4)<0.01"));
            migrator.Migrate("20271227002400_Descent_race");
            Assert.AreEqual(1L, Count("spawnpool WHERE id=510144 AND ABS(pos_x+1048.8)<0.01 AND ABS(pos_z+622.1)<0.01"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1554"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1552 AND duration_seconds=1800"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1552 AND npc_package_id=1940 AND player_flag_id=1"));
            migrator.Migrate("20271227002300_Descent_sanctuary");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1552"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id=820044"));
            Assert.AreEqual(2L, Count("teleporter WHERE id IN (942,943) AND map_context_id=2156 AND type=1 AND class_id=29648"));
            Assert.AreEqual(2L, Count("local_teleporter_link WHERE (from_teleporter_id=942 AND to_teleporter_id=943) OR (from_teleporter_id=943 AND to_teleporter_id=942)"));
            migrator.Migrate("20271227002200_Descent_refuge");
            Assert.AreEqual(0L, Count("local_teleporter_link WHERE from_teleporter_id IN (942,943) OR to_teleporter_id IN (942,943)"));
            Assert.AreEqual(0L, Count("teleporter WHERE id IN (942,943)"));
            Assert.AreEqual(2L, Count("map_link WHERE id IN (820101,820102)"));
            Assert.AreEqual(2L, Count("mission_trigger WHERE mission_id IN (1553,1558) AND npc_package_id=1938"));
            migrator.Migrate("20271227002100_Descent_power_grab");
            Assert.AreEqual(0L, Count("map_link WHERE id IN (820101,820102)"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id IN (1553,1558)"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id=820043"));
            Assert.AreEqual(3L, Count("mission_indicator WHERE mission_id=1502 AND indicator_id=243"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=820042 AND map_context_id=2163"));
            migrator.Migrate("20271227002000_Descent_albright");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1502"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id=820042"));
            Assert.AreEqual(0L, Count("creature WHERE id=820042"));
            Assert.AreEqual(2L, Count("spawnpool p JOIN mission_indicator i ON p.pos_x=i.pos_x AND p.pos_y=i.pos_y AND p.pos_z=i.pos_z WHERE p.id IN (820038,820039) AND p.radius=0 AND i.mission_id=1505"));
            Assert.AreEqual(2L, Count("spawnpool WHERE id IN (820040,820041) AND map_context_id=2163"));
            Assert.AreEqual(1L, Count("npc_package WHERE id=820037 AND package_id=1790"));
            migrator.Migrate("20271227001900_Descent_kayle");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id IN (1503,1504)"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id IN (820040,820041)"));
            Assert.AreEqual(0L, Count("npc_package WHERE id=820037"));
            Assert.AreEqual(1L, Count("spawnpool p JOIN mission_indicator i ON p.pos_x=i.pos_x AND p.pos_y=i.pos_y AND p.pos_z=i.pos_z WHERE p.id=820036 AND i.mission_id=1528 AND i.objective_id=2 AND p.pos_z=4.02"));
            migrator.Migrate("20271227001800_Descent_tenacity");
            Assert.AreEqual(1L, Count("spawnpool WHERE id=820036 AND pos_z=43.98"));
            Assert.AreEqual(1L, Count("mission_indicator WHERE mission_id=1528 AND objective_id=2 AND pos_z=43.9795"));
            Assert.AreEqual(3L, Count("spawnpool WHERE id BETWEEN 820037 AND 820039 AND map_context_id=2163"));
            migrator.Migrate("20271227001700_Descent_outpost");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1505"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id BETWEEN 820037 AND 820039"));
            Assert.AreEqual(0L, Count("creature WHERE id IN (820037,820039)"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1528 AND objective_id=2 AND npc_package_id=1791 AND player_flag_id=1"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=820036 AND map_context_id=2163 AND creature_1_Id=820036"));
            migrator.Migrate("20271227001600_Descent_reinforcements");
            Assert.AreEqual(0L, Count("creature WHERE id=820036"));
            Assert.AreEqual(0L, Count("npc_package WHERE id=820036"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1528"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1461 AND objective_id=3 AND npc_package_id=1753 AND player_flag_id=1"));
            Assert.AreEqual(2L, Count("spawnpool WHERE id BETWEEN 820032 AND 820035"));
            migrator.Migrate("20271227001500_Descent_guard");
            Assert.AreEqual(0L, Count("creature WHERE id BETWEEN 820032 AND 820035"));
            Assert.AreEqual(0L, Count("npc_package WHERE id=820032"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1461"));
            migrator.Migrate("20271227001400_Descent_drill");
            Assert.AreEqual(0L, Count("spawnpool_patrol WHERE pool_id BETWEEN 820029 AND 820031"));
            Assert.AreEqual(0L, Count("creature WHERE id=820029"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1563"));
            migrator.Migrate("20271227001300_Descent_beacon");
            Assert.AreEqual(0L, Count("spawnpool_patrol WHERE pool_id=820026"));
            Assert.AreEqual(0L, Count("creature WHERE id BETWEEN 820024 AND 820028"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1468"));
            migrator.Migrate("20271227001200_Descent_wolves");
            Assert.AreEqual(0L, Count("creature WHERE id=820023"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1467"));
            migrator.Migrate("20271227001100_Descent_seismic");
            foreach (var table in new[] { "creature", "creature_appearance", "npc_package", "spawnpool" })
                Assert.AreEqual(0L, Count($"{table} WHERE id=820022"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id IN (1489,1490)"));
            migrator.Migrate("20271227001000_Descent_dobeck");
            Assert.AreEqual(1L, Count("spawnpool WHERE id=820021 AND pos_z=445"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id IN (1488,1550)"));
            migrator.Migrate("20271227000900_Descent_fortuna");
            Assert.AreEqual(0L, Count("creature WHERE id=820021"));
            Assert.AreEqual(0L, Count("spawnpool WHERE id=820021"));
            Assert.AreEqual(0L, Count("spawnpool_pose WHERE id=820021"));
            Assert.AreEqual(0L, Count("creature_appearance WHERE id=820021"));
            Assert.AreEqual(0L, Count("mission_content_definition WHERE mission_id=1470"));
            migrator.Migrate("20271227000800_Descent_merrick");
            Assert.AreEqual(0L, Count("creature WHERE id=820020"));
            Assert.AreEqual(0L, Count("creature_appearance WHERE id=820020"));
            Assert.AreEqual(0L, Count("creature_stat WHERE id=820020"));
            Assert.AreEqual(14L, Count("mission_content_definition WHERE content_revision='descent_1_16_5'"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1561 AND objective_id=2 AND npc_package_id=1457 AND player_flag_id=1"));
            Assert.AreEqual(1L, Count("mission_trigger WHERE mission_id=1561 AND objective_id=1 AND subject_id=820019 AND counter_id=0 AND target_value=1"));
            Assert.AreEqual(6L, Count("creature_appearance WHERE id=820019"));
            migrator.Migrate("20271227000700_Descent_mal_routes");
            Assert.AreEqual(0L, Count("creature WHERE id=820019"));
            Assert.AreEqual(0L, Count("creature_appearance WHERE id=820019"));
            Assert.AreEqual(0L, Count("creature_stat WHERE id=820019"));
            Assert.AreEqual(6L, Count("local_teleporter_link WHERE from_teleporter_id BETWEEN 936 AND 941"));
            Assert.AreEqual(1L, Count("mission_indicator WHERE mission_id=1465 AND objective_id=1 AND pos_x=545 AND pos_z=164"));
            migrator.Migrate("20271227000600_Descent_mal_dys");
            Assert.AreEqual(0L, Count("local_teleporter_link WHERE from_teleporter_id BETWEEN 936 AND 941 OR to_teleporter_id BETWEEN 936 AND 941"));
            Assert.AreEqual(0L, Count("teleporter WHERE id BETWEEN 936 AND 941"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=510155 AND ABS(pos_x-543.9)<0.001 AND pos_y=471.12 AND pos_z=401.5"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=510156 AND ABS(pos_x-540.2)<0.001 AND pos_y=471.72 AND pos_z=401.5"));
            Assert.AreEqual(1L, Count("mission_indicator WHERE mission_id=1465 AND objective_id=1 AND pos_x=540.2 AND pos_z=401.5"));
            migrator.Migrate("20271227000500_Descent_artifact_kits");
            Assert.AreEqual(0L, Count("creature WHERE id IN (820017,820018)"));
            Assert.AreEqual(10L, Count("mission_content_definition WHERE content_revision='descent_1_16_5'"));
            migrator.Migrate("20271227000400_Descent_digs");
            Assert.AreEqual(0L, Count("creature WHERE id=820016"));
            Assert.AreEqual(9L, Count("mission_content_definition WHERE content_revision='descent_1_16_5'"));
            migrator.Migrate("20271227000300_Descent_club_routes");
            Assert.AreEqual(0L, Count("creature WHERE id BETWEEN 820011 AND 820015"));
            Assert.AreEqual(0L, Count("npc_package WHERE id IN (820011,820012)"));
            Assert.AreEqual(6L, Count("mission_content_definition WHERE content_revision='descent_1_16_5'"));
            migrator.Migrate("20271227000200_Descent_officers_club");
            Assert.AreEqual(0L, Count("mission_objective_definition WHERE mission_id=1351 AND objective_id=1001"));
            Assert.AreEqual(1L, Count("mission_area WHERE mission_id=1348 AND pos_y=720"));
            migrator.Migrate("20271227000100_Descent_fort_virgil");
            Check();
            Assert.AreEqual(0L, Count("creature WHERE id BETWEEN 820007 AND 820010"));
            Assert.AreEqual(3L, Count("mission_content_definition WHERE content_revision='descent_1_16_5'"));
            migrator.Migrate("20271224000200_Abyss_recharger_geometry");
            Assert.AreEqual(0L, Count("mission_content_definition WHERE content_revision='descent_1_16_5'"));
            Assert.AreEqual(0L, Count("creature WHERE id BETWEEN 820001 AND 820006"));
            Assert.AreEqual(1L, Count("teleporter WHERE id=363 AND type=2 AND pos_z>0"));
            Assert.AreEqual(1L, Count("spawnpool WHERE id=510157 AND pos_y>737"));
            migrator.Migrate();
            Check();
            CheckZone();
        }
    }
}
