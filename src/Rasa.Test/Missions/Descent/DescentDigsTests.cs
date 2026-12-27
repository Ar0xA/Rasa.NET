using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Plateau.PlateauCampResistanceTests;
using E = Rasa.Test.Missions.Marshes.MarshesEscortsTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentDigsTests
    {
        [TestMethod]
        public void StolenPiecesRequirePersonalPickupsAndSurviveRetry()
        {
            using var h = WildernessRuntimeTestHarness.Create(lootRoll: (min, max) => max - 1);
            var map = DescentFortVirgilTests.Enter(h);
            var daro = Npc(map, 820011);
            var pools = new uint[] { 820015 };
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820015, pools), 110826));
            Accept(h, daro, 1405);
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820006, new uint[] { 820006 }), 110826));
            for (uint i = 0; i < 10; i++)
            {
                var loot = AshenScavengerTests.Kill(h, map, 820015, pools);
                Assert.IsTrue(Holds(loot, 110826));
                Assert.AreEqual(i, W.Held(h, 110826));
                Assert.IsFalse(h.Client.Player.Missions[1405].Completeable);
                PickUp(h, loot);
                if (i == 4) W.Reload(h);
            }
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820015, pools), 110826));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1405));
            Assert.AreEqual(10U, W.Held(h, 110826));
            Accept(h, daro, 1405);
            FailedTurnInPaysNothing(h, daro, 1405, 0);
            Assert.AreEqual(10U, W.Held(h, 110826));
            W.CompleteAndCheckReward(h, daro, 1405, 0, 130000, 6900);
            Assert.AreEqual(0U, W.Held(h, 110826));
        }

        [TestMethod]
        public void DaroIssuesOnePhiArtifactAndMontefellTakesIt()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var general = Npc(map, 820001);
            var daro = Npc(map, 820011);
            Accept(h, general, 1406);
            Assert.IsEmpty(Topics(h, Npc(map, 820012), 1406));
            Assert.IsFalse(h.Client.Player.Missions[1406].Completeable);
            Talk(h, daro, 1406, 1);
            Assert.AreEqual(1U, W.Held(h, 111140));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1406));
            Assert.AreEqual(0U, W.Held(h, 111140));
            Accept(h, general, 1406);
            Talk(h, daro, 1406, 1);
            W.Reload(h);
            Assert.IsEmpty(Topics(h, daro, 1406));
            FailedTurnInPaysNothing(h, general, 1406, 0);
            Assert.AreEqual(1U, W.Held(h, 111140));
            W.CompleteAndCheckReward(h, general, 1406, 0, 60000, 3450);
            Assert.AreEqual(0U, W.Held(h, 111140));
        }

        [TestMethod]
        public void AlbertStartsAPersonalEscortAndAbandonClearsIt()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var ford = Npc(map, 820013);
            var albert = Npc(map, 820012);
            Accept(h, ford, 1462);
            Assert.IsEmpty(Topics(h, Npc(map, 820011), 1462));
            Talk(h, albert, 1462, 1);
            Tick();
            Assert.IsNotNull(E.SceneCreature(h, map, 1462, "worker"));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1462));
            Tick();
            Assert.IsNull(E.SceneCreature(h, map, 1462, "worker"));
            Accept(h, ford, 1462);
            Talk(h, albert, 1462, 1);
            Tick();
            var worker = E.SceneCreature(h, map, 1462, "worker");
            Assert.IsNotNull(worker);
            Assert.AreEqual(h.Client.Player.Id, worker.SpawnPool.FollowOwnerCharacterId);
            Assert.IsFalse(h.Client.Player.Missions[1462].Completeable);
            h.MoveTo(ford.Position);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, new(-805, 642, 435), ford.Position);
            Tick();
            Assert.IsNull(E.SceneCreature(h, map, 1462, "worker"));
            Assert.IsNotNull(E.SceneCreature(h, map, 1462, "worker-arrived"));
            W.CompleteAndCheckReward(h, ford, 1462, 0, 90000, 5100);

            void Tick()
            {
                E.Tick(h, map, 250);
                E.Tick(h, map, 250);
            }
        }
    }
}
