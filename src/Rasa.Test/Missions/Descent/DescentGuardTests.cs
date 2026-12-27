using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Rasa.Config;
using Rasa.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Structures.World;
using Rasa.Test.Missions.Wilderness;
using Rasa.Test.Missions.Ashen;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentGuardTests
    {
        private static readonly uint[] Pools = { 820029, 820030, 820031 };

        [TestMethod]
        public void AbandonClearsGuardCreditAndLeavesPublicSpawnsAlone()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var crowley = Npc(map, 510158);
            var maddox = Npc(map, 820024);
            h.MoveTo(maddox.Position);
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, maddox.EntityId, 1563));
            Accept(h, crowley, 1563);
            Plateau.PlateauCampResistanceTests.Spawn(map, Pools);
            var first = Alive(map).Single(c => c.SpawnPool?.DbId == Pools[0]);
            h.MoveTo(first.Position);
            AshenScavengerTests.KillForGood(h, map, first);
            Assert.AreEqual(1U, h.Client.Player.Missions[1563].Objectives[1].Counters[0]);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1563));
            W.Reload(h);
            Accept(h, crowley, 1563);
            Assert.AreEqual(0U, h.Client.Player.Missions[1563].Objectives[1].Counters[0]);
            Assert.AreEqual(2, Alive(map).Count(c => c.DbId == 820029));
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void OnlyEliteGuardsCountAcrossRefillsAndControlChanges(bool friendly)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var points = ControlPoints.Instance;
            var config = points.Config;
            try
            {
                points.Config = new ControlPointConfig();
                points.Load(h.World.ControlPointEntries.AsNoTracking().Where(p => p.Id >= 36 && p.Id <= 37).ToList(),
                    h.World.ControlPointLinkEntries.AsNoTracking().Where(p => p.ControlPointId >= 36 && p.ControlPointId <= 37).ToList(), null);
                points.Place(map);
                void SetOwner(byte owner)
                {
                    for (uint id = 36; id <= 37; id++)
                    {
                        var site = points.ById(id);
                        points.SetOwner(site, owner, null);
                        Assert.AreEqual(owner, site.Owner);
                    }
                }
                SetOwner(friendly ? ControlPoints.Afs : ControlPoints.Bane);
                var crowley = Npc(map, 510158);
                CollectionAssert.AreEqual(new uint[] { 36359, 21120, 39876, 28654 },
                    W.Offer(h, crowley, 1563).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
                Accept(h, crowley, 1563);
                uint Count() => h.Client.Player.Missions[1563].Objectives[1].Counters[0];
                Plateau.PlateauCampResistanceTests.Spawn(map, Pools);
                var pools = map.SpawnPools.Where(p => Pools.Contains(p.DbId)).ToArray();
                Assert.HasCount(3, pools);
                foreach (var pool in pools)
                {
                    Assert.IsTrue(SpawnPoolManager.Instance.IsNamedPublicSpawn(pool.DbId));
                    Assert.HasCount(2, pool.Patrol);
                }

                AshenScavengerTests.Kill(h, map, 820018, new uint[] { 820018 });
                Assert.AreEqual(0U, Count());
                var all = map.SpawnPools.ToArray();
                try
                {
                    map.SpawnPools.Clear();
                    map.SpawnPools.AddRange(pools);
                    for (int wave = 0; wave < 5; wave++)
                    {
                        if (wave > 0)
                        {
                            for (int second = 1; second <= 30; second++)
                            {
                                h.UtcNow = h.UtcNow.AddSeconds(1);
                                SpawnPoolManager.Instance.SpawnPoolWorker(map, 1000);
                                Assert.AreEqual(second == 30 ? 3 : 0, Alive(map).Count(c => c.DbId == 820029));
                            }
                        }
                        foreach (var pool in pools)
                        {
                            var guard = Alive(map).Single(c => c.SpawnPool?.DbId == pool.DbId);
                            Assert.AreEqual(820029U, guard.DbId);
                            var expected = Count() + 1;
                            h.MoveTo(guard.Position);
                            AshenScavengerTests.KillForGood(h, map, guard);
                            if (expected == 7)
                            {
                                W.Reload(h);
                                SetOwner(friendly ? ControlPoints.Bane : ControlPoints.Afs);
                            }
                            Assert.AreEqual(expected, Count());
                            Assert.AreEqual(expected == 15, h.Client.Player.Missions[1563].Completeable);
                        }
                    }
                }
                finally
                {
                    map.SpawnPools.Clear();
                    map.SpawnPools.AddRange(all);
                }
                Assert.AreEqual(15U, Count());
                var wrong = Npc(map, 820024);
                h.MoveTo(wrong.Position);
                Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, wrong.EntityId, 1563, 0));
                FullBagWaits(h, crowley, 1563, 0, 3869);
                FailedTurnInPaysNothing(h, crowley, 1563, 0);
                W.CompleteAndCheckReward(h, crowley, 1563, 0, 280000, 9400);
            }
            finally
            {
                points.Load(new List<ControlPointEntry>(), new List<ControlPointLinkEntry>(), null);
                points.Config = config;
            }
        }
    }
}
