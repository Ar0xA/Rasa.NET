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
        public void TwoCharactersCanDeliverToOppositeOfficersInTheSameFort()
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
            }
            finally
            {
                CellManager.Instance.RemoveFromWorld(other);
                map.ClientList.Remove(other);
            }
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void DeliveryCommitsOnePathOnlyAfterPayout(bool kathPath)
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
                if (count == 9) W.Reload(h);
            }
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820018, pools), 111208));
            FailedTurnInPaysNothing(h, merrick, 1471, 0);
            Assert.AreEqual(20U, W.Held(h, 111208));
            W.CompleteAndCheckReward(h, merrick, 1471, 0, 280000, 9400);
            Assert.AreEqual(0U, W.Held(h, 111208));
        }
    }
}
