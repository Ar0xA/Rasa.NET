using Rasa.Packets.MapChannel.Client;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Plateau.PlateauCampResistanceTests;
using E = Rasa.Test.Missions.Marshes.MarshesEscortsTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentOfficersClubTests
    {
        private static void Cross(WildernessRuntimeTestHarness h, Vector3 point)
        {
            h.MoveTo(point);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, point + new Vector3(15, 0, 0), point);
        }

        [TestMethod]
        public void UndistractedCrossingFailsAndAllowsRetry()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var cannell = Npc(map, 820007);
            Accept(h, cannell, 1351);
            Assert.IsEmpty(Topics(h, Npc(map, 820009), 1351));
            Talk(h, Npc(map, 820008), 1351, 5);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            var sara = E.SceneCreature(h, map, 1351, "sara");
            Assert.IsNotNull(sara);
            Assert.AreEqual(h.Client.Player.Id, sara.SpawnPool.FollowOwnerCharacterId);
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1351, 4));
            Cross(h, new(-366, 737, -664));
            Assert.AreEqual(MissionObjectiveState.Failed, Objective(h, 1351, 3));
            Assert.IsFalse(h.Client.Player.Missions[1351].Completeable);
            Assert.IsTrue(h.Manager.TryClear(h.Client, 1351));
            E.Tick(h, map, 250);
            Assert.IsNull(E.SceneCreature(h, map, 1351, "sara"));
            Accept(h, cannell, 1351);
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1351, 5));
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void InitiationPaysOnceAndReclaimsTelechute(int jumps)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var cannell = Npc(map, 820007);
            h.MoveTo(cannell.Position);
            Conversation(h, cannell);
            Assert.IsFalse(h.Manager.TryAcceptNpcMission(h.Client, cannell.EntityId, 1348));
            Conversation(h, cannell);
            Assert.IsFalse(h.Manager.TryAcceptNpcMission(h.Client, cannell.EntityId, 1359));
            Accept(h, cannell, 1351);
            Talk(h, Npc(map, 820008), 1351, 5);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            var sara = E.SceneCreature(h, map, 1351, "sara");
            Assert.IsNotNull(sara);
            Assert.AreEqual(h.Client.Player.Id, sara.SpawnPool.FollowOwnerCharacterId);
            Talk(h, Npc(map, 820009), 1351, 3);
            Cross(h, new(-366, 737, -664));
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1351, 3));
            if (jumps != 1)
            {
                Cross(h, new(-325, 737, -649));
                Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1351, 1001));
                Cross(h, new(-325, 714, -649));
                E.Tick(h, map, 250);
                E.Tick(h, map, 250);
                Assert.IsNull(E.SceneCreature(h, map, 1351, "sara"));
                var tunnel = E.SceneCreature(h, map, 1351, "sara-tunnel");
                Assert.IsNotNull(tunnel);
                Assert.AreEqual(h.Client.Player.Id, tunnel.SpawnPool.FollowOwnerCharacterId);
                Assert.IsLessThan(718f, tunnel.Position.Y);
            }
            Cross(h, new(-347.44f, 714.6f, -694.44f));
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            Assert.IsNull(E.SceneCreature(h, map, 1351, "sara"));
            Assert.IsNotNull(E.SceneCreature(h, map, 1351, "sara-arrived"));
            Assert.IsNull(E.SceneCreature(h, map, 1351, "sara-tunnel"));
            W.CompleteAndCheckReward(h, Npc(map, 820010), 1351, 0, 90000, 5100);
            Accept(h, cannell, 1348);
            Assert.AreEqual(1U, W.Held(h, 97498));
            if (jumps == 1)
            {
                Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1348));
                Assert.AreEqual(0U, W.Held(h, 97498));
                Accept(h, cannell, 1348);
            }
            for (uint jump = 1; jump <= jumps; jump++)
            {
                var objective = jump * 2 - 1;
                Cross(h, new(-335, 737.49f, -611));
                Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1348, objective));
                h.MoveTo(new(-335, 739.16f, -611));
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, new(-335, 737.49f, -611), new(-335, 739.16f, -611));
                Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1348, objective));
                var transfer = h.Client.PendingTransfer;
                Assert.IsNotNull(transfer);
                Assert.IsLessThan(2f, Vector3.Distance(new(-330, 737.5f, -619), transfer.DestinationPosition));
                h.Client.PendingTransfer = null;
                h.MoveTo(transfer.DestinationPosition);
                W.Reload(h);
                Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1348, objective));
                Assert.AreEqual(1U, W.Held(h, 97498));
                Assert.IsNull(h.Client.PendingTransfer);
                if (jump == 3)
                {
                    Assert.IsFalse(h.Client.Player.Missions[1348].Completeable);
                    Talk(h, cannell, 1348, 7);
                    break;
                }
                h.MoveTo(cannell.Position);
                var npcs = new NpcManager(h, h.Manager);
                var topics = Conversation(h, cannell);
                Assert.IsTrue(topics.ContainsKey(ConversationType.ObjectiveChoice), string.Join(",", topics.Keys));
                npcs.PerformNPCChoice(h.Client, new PerformNPCChoicePacket
                {
                    EntityId = cannell.EntityId, MissionId = 1348, ObjectiveId = objective + 1,
                    PlayerFlagId = 1, ChoiceIdx = jump == jumps ? 2 : 1
                });
                Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1348, objective + 1));
                Assert.AreEqual(jump == jumps, h.Client.Player.Missions[1348].Completeable);
            }
            W.Reload(h);
            Assert.IsTrue(h.Client.Player.Missions[1348].Completeable);
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1348, 6));
            W.CompleteAndCheckReward(h, cannell, 1348, 0, 60000, jumps == 3 ? 6900U : 3450U);
            W.Reload(h);
            Assert.AreEqual(0U, W.Held(h, 97498));
            Accept(h, cannell, 1359);
            Cross(h, new(-235, 737.8f, -615));
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1359, 1));
            var pad = new Vector3(-335, 737.49f, -618);
            h.MoveTo(pad);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, new(-330, 737.49f, -619), pad);
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1359, 1));
            W.Reload(h);
            Cross(h, new(-315.5f, 737.77f, -669.5f));
            Cross(h, new(-235, 737.8f, -615));
            W.CompleteAndCheckReward(h, cannell, 1359, 0, 60000, 3450);
        }
    }
}
