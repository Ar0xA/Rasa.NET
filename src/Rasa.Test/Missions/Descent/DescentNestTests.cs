using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Packets.Mission.Server;
using Rasa.Structures;
using Rasa.Structures.World;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using Hives = Rasa.Managers.PlacedDestructibles;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    [DoNotParallelize]
    public class DescentNestTests
    {
        private const uint Mission = 1773;

        [TestCleanup]
        public void Restore()
        {
            Hives.Load(null);
            Hives.Reset();
        }

        private static MapChannel Enter(WildernessRuntimeTestHarness h)
        {
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            Hives.Load(h.World.Set<WorldDestructibleEntry>().AsNoTracking()
                .Where(row => row.MapContextId == 1823 && row.ClassId == 21805).ToList());
            Hives.Place(copy);
            return copy;
        }

        private static void Walk(WildernessRuntimeTestHarness h, Vector3 from, Vector3 to)
        {
            h.MoveTo(to);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
        }

        private static uint Count(Client client) => client.Player.Missions[Mission].Objectives[3].Counters[0];

        [TestMethod]
        public void LandingOffersAgainAfterReturningThroughTheOtherShaft()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var copy = Enter(h);
            var (_, ride) = DescentMalRoutesTests.LoadPassages(h, copy, 1000, 1003);
            Walk(h, new(250, 198, -171), new(250, 193, -156));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, 1771));
            Walk(h, new(214, 162, -14), new(184, 161, -19));
            ride(1002, 1003);
            Walk(h, new(60, 145, -136), new(60, 145, -130));
            Assert.IsTrue(h.Drain().OfType<DispenseRadioMissionPacket>().Any(p => p.MissionId == Mission));
            Assert.AreEqual(MissionObjectiveState.Completed, h.Client.Player.Missions[1771].Objectives[3].State);
            ride(1003, 1002);
            ride(1000, 1001);
            h.Drain();
            Walk(h, new(60, 145, -87), new(59, 145, -81));
            Assert.IsTrue(h.Drain().OfType<DispenseRadioMissionPacket>().Any(p => p.MissionId == Mission));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, Mission));
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void EitherShaftTenDistinctHivesAndQueenPayOnce(int choice)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var copy = Enter(h);
            var hives = Hives.On(copy).OrderBy(live => live.Placement.Id).ToArray();
            Assert.HasCount(12, hives);
            Walk(h, new(60, 159, -136), new(60, 159, -130));
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, Mission));
            h.Drain();
            if (choice % 2 == 0)
                Walk(h, new(60, 145, -136), new(60, 145, -130));
            else
                Walk(h, new(60, 145, -87), new(59, 145, -81));
            Assert.AreEqual(1, h.Drain().OfType<DispenseRadioMissionPacket>().Count(p => p.MissionId == Mission));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, Mission));
            Assert.AreEqual(0U, Count(h.Client));

            var extra = Hives.PutDown(copy, (EntityClasses)21805, hives[0].Object.Position, 0);
            Assert.IsTrue(Hives.Destroy(extra, h.Client.Player));
            Assert.AreEqual(0U, Count(h.Client));

            void Destroy(int i)
            {
                var hive = hives[i];
                h.MoveTo(hive.Object.Position - Vector3.UnitY * 7);
                Assert.IsTrue(Hives.Destroy(hive, h.Client.Player));
            }

            void Queen()
            {
                Walk(h, new(-55, 134, -189), new(-68, 134, -195));
                Assert.AreEqual(MissionObjectiveState.Incomplete, h.Client.Player.Missions[Mission].Objectives[1].State);
                Walk(h, new(-55, 114, -189), new(-68, 114, -195));
                Assert.AreEqual(MissionObjectiveState.Completed, h.Client.Player.Missions[Mission].Objectives[1].State);
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                AshenScavengerTests.KillForGood(h, copy, Alive(copy).Single(c => c.DbId == 820052));
                Assert.AreEqual(MissionObjectiveState.Completed, h.Client.Player.Missions[Mission].Objectives[2].State);
            }

            if (choice < 2) Queen();
            Destroy(11);
            W.Reload(h);
            Hives.Respawn(hives[11]);
            Destroy(11);
            Assert.AreEqual(1U, Count(h.Client));
            for (var i = 0; i < 8; i++) Destroy(i);
            Assert.AreEqual(9U, Count(h.Client));
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, Mission, choice, null));
            Destroy(9);
            Assert.AreEqual(10U, Count(h.Client));
            if (choice >= 2) Queen();
            var before = h.Context.ReadRewardTotals();
            Assert.IsTrue(h.Manager.TryCompleteRadioMission(h.Client, Mission, choice, null));
            W.Reload(h);
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, Mission, choice, null));
            var after = h.Context.ReadRewardTotals();
            Assert.AreEqual(before.Credits + 10000, after.Credits);
            Assert.AreEqual(before.Experience + 150000, after.Experience);
            for (uint i = 0; i < 4; i++)
                Assert.AreEqual(i == choice ? 1U : 0U, W.Held(h, 120575 + i));
        }

        [TestMethod]
        public void LateAcceptWaitsForSquadResetBeforeCreditingPreviouslyClearedSites()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            h.Maps.UtcNow = () => h.UtcNow;
            h.Maps.SquadConfig = () => new Rasa.Config.SquadInstanceConfig { RespawnMinutes = 45 };
            Hives.Now = () => h.UtcNow.Ticks / System.TimeSpan.TicksPerMillisecond;
            var copy = Enter(h);
            var hive = Hives.On(copy).First();
            h.MoveTo(hive.Object.Position - Vector3.UnitY * 7);
            Assert.IsTrue(Hives.Destroy(hive, h.Client.Player));
            h.MoveTo(new(-68, 114, -195));
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            AshenScavengerTests.KillForGood(h, copy, Alive(copy).Single(c => c.DbId == 820052));
            Walk(h, new(60, 145, -136), new(60, 145, -130));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, Mission));
            Assert.AreEqual(0U, Count(h.Client));
            Assert.AreEqual(MissionObjectiveState.Incomplete, h.Client.Player.Missions[Mission].Objectives[2].State);
            h.MoveTo(new(-68, 114, -195));
            h.UtcNow = h.UtcNow.AddMinutes(44);
            Hives.Worker(copy);
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            Assert.IsTrue(hive.IsDown);
            Assert.IsFalse(Alive(copy).Any(c => c.DbId == 820052));
            h.UtcNow = h.UtcNow.AddMinutes(2);
            Hives.Worker(copy);
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            Assert.IsFalse(hive.IsDown);
            AshenScavengerTests.KillForGood(h, copy, Alive(copy).Single(c => c.DbId == 820052));
            Assert.AreEqual(MissionObjectiveState.Completed, h.Client.Player.Missions[Mission].Objectives[2].State);
            h.MoveTo(hive.Object.Position - Vector3.UnitY * 7);
            Assert.IsTrue(Hives.Destroy(hive, h.Client.Player));
            Assert.AreEqual(1U, Count(h.Client));
        }

        [TestMethod]
        public void NearbyMemberSharesOnlyNewHivesAndAbandonClearsHistory()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var copy = Enter(h);
            var from = new Vector3(60, 145, -136);
            var to = new Vector3(60, 145, -130);
            using var mate = new Mate(h, copy, from);
            mate.Client.MissionAreaService = new MissionAreaService(() => h.Manager);
            Walk(h, from, to);
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, Mission));
            var hive = Hives.On(copy).First();
            var at = hive.Object.Position - Vector3.UnitY * 7;
            h.MoveTo(at);
            Assert.IsTrue(Hives.Destroy(hive, h.Client.Player));
            Assert.AreEqual(1U, Count(h.Client));
            mate.Beside(to);
            mate.Client.MissionAreaService.RecordAcceptedMovement(mate.Client, from, to);
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(mate.Client, Mission));
            mate.Beside(at);
            Hives.Respawn(hive);
            Assert.IsTrue(Hives.Destroy(hive, h.Client.Player));
            Assert.AreEqual(1U, Count(h.Client));
            mate.Settle(copy);
            Assert.AreEqual(1U, Count(mate.Client));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, Mission));
            Walk(h, new(60, 145, -87), new(59, 145, -81));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, Mission));
            Assert.AreEqual(0U, Count(h.Client));
        }
    }
}
