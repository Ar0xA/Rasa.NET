using System.Collections.Generic;
using System.Linq;
using Rasa.Config;
using Rasa.Structures.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Packets.MapChannel.Client;
using Rasa.Structures;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Plateau.PlateauCampResistanceTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentMalDysTests
    {
        private static void Choose(WildernessRuntimeTestHarness h, Creature npc, uint step, int choice)
        {
            Assert.IsTrue(Conversation(h, npc).ContainsKey(ConversationType.ObjectiveChoice));
            new NpcManager(h, h.Manager).PerformNPCChoice(h.Client, new PerformNPCChoicePacket
            {
                EntityId = npc.EntityId, MissionId = 1464, ObjectiveId = step,
                PlayerFlagId = 1, ChoiceIdx = choice
            });
        }

        [TestMethod]
        [DoNotParallelize]
        public void MalDysSoldiersKeepDroppingMarkersWhenTheUpperResonatorChangesHands()
        {
            using var h = WildernessRuntimeTestHarness.Create(lootRoll: (min, max) => max - 1);
            var map = DescentFortVirgilTests.Enter(h);
            AshenRuntime.SeedCompleted(h, 1464);
            AshenFormalComplaintsTests.SeedFlag(h, 1464001, 2);
            Accept(h, Npc(map, 510155), 1471);

            // The same Thrax Soldier template guards the road outside Mal Dys.
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 531024, [531166]), 111208));
            var points = ControlPoints.Instance;
            var config = points.Config;
            try
            {
                points.Config = new ControlPointConfig();
                points.Load(h.World.ControlPointEntries.AsNoTracking().Where(p => p.Id == 36).ToList(),
                    h.World.ControlPointLinkEntries.AsNoTracking().Where(p => p.ControlPointId == 36).ToList(), null);
                points.Place(map);
                var site = points.ById(36);
                var garrison = map.SpawnPools.Single(pool => pool.DbId == 531168);
                var soldiers = map.SpawnPools.Single(pool => pool.DbId == 820018);
                uint[] guards = [531137, 531143, 531151, 531152, 531161, 531168];
                uint held = 0;
                void CheckProgress()
                {
                    Assert.AreEqual(held, W.Held(h, 111208));
                    var mission = h.Client.Player.Missions[1471];
                    Assert.AreEqual(held, mission.Objectives[1].ItemCounters[26470]);
                    Assert.AreEqual(held == 20, mission.Completeable);
                }

                void Collect(uint creature, uint pool)
                {
                    var loot = AshenScavengerTests.Kill(h, map, creature, [pool]);
                    Assert.IsTrue(Holds(loot, 111208), $"Missing marker from {pool}");
                    Assert.AreEqual(pool, loot.SourceSpawnPoolId);
                    if (held == 1 && pool == guards[0])
                    {
                        // A qualifying roll must still match its source when claimed.
                        loot.SourceSpawnPoolId = 531166;
                        PickUp(h, loot);
                        Assert.AreEqual(held, W.Held(h, 111208));
                        Assert.IsTrue(Holds(loot, 111208));
                        loot.SourceSpawnPoolId = pool;
                    }
                    PickUp(h, loot);
                    Assert.AreEqual(++held, W.Held(h, 111208));
                }

                foreach (var owner in new[] { ControlPoints.Bane, ControlPoints.Afs, ControlPoints.Bane })
                {
                    points.SetOwner(site, owner, null);
                    Assert.AreEqual(owner, site.Owner);
                    Assert.IsTrue(garrison.IsGarrison);
                    Assert.AreEqual(owner == ControlPoints.Afs, garrison.Suspended);
                    Assert.IsFalse(soldiers.Suspended);
                    Spawn(map, [.. guards, 820018]);
                    // Pool 531168 arrives by dropship. Advance its landing before checking the guards.
                    for (int phase = 0; phase < 6; phase++)
                        h.Objects.DropshipsWorker(map, 30000);
                    Assert.AreEqual(owner == ControlPoints.Bane,
                        Living(map).Any(c => c.SpawnPool == garrison && c.DbId == 531024));
                    Collect(820018, 820018);
                    if (owner == ControlPoints.Bane)
                        foreach (var pool in guards)
                            Collect(531024, pool);
                    else
                    {
                        Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1471));
                        W.Reload(h);
                        Assert.AreEqual(8U, W.Held(h, 111208));
                        Accept(h, Npc(map, 510155), 1471);
                    }
                    W.Reload(h);
                    CheckProgress();
                }

                foreach (var pool in guards.Take(4))
                    Collect(531024, pool);
                Assert.AreEqual(19U, held);
                CheckProgress();

                // Both corpses can roll the last marker. Only one pickup can count.
                var pending = AshenScavengerTests.Kill(h, map, 820018, [820018]);
                Assert.IsFalse(pending.LootItems.Single(item => item.ItemTemplateId == 111208).Taken);
                Collect(531024, guards[4]);
                h.MoveTo(pending.Corpse.Position);
                PickUp(h, pending);
                Assert.IsFalse(pending.LootItems.Single(item => item.ItemTemplateId == 111208).Taken);
                Assert.AreEqual(20U, held);
                CheckProgress();
                W.Reload(h);
                CheckProgress();
                Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 531024, [531168]), 111208));
                Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820018, [820018]), 111208));
                W.CompleteAndCheckReward(h, Npc(map, 510155), 1471, 0, 280000, 9400);
                Assert.AreEqual(0U, W.Held(h, 111208));
            }
            finally
            {
                points.Load(new List<ControlPointEntry>(), new List<ControlPointLinkEntry>(), null);
                points.Config = config;
            }
        }

        [TestMethod]
        public void TwoCharactersCanDeliverToOppositeOfficersAndSeeDifferentMerricks()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var general = Npc(map, 820001);
            var kath = Npc(map, 820017);
            var north = Npc(map, 510153);
            var merrick = Npc(map, 510155);
            var daro = Npc(map, 820011);
            var other = h.Context.CreateAdditionalClient(2, manager: h.Manager);
            // The additional client needs the same attributes as the primary harness player to level up.
            other.Player.Race = h.Client.Player.Race;
            other.Player.Class = h.Client.Player.Class;
            foreach (var (kind, a) in h.Client.Player.Attributes)
                other.Player.Attributes[kind] = new ActorAttributes(kind, a.NormalMax, a.CurrentMax, a.Current, a.RefreshAmount, a.RefreshPeriod);
            try
            {
                CellManager.Instance.RemoveFromWorld(other);
                other.Player.MapChannel.ClientList.Remove(other);
                other.Player.MapChannel = map;
                other.Player.RuntimeMapChannel = map;
                other.Player.MapContextId = 2047;
                map.ClientList.Add(other);
                other.SetWorldPosition(general.Position, 0);
                CellManager.Instance.AddToWorld(other);
                foreach (var client in new[] { h.Client, other })
                {
                    Assert.IsTrue(h.Manager.AcceptOfferedMission(client, general.EntityId, 1406));
                    Assert.IsTrue(h.Manager.CompleteOfferedObjective(client, daro.EntityId, 1406, 1, 1));
                    Assert.IsTrue(h.Manager.CompleteOfferedMission(client, general.EntityId, 1406, 0));
                    Assert.IsTrue(h.Manager.AcceptOfferedMission(client, general.EntityId, 1464));
                }

                Choose(h, kath, 1, 1);
                Assert.IsFalse(other.Player.Missions[1464].Completeable);
                Assert.IsTrue(h.Manager.OpenNpcConversation(other, north.EntityId));
                new NpcManager(h, h.Manager).PerformNPCChoice(other, new PerformNPCChoicePacket
                {
                    EntityId = north.EntityId, MissionId = 1464, ObjectiveId = 3, PlayerFlagId = 1, ChoiceIdx = 1
                });
                Assert.IsTrue(h.Manager.TryCompleteRadioMission(other, 1464, 0, null));
                Assert.IsTrue(h.Manager.TryCompleteRadioMission(h.Client, 1464, 0, null));
                Assert.IsFalse(h.Manager.AcceptOfferedMission(other, kath.EntityId, 1465));
                Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, merrick.EntityId, 1471));
                Assert.IsTrue(h.Manager.AcceptOfferedMission(other, merrick.EntityId, 1471));
                Assert.IsTrue(h.Manager.AcceptOfferedMission(h.Client, kath.EntityId, 1465));
                var fortuna = Npc(map, 510156);
                Talk(h, fortuna, 1465, 1);
                W.CompleteAndCheckReward(h, fortuna, 1465, 0, 60000, 3450);
                ChallengeMerrick(h, map, fortuna, merrick, other);
            }
            finally
            {
                CellManager.Instance.RemoveFromWorld(other);
                map.ClientList.Remove(other);
            }
        }

        private static void ChallengeMerrick(WildernessRuntimeTestHarness h, MapChannel map,
            Creature fortuna, Creature merrick, Client other)
        {
            Creature Rival() => Living(map).SingleOrDefault(c => c.DbId == 820019);
            Level(h, 46);
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, fortuna, 1561));
            Level(h, 47);
            Accept(h, fortuna, 1561);
            Assert.IsNull(Rival());
            Assert.IsEmpty(Topics(h, fortuna, 1561));
            Talk(h, merrick, 1561, 2);
            var rival = Rival();
            Assert.IsNotNull(rival);
            Assert.AreEqual(TargetCategory.Hostile, rival.TargetCategory);
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, rival));
            Assert.IsFalse(MissionNpcVisibility.IsShownTo(h.Client, merrick, h.Manager));
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(other, merrick, h.Manager));
            Assert.IsFalse(MissionNpcVisibility.IsShownTo(other, rival));
            Assert.IsTrue(h.Manager.OpenNpcConversation(other, merrick.EntityId));
            Assert.IsFalse(h.Manager.OpenNpcConversation(h.Client, merrick.EntityId));
            Assert.IsTrue(AbilityManager.IsAttackable(h.Client.Player, rival));
            Assert.IsFalse(AbilityManager.IsAttackable(other.Player, rival));
            Assert.IsTrue(BehaviorManager.MayFight(rival, h.Client.Player.EntityId));
            Assert.IsFalse(BehaviorManager.MayFight(rival, other.Player.EntityId));
            Assert.AreEqual(0, ActorManager.Instance.Damage(map, rival, 100, other.Player));
            Assert.AreEqual(0, ActorManager.Instance.Damage(map, other.Player, 100, rival));
            Assert.IsGreaterThan(0, ActorManager.Instance.Damage(map, rival, 100, h.Client.Player));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1561));
            Assert.IsNull(Rival());
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, merrick, h.Manager));
            Accept(h, fortuna, 1561);
            Talk(h, merrick, 1561, 2);
            h.Manager.Scenes.Detach(h.Client, map);
            W.Reload(h);
            h.Manager.Scenes.Resume(h.Client);
            rival = Rival();
            Assert.IsNotNull(rival);
            Assert.IsFalse(h.Client.Player.Missions[1561].Completeable);
            h.MoveTo(rival.Position);
            Assert.IsFalse(MissionNpcVisibility.IsShownTo(h.Client, merrick, h.Manager));
            ActorManager.Instance.Damage(map, rival, 1000000, h.Client.Player);
            h.Manager.Scenes.Tick(map);
            Assert.IsTrue(h.Client.Player.Missions[1561].Completeable);
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, merrick, h.Manager));
            Assert.IsFalse(other.Player.Missions[1471].Completeable);
            FailedTurnInPaysNothing(h, fortuna, 1561, 0);
            W.CompleteAndCheckReward(h, fortuna, 1561, 0, 130000, 9400);
        }

        [TestMethod]
        [DataRow(true, false)]
        [DataRow(false, false)]
        [DataRow(false, true)]
        public void DeliveryCommitsOnePathOnlyAfterPayout(bool kathPath, bool restartCollection)
        {
            using var h = WildernessRuntimeTestHarness.Create(lootRoll: (min, max) => max - 1);
            var map = DescentFortVirgilTests.Enter(h);
            var general = Npc(map, 820001);
            var kath = Npc(map, 820017);
            var north = Npc(map, 510153);
            var merrick = Npc(map, 510155);
            var fortuna = Npc(map, 510156);
            bool Offered(Creature npc, uint id) => PlateauRetreadCampTests.Offers(h, npc, id);

            Assert.IsFalse(Offered(general, 1464));
            Accept(h, general, 1406);
            Talk(h, Npc(map, 820011), 1406, 1);
            W.CompleteAndCheckReward(h, general, 1406, 0, 60000, 3450);
            Accept(h, general, 1464);
            Assert.AreEqual(1U, W.Held(h, 97550));
            Choose(h, kath, 1, 2);
            Choose(h, north, 3, 2);
            W.Reload(h);
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1464, 0, null));
            Assert.AreEqual(0U, AshenFormalComplaintsTests.Flag(h, 1464001));
            Assert.AreEqual(1U, W.Held(h, 97550));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1464));
            Assert.AreEqual(0U, W.Held(h, 97550));
            Accept(h, general, 1464);
            Choose(h, kathPath ? north : kath, kathPath ? 3U : 1U, 2);
            Choose(h, kathPath ? kath : north, kathPath ? 1U : 3U, 1);
            Assert.AreEqual(0U, W.Held(h, 97550));
            Assert.AreEqual(kathPath ? 1U : 2U, AshenFormalComplaintsTests.Flag(h, 1464001));
            Assert.IsTrue(h.Client.Player.Missions[1464].Completeable);
            Assert.IsEmpty(Topics(h, kathPath ? north : kath, 1464));
            Assert.IsFalse(Offered(kath, 1465));
            Assert.IsFalse(Offered(merrick, 1471));
            W.Reload(h);
            var before = h.Context.ReadRewardTotals();
            // The assisted client tries radio turn-in without a selection before choosing a reward.
            foreach (int? selection in new int?[] { null, 4 })
            {
                Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1464, selection, null));
                W.Reload(h);
                Assert.AreEqual(before, h.Context.ReadRewardTotals());
                Assert.IsTrue(h.Client.Player.Missions[1464].Completeable);
                Assert.AreEqual(0U, W.Held(h, 97550));
                Assert.AreEqual(kathPath ? 1U : 2U, AshenFormalComplaintsTests.Flag(h, 1464001));
                Assert.IsFalse(Offered(kath, 1465));
                Assert.IsFalse(Offered(merrick, 1471));
            }
            h.Context.BeforeSave = _ => throw new DbUpdateException("Injected delivery reward failure.");
            try
            {
                Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1464, 0, null));
            }
            finally
            {
                h.Context.BeforeSave = null;
            }
            Assert.AreEqual(before, h.Context.ReadRewardTotals());
            Assert.IsTrue(h.Client.Player.Missions[1464].Completeable);
            Assert.IsTrue(h.Manager.TryCompleteRadioMission(h.Client, 1464, 0, null));
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1464, 0, null));
            W.Reload(h);
            Assert.AreEqual(kathPath, Offered(kath, 1465));
            Assert.AreEqual(!kathPath, Offered(merrick, 1471));
            if (kathPath)
            {
                Accept(h, kath, 1465);
                Assert.IsEmpty(Topics(h, merrick, 1465));
                Talk(h, fortuna, 1465, 1);
                W.CompleteAndCheckReward(h, fortuna, 1465, 0, 60000, 3450);
                return;
            }

            var pools = new uint[] { 820018 };
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820018, pools), 111208));
            Accept(h, merrick, 1471);
            for (uint count = 0; count < 20; count++)
            {
                var loot = AshenScavengerTests.Kill(h, map, 820018, pools);
                Assert.IsTrue(Holds(loot, 111208));
                Assert.AreEqual(count, W.Held(h, 111208));
                Assert.IsFalse(h.Client.Player.Missions[1471].Completeable);
                PickUp(h, loot);
                if (count != 9) continue;

                W.Reload(h);
                Assert.AreEqual(10U, W.Held(h, 111208));
                if (restartCollection)
                {
                    Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1471));
                    W.Reload(h);
                    Assert.AreEqual(10U, W.Held(h, 111208));
                    Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820018, pools), 111208));
                    Accept(h, merrick, 1471);
                    Assert.AreEqual(10U, W.Held(h, 111208));
                }
            }
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820018, pools), 111208));
            FailedTurnInPaysNothing(h, merrick, 1471, 0);
            Assert.AreEqual(20U, W.Held(h, 111208));
            W.CompleteAndCheckReward(h, merrick, 1471, 0, 280000, 9400);
            Assert.AreEqual(0U, W.Held(h, 111208));
            ChallengeFortuna(h, map, north, fortuna, merrick);
        }

        private static void Level(WildernessRuntimeTestHarness h, byte level)
        {
            using var unit = h.CreateChar();
            unit.Characters.UpdateCharacterProgression(h.Client.Player.Id, h.Client.Player.Experience, level);
            h.Client.Player.Level = level;
        }

        private static void ChallengeFortuna(WildernessRuntimeTestHarness h, MapChannel map,
            Creature north, Creature fortuna, Creature merrick)
        {
            Creature Runner() => Living(map).SingleOrDefault(c => c.DbId == 820020);
            bool Offered(Creature npc) => PlateauRetreadCampTests.Offers(h, npc, 1466);
            Level(h, 46);
            Assert.IsFalse(Offered(north));
            Level(h, 47);
            Assert.IsTrue(Offered(north));
            Assert.IsFalse(Offered(merrick));
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, merrick.EntityId, 1466));
            Accept(h, north, 1466);
            Assert.IsEmpty(Topics(h, merrick, 1466));
            Talk(h, fortuna, 1466, 2);
            Assert.IsNotNull(Runner());
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1466));
            Assert.IsNull(Runner());
            Assert.AreEqual(MissionState.Failed, h.Client.Player.Missions[1466].State);
            Assert.IsFalse(Offered(north));
            Assert.IsTrue(Offered(merrick));
            Accept(h, merrick, 1466);
            h.UtcNow = h.UtcNow.AddSeconds(40);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.IsNull(Runner());
            Talk(h, fortuna, 1466, 2);
            var runner = Runner();
            Assert.IsNotNull(runner);
            var start = runner.Position;
            Assert.IsFalse(MissionNpcVisibility.IsShownTo(h.Client, fortuna, h.Manager));
            Assert.IsGreaterThan(0, ActorManager.Instance.Damage(map, runner, 100, h.Client.Player));
            for (var i = 0; i < 119; i++)
            {
                h.UtcNow = h.UtcNow.AddMilliseconds(250);
                BehaviorManager.Instance.MapChannelThink(map, 250);
                h.Manager.Scenes.Tick(map);
                Assert.AreNotEqual(BehaviorManager.BehaviorActionFighting, runner.Controller.CurrentAction);
                h.MoveTo(runner.Position);
                h.Drain();
            }
            Assert.IsGreaterThan(50f, System.Numerics.Vector3.Distance(start, runner.Position), $"Fortuna stopped at {runner.Position}");
            h.UtcNow = h.UtcNow.AddMilliseconds(249);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Active, h.Client.Player.Missions[1466].State);
            var before = h.Context.ReadRewardTotals();
            h.UtcNow = h.UtcNow.AddMilliseconds(1);
            h.Manager.EvaluateDeadlines(h.Client);
            h.Manager.Scenes.Tick(map);
            Assert.AreEqual(MissionState.Failed, h.Client.Player.Missions[1466].State);
            Assert.AreEqual(before, h.Context.ReadRewardTotals());
            Assert.IsNull(Runner());
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, fortuna, h.Manager));
            W.Reload(h);
            Assert.IsFalse(Offered(north));
            Assert.IsTrue(Offered(merrick));
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, north.EntityId, 1466));
            Accept(h, merrick, 1466);
            Talk(h, fortuna, 1466, 2);
            runner = Runner();
            Assert.IsNotNull(runner);
            h.UtcNow = h.UtcNow.AddSeconds(12);
            h.Manager.Scenes.Detach(h.Client, map);
            W.Reload(h);
            h.Manager.Scenes.Resume(h.Client);
            runner = Runner();
            Assert.IsNotNull(runner);
            using (var unit = h.CreateChar())
                Assert.AreEqual(h.UtcNow.AddSeconds(18), unit.CharacterMissionDeadlines.Get(h.Client.Player.Id, 1466).DueAtUtc);
            h.MoveTo(runner.Position);
            ActorManager.Instance.Damage(map, runner, 1000000, h.Client.Player);
            h.UtcNow = h.UtcNow.AddSeconds(31);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.IsTrue(h.Client.Player.Missions[1466].Completeable);
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, fortuna, h.Manager));
            FailedTurnInPaysNothing(h, merrick, 1466, 0);
            W.CompleteAndCheckReward(h, merrick, 1466, 0, 130000, 9400);
            Assert.IsFalse(Offered(north));
            Assert.IsFalse(Offered(merrick));
        }
    }
}
