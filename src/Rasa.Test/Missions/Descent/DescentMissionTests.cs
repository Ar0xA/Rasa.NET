using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Test.Missions.Wilderness;
using Rasa.Structures.World;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentMissionTests
    {
        internal static readonly uint[] MissionIds = { 1348, 1351, 1359, 1496, 1539, 1542 };
        internal const int Indicators = 20;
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
                Assert.AreEqual<uint?>(d.MissionId switch { 1496 => null, 1539 or 1542 => 820002U, _ => 820007U }, d.GiverId);
                Assert.AreEqual<uint?>(d.MissionId switch { 1496 => 820001U, 1539 or 1542 => 820002U, 1351 => 820010U, _ => 820007U }, d.ReceiverId);
                Assert.AreEqual<uint?>(d.MissionId switch { 1348 => 10992U, 1351 => 11040U, 1359 => 11178U, 1496 => 13347U, 1539 => 13894U, _ => 13952U }, d.ClientNameTextId);
            }
            var steps = h.World.MissionObjectiveDefinitionEntries.AsNoTracking().Where(o => o.ContentRevision == Revision)
                .OrderBy(o => o.MissionId).ThenBy(o => o.ObjectiveId).ToArray();
            CollectionAssert.AreEqual(new uint[] { 11002,11004,11019,11021,11027,11032,11029,
                11102,11107,11129,13412,11129,11318,11320,11322,13352,13355,13358,13404,13944,13947,14212,14214,14217 },
                steps.Select(o => (uint)o.ClientNameTextId).ToArray());
            foreach (var step in steps)
                Assert.AreEqual(step.ClientNameTextId + 1, step.ClientBodyTextId);
            Assert.AreEqual<uint?>(13946, steps[19].ClientCounter0TextId);
            Assert.AreEqual<uint?>(13949, steps[20].ClientCounter0TextId);
            var evidence = h.World.MissionEvidenceEntries.AsNoTracking().Where(e => e.ContentRevision == Revision).ToArray();
            foreach (var missionId in MissionIds)
            {
                var entries = evidence.Where(e => e.MissionId == missionId).ToArray();
                Assert.AreEqual(1.0, entries.Single(e => e.SourceKind == MissionEvidenceSourceKind.Client).Confidence);
                var estimate = entries.Single(e => e.SourceKind == MissionEvidenceSourceKind.Reconstruction);
                Assert.AreEqual(0.3, estimate.Confidence);
                StringAssert.StartsWith(estimate.ReconstructionNote, "ESTIMATE");
            }
            var markers = h.World.MissionIndicatorEntries.AsNoTracking().Where(o => o.ContentRevision == Revision).ToArray();
            Assert.HasCount(Indicators, markers);
            Assert.AreEqual(255U, markers.Single(o => o.MissionId == 1539 && o.ObjectiveId == 1).IndicatorId);
        }

        [TestMethod]
        public void RollbackRestoresHubAndOfficers()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var migrator = h.World.GetService<IMigrator>();
            long Count(string sql) => h.World.Database.SqlQueryRaw<long>("SELECT COUNT(*) AS Value FROM " + sql).Single();
            void Check()
            {
                Assert.AreEqual(2L, Count("local_teleporter_link WHERE (from_teleporter_id=363 AND to_teleporter_id=384) OR (from_teleporter_id=384 AND to_teleporter_id=363)"));
                Assert.AreEqual(1L, Count("teleporter WHERE id=363 AND type=1 AND pos_z<0"));
                Assert.AreEqual(1L, Count("spawnpool WHERE id=510157 AND pos_y=714"));
                Assert.AreEqual(6L, Count("spawnpool WHERE id BETWEEN 820001 AND 820006"));
            }
            Check();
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
        }
    }
}
