using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Rasa.Config;
using Rasa.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Packets.MapChannel.Server;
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
    public class DescentDrillTests
    {
        private static readonly uint[] Pools = { 820025, 820026, 820027, 820028 };

        internal static void CheckHunterInCombat(WildernessRuntimeTestHarness h, MapChannel map, Creature hunter)
        {
            var player = h.Client.Player;
            Assert.AreEqual(HunterShield.ShieldWeaponClass, (uint)hunter.AppearanceData[EquipmentData.Weapon].Class);
            Assert.IsFalse(HunterShield.IsUp(hunter));
            h.MoveTo(hunter.Position + 3 * AbilityManager.FacingOf(hunter));
            Assert.IsTrue(BehaviorManager.Instance.TrySetActionFighting(hunter, player.EntityId));
            Assert.IsTrue(hunter.WeaponDrawn);
            Assert.IsTrue(HunterShield.IsUp(hunter));
            var shield = hunter.ActiveEffects.Values.Single(e => e.TypeId == HunterShield.TypeId);
            void Shoot() => MissileManager.Instance.MissileTrigger(map, new Missile
            {
                Source = player,
                TargetActor = hunter,
                TargetEntityId = hunter.EntityId,
                DamageA = 90,
                DamageType = DamageType.Physical,
                ActionId = ActionId.WeaponAttack,
                ActionArgId = 1,
                CritChance = 0
            });
            h.Drain();
            Shoot();
            var reflection = h.Drain().OfType<ShieldDroneReflectPacket>().Single();
            Assert.AreEqual(player.EntityId, reflection.DamageTargetId);
            Assert.AreEqual(shield.EffectId, reflection.EffectId);

            // The same shot from behind must land without a reflection.
            h.MoveTo(hunter.Position - 3 * AbilityManager.FacingOf(hunter));
            int Remaining() => hunter.Attributes[Attributes.Health].Current + hunter.Attributes[Attributes.Armor].Current;
            var before = Remaining();
            Shoot();
            Assert.IsTrue(Remaining() < before);
            Assert.IsTrue(HunterShield.IsUp(hunter));
            Assert.IsFalse(h.Drain().OfType<ShieldDroneReflectPacket>().Any());
        }

        [TestMethod]
        public void AbandoningDrillPreservesConcurrentGuardAndBeaconProgress()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var maddox = Npc(map, 820024);
            Accept(h, Npc(map, 820023), 1467);
            Accept(h, maddox, 1468);
            Accept(h, Npc(map, 510158), 1563);
            Plateau.PlateauCampResistanceTests.Spawn(map, new uint[] { 820025, 820029 });

            void Kill(uint pool)
            {
                var target = Alive(map).Single(c => c.SpawnPool?.DbId == pool);
                h.MoveTo(target.Position);
                AshenScavengerTests.KillForGood(h, map, target);
            }

            Kill(820025);
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1468, 1));
            Assert.AreEqual(0U, h.Client.Player.Missions[1563].Objectives[1].Counters[0]);
            Kill(820029);
            Assert.IsFalse(h.Client.Player.Missions[1468].Completeable);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1468));
            W.Reload(h);
            Accept(h, maddox, 1468);
            foreach (var pool in Pools)
                Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1468, pool - 820024));
            Assert.AreEqual(1U, h.Client.Player.Missions[1563].Objectives[1].Counters[0]);
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1467, 1));
            Assert.IsFalse(Alive(map).Any(c => c.SpawnPool?.DbId is 820025 or 820029));
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void FourDifferentPreceptorsSurviveControlChanges(bool friendly)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var points = ControlPoints.Instance;
            var config = points.Config;
            try
            {
                points.Config = new ControlPointConfig();
                points.Load(h.World.ControlPointEntries.AsNoTracking().Where(p => p.Id >= 35 && p.Id <= 38).ToList(),
                    h.World.ControlPointLinkEntries.AsNoTracking().Where(p => p.ControlPointId >= 35 && p.ControlPointId <= 38).ToList(), null);
                points.Place(map);
                void SetOwner(byte owner)
                {
                    for (uint id = 35; id <= 38; id++)
                    {
                        var site = points.ById(id);
                        points.SetOwner(site, owner, null);
                        Assert.AreEqual(owner, site.Owner);
                    }
                }
                SetOwner(friendly ? ControlPoints.Afs : ControlPoints.Bane);
                var maddox = Npc(map, 820024);
                CollectionAssert.AreEqual(new uint[] { 122967, 122977, 122992, 123162 },
                    W.Offer(h, maddox, 1468).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
                Accept(h, maddox, 1468);
                Plateau.PlateauCampResistanceTests.Spawn(map, Pools);
                foreach (var id in Pools)
                {
                    Assert.IsTrue(SpawnPoolManager.Instance.IsNamedPublicSpawn(id));
                    Assert.AreEqual(1, Alive(map).Count(c => c.DbId == id));
                }
                Assert.HasCount(3, map.SpawnPools.Single(p => p.DbId == 820026).Patrol);
                var order = friendly ? Pools : Pools.Reverse().ToArray();
                var killed = new HashSet<uint>();
                void Kill(uint id)
                {
                    var target = Alive(map).Single(c => c.DbId == id);
                    if (id == 820027)
                        CheckHunterInCombat(h, map, target);
                    else
                        h.MoveTo(target.Position);
                    AshenScavengerTests.KillForGood(h, map, target);
                    killed.Add(id);
                    foreach (var pool in Pools)
                        Assert.AreEqual(killed.Contains(pool) ? MissionObjectiveState.Completed : MissionObjectiveState.Incomplete,
                            Objective(h, 1468, pool - 820024));
                    Assert.AreEqual(killed.Count == 4, h.Client.Player.Missions[1468].Completeable);
                }
                Kill(order[0]);
                WaitForRespawn(order[0]);
                Kill(order[0]);
                Kill(order[1]);
                W.Reload(h);
                SetOwner(friendly ? ControlPoints.Bane : ControlPoints.Afs);
                Kill(order[2]);
                Kill(order[3]);
                WaitForRespawn(Pools);
                var choice = friendly ? 0 : 3;
                FullBagWaits(h, maddox, 1468, choice, 122963);
                FailedTurnInPaysNothing(h, maddox, 1468, choice);
                W.CompleteAndCheckReward(h, maddox, 1468, choice, 280000, 9400);

                void WaitForRespawn(params uint[] down)
                {
                    var all = map.SpawnPools.ToArray();
                    try
                    {
                        map.SpawnPools.Clear();
                        map.SpawnPools.AddRange(all.Where(p => Pools.Contains(p.DbId)));
                        for (var second = 1; second <= 50; second++)
                        {
                            h.UtcNow = h.UtcNow.AddSeconds(1);
                            SpawnPoolManager.Instance.SpawnPoolWorker(map, 1000);
                            foreach (var id in down)
                                Assert.AreEqual(second == 50, Alive(map).Any(c => c.DbId == id), $"pool {id} at {second}s");
                        }
                    }
                    finally
                    {
                        map.SpawnPools.Clear();
                        map.SpawnPools.AddRange(all);
                    }
                }
            }
            finally
            {
                points.Load(new List<ControlPointEntry>(), new List<ControlPointLinkEntry>(), null);
                points.Config = config;
            }
        }
    }
}
