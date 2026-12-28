using Rasa.Managers;
using Rasa.Structures.World;
using System.Linq;
using Rasa.Data;
using Rasa.Test.Missions.Ashen;
using E = Rasa.Test.Missions.Marshes.MarshesEscortsTests;
using System.Numerics;
using Rasa.Test.Missions.Plateau;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Structures;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesPreoDasTests;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentHoldingTests
    {
        private static MapChannel Enter(WildernessRuntimeTestHarness h)
        {
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            return PlateauInstanceMaps.ThroughTheDoor(h, 2156);
        }

        private static DynamicObject Site(MapChannel map, uint owner, string role) =>
            map.DynamicObjects.Single(o => o.IsInWorld && o.SceneMissionId == 1556 &&
                o.SceneOwnerCharacterId == owner && o.SceneActorRole == role);

        private static void CheckWaves(MapChannel map, int expected)
        {
            SpawnPoolManager.Instance.SpawnPoolWorker(map, 1000);
            var pools = map.SpawnPools.Where(p => p.DbId is 820046 or 820047).ToArray();
            Assert.HasCount(2, pools);
            Assert.AreEqual(expected, pools.Count(p => p.Woken));
            Assert.AreEqual(expected, pools.Sum(p => (int)p.AliveCreatures));
        }

        [TestMethod]
        public void SquadSharesReinforcementsButKeepsIndependentCrates()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var hatch = Npc(map, 820043);
            using var mate = new Mate(h, map, hatch.Position);
            DescentRaceTests.CompleteLeadIn(h, h.Client, 1552);
            DescentRaceTests.CompleteLeadIn(h, mate.Client, 1552);
            Accept(h, hatch, 1556);
            mate.Accept(hatch, 1556);
            mate.Settle(map);
            CheckWaves(map, 2);
            var mine = Site(map, h.Client.Player.Id, "parts-1");
            var theirs = Site(map, mate.Client.Player.Id, "parts-1");
            Use(h, map, theirs, 1);
            Assert.AreEqual(1U, W.Held(h, 111202));
            Use(h, map, mine, 1);
            Assert.AreEqual(2U, W.Held(h, 111202));
            Assert.AreEqual(200U, (uint)theirs.StateId);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1556));
            mate.Settle(map);
            Assert.AreEqual(0U, W.Held(h, 111202));
            Assert.IsFalse(mine.IsInWorld);
            Assert.IsTrue(theirs.IsInWorld);
            CheckWaves(map, 2);
            Assert.IsTrue(h.Manager.TryAbandon(mate.Client, 1556));
            mate.Settle(map);
            CheckWaves(map, 0);
            Accept(h, hatch, 1556);
            h.Manager.Scenes.Resume(h.Client);
            Assert.AreEqual(1U, W.Held(h, 111202));
            Assert.AreEqual(200U, (uint)Site(map, h.Client.Player.Id, "parts-1").StateId);
            CheckWaves(map, 2);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void TakingCoverKeepsReinforcementsForTheRunnerStillPlanting(bool leaderTurnsInEarly)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var hatch = Npc(map, 820043);
            using var mate = new Mate(h, map, hatch.Position);
            DescentRaceTests.CompleteLeadIn(h, h.Client, 1552);
            DescentRaceTests.CompleteLeadIn(h, mate.Client, 1552);
            Accept(h, hatch, 1556);
            mate.Accept(hatch, 1556);
            mate.Settle(map);
            CheckWaves(map, 2);

            for (int i = 1; i <= 6; i++)
                Use(h, map, Site(map, h.Client.Player.Id, $"parts-{i}"), 1);
            mate.Settle(map);
            Assert.AreEqual((MissionObjectiveState.Incomplete, 1U), (mate.Of(1556, 1), mate.Held(111202)));
            for (int i = 1; i <= 6; i++)
                mate.Use(map, Site(map, mate.Client.Player.Id, $"parts-{i}"), 1);
            Assert.AreEqual(7U, mate.Held(111202));
            mate.Beside(hatch.Position);
            Assert.IsTrue(h.Manager.CompleteOfferedObjective(mate.Client, hatch.EntityId, 1556, 3, 1));
            mate.Settle(map);
            mate.Use(map, Site(map, mate.Client.Player.Id, "charge-1"), 1);
            Assert.AreEqual(5U, mate.Held(111201));
            Talk(h, hatch, 1556, 3);
            for (int i = 1; i <= 6; i++)
                Use(h, map, Site(map, h.Client.Player.Id, $"charge-{i}"), 1);

            Creature Soldier(uint pool) => Alive(map).Single(c => c.SpawnPool?.DbId == pool);
            var west = Soldier(820046);
            var east = Soldier(820047);
            h.MoveTo(east.Position);
            AshenScavengerTests.KillForGood(h, map, east);
            void Tick(int ms)
            {
                h.UtcNow = h.UtcNow.AddMilliseconds(ms);
                SpawnPoolManager.Instance.SpawnPoolWorker(map, ms);
            }

            Tick(15000);
            var from = new Vector3(-188, 12, -64);
            var to = new Vector3(-187, 12, -64);
            h.MoveTo(from);
            h.MoveTo(to);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
            mate.Settle(map);
            Assert.IsTrue(h.Client.Player.Missions[1556].Completeable);
            Assert.AreEqual((MissionObjectiveState.Incomplete, 5U), (mate.Of(1556, 2), mate.Held(111201)));
            Assert.AreEqual(113U, (uint)Site(map, mate.Client.Player.Id, "charge-2").StateId);
            Tick(14999);
            Assert.IsFalse(Alive(map).Any(c => c.SpawnPool == east.SpawnPool));
            Tick(1);
            Assert.AreNotSame(east, Soldier(820047));
            Assert.AreSame(west, Soldier(820046));

            if (leaderTurnsInEarly)
            {
                W.CompleteAndCheckReward(h, hatch, 1556, 2, 280000, 9600);
                mate.Settle(map);
                CheckWaves(map, 2);
                Assert.AreEqual(5U, mate.Held(111201));
                Assert.AreEqual(0U, mate.Held(115842));
            }

            for (int i = 2; i <= 6; i++)
                mate.Use(map, Site(map, mate.Client.Player.Id, $"charge-{i}"), 1);
            Assert.AreEqual(0U, mate.Held(111201));
            Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(1556, 4));
            CheckWaves(map, 2);
            mate.Client.MissionAreaService = new MissionAreaService(() => h.Manager);
            mate.Beside(from);
            mate.Beside(to);
            mate.Client.MissionAreaService.RecordAcceptedMovement(mate.Client, from, to);
            mate.Settle(map);
            Assert.IsTrue(mate.Client.Player.Missions[1556].Completeable);
            CheckWaves(map, 0);
            Tick(30000);
            CheckWaves(map, 0);

            mate.Beside(hatch.Position);
            Assert.IsTrue(h.Manager.CompleteOfferedMission(mate.Client, hatch.EntityId, 1556, 3));
            mate.Settle(map);
            Assert.IsFalse(h.Manager.CompleteOfferedMission(mate.Client, hatch.EntityId, 1556, 3));
            Assert.AreEqual(1U, mate.Held(115843));
            Assert.AreEqual(0U, W.Held(h, 115843));
            if (!leaderTurnsInEarly)
            {
                Assert.IsTrue(h.Client.Player.Missions[1556].Completeable);
                W.CompleteAndCheckReward(h, hatch, 1556, 2, 280000, 9600);
            }
            Assert.AreEqual(1U, W.Held(h, 115842));
            Assert.AreEqual(0U, mate.Held(115842));
            CheckWaves(map, 0);
        }

        [TestMethod]
        [DataRow(false, 0)]
        [DataRow(true, 3)]
        public void SixSitesThenCover(bool racing, int choice)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var hatch = Npc(map, 820043);
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, hatch, 1556));
            if (racing)
            {
                AshenRuntime.SeedCompleted(h, 1553);
                Accept(h, hatch, 1552);
                E.Tick(h, map, 250);
                hatch = E.Follower(h, map, 1552, "hatch");
            }
            else
                AshenRuntime.SeedCompleted(h, 1552);

            uint[] weapons = { 115840, 115841, 115842, 115843 };
            CollectionAssert.AreEqual(weapons, W.Offer(h, hatch, 1556).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            Accept(h, hatch, 1556);
            h.Manager.Scenes.Resume(h.Client);
            var owner = h.Client.Player.Id;
            DynamicObject At(string role) => Site(map, owner, role);
            void Reload()
            {
                h.Manager.Scenes.Detach(h.Client, map);
                W.Reload(h);
                h.Manager.Scenes.Resume(h.Client);
                if (racing)
                {
                    E.Tick(h, map, 250);
                    hatch = E.Follower(h, map, 1552, "hatch");
                }
            }
            Assert.AreEqual(1U, W.Held(h, 111202));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, hatch.EntityId, 1556, 3, 1));
            Use(h, map, At("parts-1"), 3);
            Assert.AreEqual(1U, W.Held(h, 111202));
            uint held = 1;
            foreach (var i in new[] { 1, 5, 6, 4, 2, 3 })
            {
                Use(h, map, At($"parts-{i}"), 1);
                if (i == 6) Reload();
                Assert.AreEqual(201U, (uint)At($"parts-{i}").StateId);
                Use(h, map, At($"parts-{i}"), 1);
                Assert.AreEqual(++held, W.Held(h, 111202));
            }
            Talk(h, hatch, 1556, 3);
            Assert.AreEqual(0U, W.Held(h, 111202));
            Assert.AreEqual(6U, W.Held(h, 111201));
            held = 6;
            for (int i = 6; i > 0; i--)
            {
                Use(h, map, At($"charge-{i}"), 1);
                if (i == 4) Reload();
                Assert.AreEqual(114U, (uint)At($"charge-{i}").StateId);
                Use(h, map, At($"charge-{i}"), 1);
                Assert.AreEqual(--held, W.Held(h, 111201));
            }
            CheckWaves(map, 2);
            var from = new Vector3(-189, 12, -64);
            for (int x = -188; x <= -187; x++)
            {
                Assert.IsFalse(h.Client.Player.Missions[1556].Completeable);
                var to = new Vector3(x, 12, -64);
                h.MoveTo(to);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
                from = to;
            }
            Assert.IsTrue(h.Client.Player.Missions[1556].Completeable);
            for (int i = 1; i <= 6; i++)
                Assert.AreEqual(115U, (uint)At($"charge-{i}").StateId);
            CheckWaves(map, 0);
            h.MoveTo(hatch.Position);
            FailedTurnInPaysNothing(h, hatch, 1556, choice);
            W.CompleteAndCheckReward(h, hatch, 1556, choice, 280000, 9600);
            Assert.AreEqual(1U, W.Held(h, weapons[choice]));
        }
    }
}
