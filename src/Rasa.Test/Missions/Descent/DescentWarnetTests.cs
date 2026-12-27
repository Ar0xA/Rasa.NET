using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Managers;
using Rasa.Structures.World;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using Hives = Rasa.Managers.PlacedDestructibles;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    [DoNotParallelize]
    public class DescentWarnetTests
    {
        [TestCleanup]
        public void Restore()
        {
            FithikEggClusters.Reset();
            Hives.Load(null);
            Hives.Reset();
        }

        [TestMethod]
        public void SurvivingHiveRearmsAfterItsBroodDiesAndDestructionStopsHatching()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var now = 1_000_000L;
            Hives.Now = () => now;
            Hives.Load(h.World.Set<WorldDestructibleEntry>().AsNoTracking()
                .Where(row => row.MapContextId == 1823 && row.ClassId == 21805).ToList());
            Hives.Place(copy);
            var hives = Hives.On(copy).Where(live => (uint)live.Placement.ClassId == 21805).ToArray();
            Assert.HasCount(12, hives);
            Assert.IsTrue(hives.All(live => live.CreatureId == 820051 && live.CreatureCount == 2));
            var hive = hives.Single(live => live.Placement.Id == 820051);

            void Tick(long ms)
            {
                now += ms;
                Hives.Worker(copy);
            }

            Tick(0);
            Assert.IsTrue(hives.All(live => live.Stage == Hives.Stage.Idle));
            h.MoveTo(new Vector3(57.82024f, 143.09506f, -69.0666f));
            Tick(1);
            Tick(Hives.SpawnerBeginMs);
            Assert.HasCount(2, hive.Brood);
            Assert.IsTrue(hive.Brood.All(c => c.DbId == 820051 && c.Position.Y is > 141 and < 145));
            Assert.AreEqual(2, hives.Sum(live => live.Brood.Count));
            Tick(Hives.SpawnerSpawnMs);
            Tick(Hives.SpawnerEndMs);
            Tick(Hives.SpawnerRearmMs);
            Assert.AreEqual(Hives.Stage.Resting, hive.Stage);
            foreach (var soldier in hive.Brood.ToArray())
                AshenScavengerTests.KillForGood(h, copy, soldier);
            Tick(1);
            Assert.IsEmpty(hive.Brood);
            Tick(1);
            Tick(Hives.SpawnerBeginMs);
            Assert.HasCount(2, hive.Brood);

            Hives.Hit(copy, h.Client.Player, hive.Object, (int)hive.MaxHitPoints);
            Assert.IsTrue(hive.IsDown);
            foreach (var soldier in hive.Brood.ToArray())
                AshenScavengerTests.KillForGood(h, copy, soldier);
            Tick(Hives.SpawnerRearmMs);
            Tick(Hives.SpawnerBeginMs);
            Assert.IsTrue(hive.IsDown);
            Assert.IsEmpty(hive.Brood);

            h.MoveTo(new Vector3(-68, 113.6f, -195));
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            var queen = Alive(copy).Single(c => c.DbId == 820052);
            Assert.IsLessThan(2f, Vector3.Distance(queen.Position, new Vector3(-78, 113.6f, -189)));
        }
    }
}
