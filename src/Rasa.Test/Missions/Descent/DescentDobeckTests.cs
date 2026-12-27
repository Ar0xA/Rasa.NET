using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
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
    public class DescentDobeckTests
    {
        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        public void OnlyCrowleyCanRecordTheArmorDecision(int reply)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var body = Npc(map, 820021);
            Assert.AreEqual(NpcPose.LyingDown, body.Pose);
            var crowley = Npc(map, 510158);
            var burr = Npc(map, 820002);
            uint Decision() => AshenFormalComplaintsTests.Flag(h, 1470001);
            var manager = new NpcManager(h, h.Manager);
            void Send(Creature npc, int choice) =>
                manager.PerformNPCChoice(h.Client, new PerformNPCChoicePacket
                {
                    EntityId = npc.EntityId, MissionId = 1470, ObjectiveId = 1,
                    PlayerFlagId = 1, ChoiceIdx = choice
                });

            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, crowley, 1470));
            Assert.IsTrue(PlateauRetreadCampTests.Offers(h, body, 1470));
            Accept(h, body, 1470);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1470));
            W.Reload(h);
            Accept(h, body, 1470);
            Conversation(h, burr);
            Send(burr, reply);
            Assert.IsTrue(Conversation(h, crowley).ContainsKey(ConversationType.ObjectiveChoice));
            Send(crowley, 3);
            Assert.AreEqual(0U, Decision());
            Assert.IsFalse(h.Client.Player.Missions[1470].Completeable);
            Assert.IsTrue(Conversation(h, crowley).ContainsKey(ConversationType.ObjectiveChoice));
            Send(crowley, reply);
            Assert.IsTrue(h.Client.Player.Missions[1470].Completeable);
            Send(crowley, 3 - reply);
            W.Reload(h);
            Assert.AreEqual((uint)reply, Decision());
            Assert.IsFalse(Conversation(h, crowley).ContainsKey(ConversationType.ObjectiveChoice));
            FailedTurnInPaysNothing(h, crowley, 1470, 0);
            W.CompleteAndCheckReward(h, crowley, 1470, 0, 60000, 3450);
            W.Reload(h);
            Assert.AreEqual((uint)reply, Decision());
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, body, 1470));
        }
    }
}
