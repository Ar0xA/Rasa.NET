using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Rasa.Game;
using Rasa.Packets.MapChannel.Server;
using Rasa.Packets.Mission.Server;
using Rasa.Test.Missions.Abyss;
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
        [DataRow(1, false)]
        [DataRow(1, true)]
        [DataRow(2, false)]
        [DataRow(2, true)]
        public void OnlyCrowleyCanRecordTheArmorDecision(int reply, bool continueToKarloff)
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
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, crowley, 1488));
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, crowley, 1550));
            FailedTurnInPaysNothing(h, crowley, 1470, 0);
            W.CompleteAndCheckReward(h, crowley, 1470, 0, 60000, 3450);
            W.Reload(h);
            Assert.AreEqual((uint)reply, Decision());
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, body, 1470));
            VerifySeismic(h, map, crowley, reply == 1 ? 1550U : 1488U, continueToKarloff);
        }

        private static void VerifySeismic(WildernessRuntimeTestHarness h, MapChannel map, Creature crowley, uint id, bool continueToKarloff)
        {
            var other = id == 1550 ? 1488U : 1550U;
            var charm = id == 1550 ? 1U : 0U;
            Assert.IsTrue(PlateauRetreadCampTests.Offers(h, crowley, id));
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, crowley, other));
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, crowley.EntityId, other));
            Accept(h, crowley, id);
            h.Manager.Scenes.Resume(h.Client);
            Assert.AreEqual(charm, W.Held(h, 111199));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, id));
            Assert.AreEqual(0U, W.Held(h, 111199));
            Accept(h, crowley, id);
            h.Manager.Scenes.Resume(h.Client);
            var npc = new NpcManager(h, h.Manager);
            var roles = new[] { "upper", "lower", "master" };
            foreach (var step in id == 1550 ? new uint[] { 2, 1, 3 } : new uint[] { 3, 2, 1 })
            {
                var terminal = map.DynamicObjects.Single(o => o.IsInWorld && o.SceneMissionId == id &&
                    o.SceneOwnerCharacterId == h.Client.Player.Id && o.SceneActorRole == roles[step - 1]);
                Assert.AreEqual(10519U, (uint)terminal.EntityClassId);
                Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, id, 0, null));
                h.MoveTo(terminal.Position);
                h.Drain();
                void Open() => npc.RequestNpcConverse(h.Client, new RequestNPCConversePacket
                {
                    EntityId = terminal.EntityId, ActionId = ActionId.Converse, ActionArgId = 1
                });
                int Download(uint objective)
                {
                    npc.CompleteNPCObjective(h.Client, new CompleteNPCObjectivePacket
                    {
                        EntityId = terminal.EntityId, MissionId = id, ObjectiveId = objective, PlayerFlagId = 1
                    });
                    return h.Drain().OfType<ObjectiveCompletedPacket>().Count(p => p.MissionId == id);
                }

                Open();
                var talk = h.Drain().OfType<ConversePacket>().Single();
                var topic = ((List<CompleteableObjectives>)talk.ConvoDataDict[ConversationType.ObjectiveComplete]).Single();
                Assert.AreEqual(((int)id, (int)step, 1), (topic.MissionId, topic.ObjectiveId, topic.PlayerFlagId));
                Assert.AreEqual(0, Download(step % 3 + 1));
                Open();
                h.Drain();
                Assert.AreEqual(1, Download(step));
                Assert.AreEqual(0, Download(step));
                h.Manager.Scenes.Detach(h.Client, map);
                W.Reload(h);
                h.Manager.Scenes.Resume(h.Client);
                Assert.AreEqual(charm, W.Held(h, 111199));
            }
            Assert.IsTrue(h.Client.Player.Missions[id].Completeable);
            if (continueToKarloff)
                VerifyWolves(h, map, id);
            else
                AbyssInstance.RadioReward(h, id, 280000, 9400);
            Assert.AreEqual(0U, W.Held(h, 111199));
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, crowley, other));
        }

        private static void VerifyWolves(WildernessRuntimeTestHarness h, MapChannel map, uint seismic)
        {
            uint id = seismic == 1550 ? 1489U : 1490U;
            uint other = seismic == 1550 ? 1490U : 1489U;
            var karloff = Npc(map, 820022);
            var entrance = new Vector3(177.5f, 242.2f, 37);
            void EnterTunnel() => h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, entrance - new Vector3(13, 0, 0), entrance);
            int Calls() => h.Drain().OfType<DispenseRadioMissionPacket>().Count(p => p.MissionId == id || p.MissionId == other);
            h.Drain();
            EnterTunnel();
            Assert.AreEqual(0, Calls());
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, id));
            var unpaid = h.Context.ReadRewardTotals();
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, seismic, null, null));
            Assert.AreEqual(unpaid, h.Context.ReadRewardTotals());
            Assert.AreEqual(0, Calls());
            Assert.AreEqual(seismic == 1550 ? 1U : 0U, W.Held(h, 111199));
            Assert.IsTrue(h.Manager.TryCompleteRadioMission(h.Client, seismic, 0, null));
            var packets = h.Drain().ToList();
            var reward = packets.OfType<MissionRewardedPacket>().Single(p => p.MissionId == seismic);
            var offer = packets.OfType<DispenseRadioMissionPacket>().Single(p => p.MissionId == id || p.MissionId == other);
            Assert.IsTrue(packets.IndexOf(reward) < packets.IndexOf(offer));
            void CheckPreview(DispenseRadioMissionPacket packet)
            {
                Assert.AreEqual(id, packet.MissionId);
                var preview = packet.MissionInfo.MissionConstantData.RewardInfo;
                CollectionAssert.AreEqual(new uint[] { 46393, 46449, 46497, 46425 },
                    preview.SelectableReward.Select(item => item.ItemTemplateId).ToArray());
                CollectionAssert.AreEqual(id == 1489 ? new uint[] { 115851 } : System.Array.Empty<uint>(),
                    preview.FixedReward.FixedItems.Select(item => item.ItemTemplateId).ToArray());
            }
            CheckPreview(offer);
            EnterTunnel();
            CheckPreview(h.Drain().OfType<DispenseRadioMissionPacket>().Single(p => p.MissionId == id || p.MissionId == other));
            h.Client.InvalidateMissionSession();
            W.Reload(h);
            h.Drain();
            h.Manager.OfferArrivalMissions(h.Client);
            CheckPreview(h.Drain().OfType<DispenseRadioMissionPacket>().Single(p => p.MissionId == id || p.MissionId == other));
            EnterTunnel();
            CheckPreview(h.Drain().OfType<DispenseRadioMissionPacket>().Single(p => p.MissionId == id || p.MissionId == other));
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, other));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, id));
            h.Drain();
            h.Manager.OfferArrivalMissions(h.Client);
            EnterTunnel();
            Assert.AreEqual(0, Calls());
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, id));
            Assert.AreEqual(MissionState.Failed, h.Client.Player.Missions[id].State);
            h.Drain();
            EnterTunnel();
            Assert.AreEqual(1, Calls());
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, id));
            var before = h.Context.ReadRewardTotals();
            var due = h.UtcNow.AddMinutes(10);
            h.UtcNow = h.UtcNow.AddMinutes(4);
            W.Reload(h);
            using (var unit = h.CreateChar())
                Assert.AreEqual(due, unit.CharacterMissionDeadlines.Get(h.Client.Player.Id, id).DueAtUtc);
            h.UtcNow = due.AddMilliseconds(-1);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Active, h.Client.Player.Missions[id].State);
            h.UtcNow = due;
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Failed, h.Client.Player.Missions[id].State);
            Assert.AreEqual(before, h.Context.ReadRewardTotals());
            W.Reload(h);
            h.Drain();
            h.Manager.OfferArrivalMissions(h.Client);
            Assert.AreEqual(1, Calls());
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, id));
            Assert.IsEmpty(Topics(h, Npc(map, 510158), id));
            Talk(h, karloff, id, 1);
            h.UtcNow = h.UtcNow.AddMinutes(11);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, id, 0, null));
            uint rifles = W.Held(h, 115851);
            FailedTurnInPaysNothing(h, karloff, id, 0);
            Assert.AreEqual(rifles, W.Held(h, 115851));
            W.CompleteAndCheckReward(h, karloff, id, 0, 130000, 9400);
            Assert.AreEqual(rifles + (id == 1489 ? 1U : 0U), W.Held(h, 115851));
            W.Reload(h);
            h.Drain();
            h.Manager.OfferArrivalMissions(h.Client);
            EnterTunnel();
            Assert.AreEqual(0, Calls());
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, other));
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, id));
        }
    }
}
