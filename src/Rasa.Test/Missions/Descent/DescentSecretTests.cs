using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Structures;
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
            void Enter(Vector3 at, int steps)
            {
                var before = at - Vector3.UnitX * steps;
                for (var i = 0; i < steps; i++)
                {
                    var next = before + Vector3.UnitX;
                    h.MoveTo(next);
                    h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, before, next);
                    before = next;
                }
            }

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
