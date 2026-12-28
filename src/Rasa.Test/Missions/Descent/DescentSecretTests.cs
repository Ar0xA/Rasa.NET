using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Packets.MapChannel.Client;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    [DoNotParallelize]
    public class DescentSecretTests
    {
        private const uint Mission = 1772;

        private static void CrossArea(Client client, System.Action<Vector3> move, Vector3 at, int steps)
        {
            var before = at - Vector3.UnitX * steps;
            move(before);
            for (var i = 0; i < steps; i++)
            {
                var next = before + Vector3.UnitX;
                move(next);
                client.MissionAreaService.RecordAcceptedMovement(client, before, next);
                before = next;
            }
        }

        [TestMethod]
        [DataRow(false, false)]
        [DataRow(true, false)]
        [DataRow(true, true)]
        public void LateMemberUsesCurrentChamberClearButNeedsOwnFunction(bool refill, bool leave)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var captain = Npc(copy, 510194);
            h.Client.Player.MissionHistory[1771] = MissionState.Completed;
            GrottoTemple.CatchUp(copy);
            foreach (var piece in GrottoTemple.Solution)
                copy.Temple.Press(piece.SignClass, h.Client.Player.EntityId);

            void ClearGroup()
            {
                h.MoveTo(new(232, 171, -284));
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                var group = Alive(copy).Where(c => c.SpawnPool?.DbId == 820054).ToArray();
                Assert.HasCount(3, group);
                foreach (var creature in group)
                    AshenScavengerTests.KillForGood(h, copy, creature);
            }

            ClearGroup();
            var shrine = copy.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402);
            PlateauTrinityBridgeLogosTests.UseShrine(h, copy, shrine);
            Assert.IsTrue(h.Client.Player.Logos.Contains(402));

            using var mate = new Mate(h, copy, captain.Position);
            var client = mate.Client;
            client.MissionAreaService = new MissionAreaService(() => h.Manager);
            mate.Accept(captain, Mission);
            void Enter(uint id, Vector3 at, int steps)
            {
                Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, id));
                CrossArea(client, mate.Beside, at, steps);
            }

            Enter(1, new(-21, 184, -48), 12);
            Enter(3, new(30, 176, -286), 24);
            Enter(2, new(100, 167, -286), 16);
            if (refill)
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 120000);
            Enter(4, new(198, 172, -286), 10);
            if (refill)
            {
                Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 5));
                if (leave)
                {
                    h.Manager.Scenes.Detach(client, copy);
                    DescentRefugeTests.PlaceMember(client, outside, new(-570, 630, 718));
                }
                else
                    mate.Beside(new(232, 171, -284));
                ClearGroup();
                // Clears are announced on the next spawn worker pass.
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                if (leave)
                {
                    Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 5));
                    mate.BackInTheCopy(new(438, 234.95f, -168));
                    SpawnPoolClearedProgress.Arrived(client);
                }
                mate.Settle(copy);
            }
            Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 8));
            Assert.IsFalse(client.Player.Logos.Contains(402));
            mate.Beside(new(254, 170.93f, -284));
            h.Objects.RequestUseObjectPacket(client, new RequestUseObjectPacket
            {
                EntityId = shrine.EntityId, ActionId = ActionId.UseObject, ActionArgId = DynamicObjectManager.LogosUseArgId
            });
            ActorActionManager.Instance.DoWork(copy, 10001);
            mate.Settle(copy);
            Assert.AreEqual(1, client.Player.Logos.Count(id => id == 402));
            Enter(7, new(351, 186, -265), 11);
            Enter(6, new(312, 204, -183), 7);
            Assert.IsTrue(client.Player.Missions[Mission].Completeable);
            Assert.IsFalse(h.Client.Player.Missions.ContainsKey(Mission));
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void BowersRequiresBothGatesTheWholeGroupFunctionAndTheExit(int choice)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var captain = Npc(copy, 510194);
            var player = h.Client.Player;
            void Active(uint id) => Assert.AreEqual(MissionObjectiveState.Incomplete,
                player.Missions[Mission].Objectives[id].State, $"Expected objective {id}");
            void Enter(Vector3 at, int steps) => CrossArea(h.Client, h.MoveTo, at, steps);

            void Approach()
            {
                Enter(new(-21, 184, -48), 12);
                Active(3);
                Enter(new(30, 176, -286), 24);
                Active(2);
                Enter(new(100, 167, -286), 16);
                Active(4);
            }

            Accept(h, captain, Mission);
            Enter(new(-21, 184, -48), 12);
            Active(1);
            player.MissionHistory[1771] = MissionState.Completed;
            GrottoTemple.CatchUp(copy);
            Approach();
            Enter(new(198, 172, -286), 10);
            Active(4);
            foreach (var piece in GrottoTemple.Solution)
                copy.Temple.Press(piece.SignClass, player.EntityId);
            Enter(new(198, 172, -286), 10);
            Active(5);
            h.MoveTo(new(232, 171, -284));
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            var group = Alive(copy).Where(c => c.SpawnPool?.DbId == 820054).OrderByDescending(c => c.DbId).ToArray();
            Assert.HasCount(3, group);
            foreach (var creature in group)
            {
                Active(5);
                AshenScavengerTests.KillForGood(h, copy, creature);
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            }
            Active(8);
            var shrine = copy.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402);
            PlateauTrinityBridgeLogosTests.UseShrine(h, copy, shrine);
            Active(7);
            if (choice == 0)
            {
                Assert.IsTrue(h.Manager.TryAbandon(h.Client, Mission));
                Accept(h, captain, Mission);
                Approach();
                Enter(new(198, 172, -286), 10);
                Active(7);
            }
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, captain.EntityId, Mission, choice));
            Enter(new(351, 186, -265), 11);
            Active(6);
            Enter(new(312, 204, -183), 7);
            Assert.IsTrue(player.Missions[Mission].Completeable);
            h.MoveTo(captain.Position);
            FailedTurnInPaysNothing(h, captain, Mission, choice);
            W.CompleteAndCheckReward(h, captain, Mission, choice, 150000, 12500);
            W.Reload(h);
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, captain.EntityId, Mission, choice));
            for (uint i = 0; i < 4; i++)
                Assert.AreEqual(i == choice ? 1U : 0U, W.Held(h, 120579 + i));
        }
    }
}
