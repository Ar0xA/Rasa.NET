using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Packets.MapChannel.Client;
using Rasa.Packets.MapChannel.Server;
using Rasa.Packets.Mission.Server;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentAlbrightTests
    {
        [TestMethod]
        public void DockeryStandsOutsideTheInfernoSoldiersIdleDetectionRange()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            var dockery = Npc(copy, 820037);
            PlateauCampResistanceTests.Spawn(copy, 820038);
            var soldiers = PlateauCampResistanceTests.Living(copy)
                .Where(c => c.RuntimeMapChannel == copy && c.SpawnPool?.DbId == 820038).ToArray();
            Assert.HasCount(3, soldiers);
            var pool = soldiers.First().SpawnPool;
            Assert.AreEqual(0f, pool.Radius);
            Assert.IsFalse(pool.Patrol?.Count > 0);
            var homes = AshenSpawnReach.Homes(copy, pool);
            Assert.IsTrue(homes.Count > 1);
            h.MoveTo(dockery.Position);
            foreach (var soldier in soldiers)
            {
                // Check the projected ring and scatter homes, plus the actual spawn.
                // Ignore height and allow a full stroll directly toward Dockery.
                var (home, radius) = BehaviorManager.WanderZoneOf(soldier);
                var delta = homes.Append(home).Select(p => p - dockery.Position)
                    .Select(v => new Vector3(v.X, 0, v.Z)).MinBy(v => v.LengthSquared());
                var clearance = delta.Length() - radius;
                Assert.IsTrue(clearance > soldier.AggroRange, $"Only {clearance} m to Dockery");

                // Exercise the real scan at that conservative limit, then just inside
                // detection range to catch a hidden player or a missing cell registration.
                var direction = Vector3.Normalize(delta);
                soldier.Position = dockery.Position + direction * clearance;
                Assert.AreNotEqual(h.Client.Player.EntityId,
                    BehaviorManager.FindAttackableInRange(copy, soldier, soldier.AggroRange));
                soldier.Position = dockery.Position + direction * (soldier.AggroRange - 0.1f);
                Assert.AreEqual(h.Client.Player.EntityId,
                    BehaviorManager.FindAttackableInRange(copy, soldier, soldier.AggroRange));
                soldier.Position = home;
            }
        }

        [TestMethod]
        public void RogersSendsThePlayerToAlbrightAndOnlyDockeryTakesTheLetter()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            Accept(h, Npc(outside, 820033), 1528);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            h.Client.MissionAreaService.RecordArrival(h.Client);
            var kayle = Npc(copy, 820036);
            var rogers = Npc(copy, 820040);
            var albright = Npc(copy, 820041);
            var dockery = Npc(copy, 820037);
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, rogers.EntityId, 1503));
            Talk(h, kayle, 1528, 2);
            W.CompleteAndCheckReward(h, kayle, 1528, null, 75000, 4800);

            CollectionAssert.AreEqual(new uint[] { 18288, 12075, 11937, 12123 },
                W.Offer(h, rogers, 1503).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            Accept(h, rogers, 1503);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1503));
            Accept(h, rogers, 1503);
            var previous = albright.Position + Vector3.UnitX * 8;
            for (int step = 7; step >= 4; step--)
            {
                var point = albright.Position + Vector3.UnitX * step;
                h.MoveTo(point);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, previous, point);
                if (step > 5)
                    Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1503, 1));
                previous = point;
            }
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1503, 1));
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, albright.EntityId, 1504));
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, rogers.EntityId, 1503, 0));
            FailedTurnInPaysNothing(h, albright, 1503, 0);
            W.CompleteAndCheckReward(h, albright, 1503, 0, 150000, 7200);
            Assert.AreEqual(1U, W.Held(h, 18288));

            Accept(h, albright, 1504);
            Assert.AreEqual(1U, W.Held(h, 111175));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1504));
            Assert.AreEqual(0U, W.Held(h, 111175));
            Accept(h, albright, 1504);
            W.Reload(h);
            Assert.AreEqual(1U, W.Held(h, 111175));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, kayle.EntityId, 1504, 1, 1));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, dockery.EntityId, 1504, 1, 2));
            Assert.AreEqual(1U, W.Held(h, 111175));
            // Leave the ramp before the final bend toward the assault. Stay on
            // the southwest side of Dockery when opening the conversation.
            Vector3[] approach = [new(526.1743f, -5.86f, -141.54192f), new(505.5f, -6.04f, -114.7f)];
            var tracks = DescentWalk.CheckLegs(copy, [approach, approach.Reverse().ToArray()]);
            var pool = copy.SpawnPools.Single(p => p.DbId == 820038);
            var homes = AshenSpawnReach.Homes(copy, pool);
            var gap = tracks.SelectMany(track => track).Min(point => homes.Min(home =>
                Vector2.Distance(new(point.X, point.Z), new(home.X, home.Z)))) - BehaviorManager.WanderZoneFallbackRadius;
            Assert.IsTrue(gap >= AshenSpawnReach.Clearance, $"Only {gap} m on the approach to Dockery");
            foreach (var sample in tracks[0])
                h.MoveTo(sample);
            Assert.IsLessThan(3f, Vector3.Distance(h.Client.Player.Position, dockery.Position));
            h.Drain();
            new NpcManager(h, h.Manager).RequestNpcConverse(h.Client, new RequestNPCConversePacket { EntityId = dockery.EntityId });
            var conversation = h.Drain().OfType<ConversePacket>().Single().ConvoDataDict;
            PlateauCampResistanceTests.AssertHandInTopic(conversation, 1504, 1);
            Assert.IsTrue(h.Manager.CompleteOfferedObjective(h.Client, dockery.EntityId, 1504, 1, 1));
            Assert.AreEqual(1, h.Drain().OfType<ObjectiveCompletedPacket>()
                .Count(packet => packet.MissionId == 1504 && packet.ObjectiveId == 1));
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1504, 1));
            Assert.AreEqual(0U, W.Held(h, 111175));
            W.Reload(h);
            FailedTurnInPaysNothing(h, dockery, 1504, null);
            W.CompleteAndCheckReward(h, dockery, 1504, null, 75000, 4800);
            Assert.AreEqual(3U, W.Held(h, 111234));
            Assert.AreEqual(3U, W.Held(h, 118816));
            Assert.AreEqual(6U, W.Held(h, 111020));
            Assert.AreEqual(6U, W.Held(h, 45448));
        }
    }
}
