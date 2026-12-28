using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Packets.MapChannel.Client;
using Rasa.Packets.MapChannel.Server;
using Rasa.Structures;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using E = Rasa.Test.Missions.Marshes.MarshesEscortsTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentReinforcementsTests
    {
        internal static Vector3[] MaddoxToAntaeus() =>
        [
            new(132.37f, 382.6f, 589.21f), new(131.2f, 382.6f, 589.6f), new(129.2f, 382.6f, 589.6f),
            new(116.8f, 382.6f, 587.6f), new(107.6f, 382.6f, 587.6f), new(98.8f, 382.6f, 587.8f),
            new(99.2f, 382.6f, 589.6f), new(101.6f, 382.6f, 596.4f), new(104.0f, 386.8f, 604.0f),
            new(106.0f, 387.8f, 604.0f), new(121.2f, 393.4f, 598.8f), new(125.2f, 393.6f, 599.6f),
            new(126.0f, 393.6f, 600.4f), new(126.8f, 393.4f, 603.2f), new(129.5f, 392.6f, 629.7f),
        ];

        internal static Vector3[] CatoToShaw() =>
        [
            new(-248.4f, 672.884f, -323.4f), new(-301.5f, 668.2f, -270.9f), new(-294.0f, 668.2f, -268.0f),
            new(-293.2f, 668.2f, -267.6f), new(-293.2f, 668.2f, -260.4f), new(-294.25f, 664.806f, -237.95f),
            new(-323.6f, 653.2f, -211.2f), new(-327.2f, 651.2f, -209.2f), new(-335.0f, 648.003f, -205.0f),
            new(-395.2f, 623.2f, -188.4f), new(-398.48f, 619.779f, -183.925f), new(-410.0f, 615.594f, -177.0f),
            new(-414.8f, 613.8f, -172.4f), new(-418.0f, 611.6f, -168.8f), new(-420.0f, 610.2f, -166.4f),
            new(-419.6f, 609.0f, -165.2f), new(-412.4f, 606.0f, -155.2f), new(-410.8f, 606.2f, -155.2f),
            new(-390.8f, 606.8f, -168.8f), new(-386.8f, 606.8f, -170.8f), new(-380.8f, 607.2f, -171.2f),
            new(-380.0f, 607.378f, -171.2f), new(-373.6f, 607.4f, -171.2f), new(-268.4f, 596.8f, -166.0f),
            new(-254.8f, 587.86f, -161.0f), new(-278.0f, 579.465f, -125.0f), new(-278.4f, 579.4f, -124.8f),
            new(-306.8f, 518.8f, -10.0f), new(-308.0f, 515.6f, -2.4f), new(-308.4f, 514.2f, 2.4f),
            new(-308.4f, 511.2f, 9.6f), new(-308.0f, 510.4f, 11.6f), new(-305.6f, 506.2f, 20.0f),
            new(-304.0f, 505.8f, 20.0f), new(-303.2f, 505.6f, 20.0f), new(-301.2f, 505.4f, 19.6f),
            new(-296.8f, 505.2f, 16.0f), new(-290.0f, 504.0f, 9.6f), new(-286.0f, 500.8f, 5.6f),
            new(-279.6f, 497.0f, -0.8f), new(-170.0f, 441.2f, -113.2f),
        ];

        [TestMethod]
        [DoNotParallelize]
        public void MaddoxToShawViaDiscoveredWaypointsStartsTheDeadlineOnlyOnDispatch()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);

            var client = h.Client;
            var shaw = Npc(map, 820032);
            Accept(h, Npc(map, 820024), 1461);
            var approach = MaddoxToAntaeus();
            var descent = CatoToShaw();
            Assert.IsLessThan(3f, Vector3.Distance(Npc(map, 820024).Position, approach[0]));
            Assert.IsLessThan(3f, Vector3.Distance(shaw.Position, descent[^1]));
            foreach (var (id, point) in new[] { (211U, approach[^1]), (361U, descent[0]) })
            {
                var pad = h.World.TeleporterEntries.Single(t => t.Id == id && t.MapContextId == 2047);
                Assert.AreEqual((byte)WaypointType.Waypoint, pad.Type);
                Assert.IsLessThan(1f, Vector3.Distance(pad.Position, point));
                var station = new DynamicObject
                {
                    Position = pad.Position, Rotation = pad.Rotation, MapContextId = pad.MapContextId,
                    RuntimeMapChannel = map, DynamicObjectType = DynamicObjectType.Waypoint,
                    ObjectData = new WaypointInfo(id, false, WaypointType.Waypoint)
                };
                map.Teleporters.Add(id, station);
                h.Objects.Teleporters.Add(id, station);
            }

            var tracks = DescentWalk.CheckLegs(map, [approach, approach.Reverse().ToArray(), descent, descent.Reverse().ToArray()]);
            foreach (var sample in tracks[0])
                h.MoveTo(sample);
            h.Objects.PlayerEnterWaypoint(map.Teleporters[211]);
            Assert.IsTrue(client.Player.GainedWaypoints.Any(w => w.WaypointId == 211));
            var select = new SelectWaypointPacket { MapInstanceId = 2047, WaypointId = 361 };
            h.Objects.SelectWaypoint(client, select);
            Assert.IsNull(client.PendingTransfer);
            client.Player.GainedWaypoints.Add(new Rasa.Structures.Char.CharacterTeleporterEntry(
                client.Player.Id, 361, (byte)WaypointType.Waypoint));
            h.Objects.SelectWaypoint(client, select);
            Assert.IsNotNull(client.PendingTransfer);
            h.Objects.TeleportAcknowledge(client);
            Assert.AreEqual(map.Teleporters[361].Position + Vector3.UnitY, client.Player.Position);
            W.Reload(h);
            foreach (var sample in tracks[2])
                h.MoveTo(sample);

            // The approach is untimed. Ask from the last walkable sample without
            // using Talk, which would move the character onto the contact.
            h.UtcNow = h.UtcNow.AddMinutes(15);
            h.Manager.EvaluateDeadlines(client);
            Assert.IsNull(client.PendingTransfer);
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1461, 3));
            using (var unit = h.CreateChar())
                Assert.IsNull(unit.CharacterMissionDeadlines.Get(client.Player.Id, 1461));
            h.Drain();
            new NpcManager(h, h.Manager).RequestNpcConverse(client, new RequestNPCConversePacket { EntityId = shaw.EntityId });
            var conversation = h.Drain().OfType<ConversePacket>().Single().ConvoDataDict;
            PlateauCampResistanceTests.AssertHandInTopic(conversation, 1461, 3);
            Assert.IsTrue(h.Manager.CompleteOfferedObjective(client, shaw.EntityId, 1461, 3, 1));
            using (var unit = h.CreateChar())
                Assert.AreEqual(h.UtcNow.AddMinutes(10), unit.CharacterMissionDeadlines.Get(client.Player.Id, 1461).DueAtUtc);
        }

        [TestMethod]
        public void DeadlineStartsAtShawAndReleasesBothSoldiers()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var maddox = Npc(map, 820024);
            CollectionAssert.AreEqual(new uint[] { 123167, 123202, 123177, 123182 },
                W.Offer(h, maddox, 1461).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            Accept(h, maddox, 1461);
            h.UtcNow = h.UtcNow.AddMinutes(15);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Active, h.Client.Player.Missions[1461].State);
            Talk(h, Npc(map, 820032), 1461, 3);
            var due = h.UtcNow.AddMinutes(10);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            var before = h.Context.ReadRewardTotals();
            W.Reload(h);
            using (var unit = h.CreateChar())
                Assert.AreEqual(due, unit.CharacterMissionDeadlines.Get(h.Client.Player.Id, 1461).DueAtUtc);
            h.UtcNow = due.AddMilliseconds(-1);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Active, h.Client.Player.Missions[1461].State);
            h.UtcNow = due;
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Failed, h.Client.Player.Missions[1461].State);
            E.Tick(h, map, 250);
            Assert.IsFalse(Alive(map).Any(c => c.DbId is 820034 or 820035));
            Assert.AreEqual(before, h.Context.ReadRewardTotals());
            Assert.IsTrue(h.Manager.TryClear(h.Client, 1461));
            Accept(h, maddox, 1461);
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1461, 3));
        }

        [TestMethod]
        public void OnlyShawDispatchesTheUnitAndRichardsonPaysOnce()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var maddox = Npc(map, 820024);
            var shaw = Npc(map, 820032);
            var richardson = Npc(map, 820033);
            void EnterPerimeter()
            {
                var point = richardson.Position;
                h.MoveTo(point);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, point + new Vector3(0, 0, 8), point);
            }

            Accept(h, maddox, 1461);
            EnterPerimeter();
            Assert.IsFalse(h.Client.Player.Missions[1461].Completeable);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, richardson.EntityId, 1461, 3, 1));
            Talk(h, shaw, 1461, 3);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1461, 5));
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1461, 6));
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1461, 2));
            W.Reload(h);
            E.Tick(h, map, 250);
            var unit = new[] { E.Follower(h, map, 1461, "infantry"), E.Follower(h, map, 1461, "shotgunner") };
            E.WalkTo(h, map, richardson.Position, new(), unit, arrival: 6, stride: 1);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            Assert.IsNull(E.SceneCreature(h, map, 1461, "infantry"));
            Assert.IsNull(E.SceneCreature(h, map, 1461, "shotgunner"));
            Assert.IsTrue(h.Client.Player.Missions[1461].Completeable);
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, shaw.EntityId, 1461, 0));
            W.CompleteAndCheckReward(h, richardson, 1461, 0, 130000, 6900);
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, richardson.EntityId, 1461, 0));
        }

        [TestMethod]
        public void AbandonAndRetryLeaveTheOtherUnitInPlace()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var maddox = Npc(map, 820024);
            var shaw = Npc(map, 820032);
            var other = h.Context.CreateAdditionalClient(2, manager: h.Manager);
            CellManager.Instance.RemoveFromWorld(other);
            other.Player.MapChannel.ClientList.Remove(other);
            other.Player.MapChannel = other.Player.RuntimeMapChannel = map;
            other.Player.MapContextId = 2047;
            map.ClientList.Add(other);
            other.SetWorldPosition(maddox.Position, 0);
            CellManager.Instance.AddToWorld(other);
            foreach (var client in new[] { h.Client, other })
            {
                client.SetWorldPosition(maddox.Position, 0);
                CellManager.Instance.UpdateVisibility(client);
                Assert.IsTrue(h.Manager.AcceptOfferedMission(client, maddox.EntityId, 1461));
                client.SetWorldPosition(shaw.Position, 0);
                CellManager.Instance.UpdateVisibility(client);
                Assert.IsTrue(h.Manager.CompleteOfferedObjective(client, shaw.EntityId, 1461, 3, 1));
            }

            void Check(int mine)
            {
                E.Tick(h, map, 250);
                E.Tick(h, map, 250);
                var soldiers = Alive(map).Where(c => c.DbId is 820034 or 820035).ToArray();
                Assert.AreEqual(mine, soldiers.Count(c => c.SpawnPool.FollowOwnerCharacterId == h.Client.Player.Id));
                Assert.AreEqual(2, soldiers.Count(c => c.SpawnPool.FollowOwnerCharacterId == other.Player.Id));
                Assert.AreSame(shaw, Npc(map, 820032));
            }
            Check(2);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1461));
            Check(0);
            Assert.IsTrue(h.Manager.TryClear(h.Client, 1461));
            Accept(h, maddox, 1461);
            Talk(h, shaw, 1461, 3);
            Check(2);
        }
    }
}
