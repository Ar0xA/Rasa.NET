using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Packets.Mission.Server;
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
    public class DescentFortVirgilTests
    {
        private static readonly Vector3 Wormhole = new(-349.69f, 713.75f, -741.15f);

        internal static MapChannel Enter(WildernessRuntimeTestHarness h)
        {
            var map = PlateauInstanceMaps.LoadMap(h, 2047);
            var client = h.Client;
            CellManager.Instance.RemoveFromWorld(client);
            client.Player.MapChannel.ClientList.Remove(client);
            client.Player.MapChannel = map;
            client.Player.RuntimeMapChannel = map;
            client.Player.MapContextId = 2047;
            map.ClientList.Add(client);
            h.MoveTo(Wormhole);
            CellManager.Instance.AddToWorld(client);
            h.Drain();
            return map;
        }

        [TestMethod]
        public void RosterFollowsTheDialogueOrderAndOffersAgainOnlyOnEntry()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            int Calls() => h.Drain().OfType<DispenseRadioMissionPacket>().Count(p => p.MissionId == 1496);
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, 1496));
            h.Manager.OfferArrivalMissions(h.Client);
            Assert.AreEqual(1, Calls());
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, 1496));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1496));
            h.Drain();
            var outside = Wormhole + new Vector3(0,0,16);
            var inside = Wormhole + new Vector3(0,0,15);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, inside, outside);
            Assert.AreEqual(0, Calls());
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, outside, inside);
            Assert.AreEqual(1, Calls());
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, 1496));
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, outside, inside);
            Assert.AreEqual(0, Calls());
            var chen = Npc(map, 510159);
            Assert.IsEmpty(Topics(h, chen, 1496));
            Talk(h, Npc(map, 510157), 1496, 4);
            Talk(h, chen, 1496, 1);
            W.Reload(h);
            Talk(h, Npc(map, 510154), 1496, 2);
            Talk(h, Npc(map, 510153), 1496, 3);
            var general = Npc(map, 820001);
            FailedTurnInPaysNothing(h, general, 1496, 0);
            W.CompleteAndCheckReward(h, general, 1496, 0, 60000, 3450);
            Assert.AreEqual(1, h.Drain().OfType<MissionRewardedPacket>().Count(p => p.MissionId == 1496));
        }

        [TestMethod]
        public void MaximillianAndTenOtherMoxAreIndependent()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var burr = Npc(map, 820002);
            Assert.HasCount(4, W.Offer(h, burr, 1539).SelectableReward);
            Accept(h, burr, 1539);
            AshenScavengerTests.Kill(h, map, 820005, new uint[] { 820005 });
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1539, 1));
            for (int i = 0; i < 10; i++)
            {
                if (i == 5) W.Reload(h);
                Assert.IsFalse(h.Client.Player.Missions[1539].Completeable);
                AshenScavengerTests.Kill(h, map, 820004, new uint[] { 820004 });
            }
            Assert.AreEqual(1, h.Drain().OfType<MissionCompleteablePacket>().Count(p => p.MissionId == 1539 && p.IsCompleteable));
            FullBagWaits(h, burr, 1539, 0, 3869);
            FailedTurnInPaysNothing(h, burr, 1539, 0);
            W.CompleteAndCheckReward(h, burr, 1539, 0, 130000, 6900);
        }

        [TestMethod]
        public void TenPersonalPickupsAndOneLerchExchangePayOnce()
        {
            using var h = WildernessRuntimeTestHarness.Create(lootRoll: (min, max) => max - 1);
            var map = Enter(h);
            var burr = Npc(map, 820002);
            var lerch = Npc(map, 820003);
            var pools = new uint[] { 820006 };
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820006, pools), 111193));
            Accept(h, burr, 1542);
            Assert.IsEmpty(Topics(h, lerch, 1542));
            for (uint i = 0; i < 10; i++)
            {
                var loot = AshenScavengerTests.Kill(h, map, 820006, pools);
                Assert.IsTrue(Holds(loot, 111193));
                Assert.AreEqual(i, W.Held(h, 111193));
                PickUp(h, loot);
                if (i == 4) W.Reload(h);
            }
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820006, pools), 111193));
            Talk(h, lerch, 1542, 2);
            Assert.AreEqual(1U, W.Held(h, 111194));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1542));
            Assert.AreEqual(0U, W.Held(h, 111194));
            Assert.AreEqual(10U, W.Held(h, 111193));
            Accept(h, burr, 1542);
            Talk(h, lerch, 1542, 2);
            Assert.IsEmpty(Topics(h, lerch, 1542));
            FailedTurnInPaysNothing(h, burr, 1542, 0);
            Assert.AreEqual(1U, W.Held(h, 111194));
            W.CompleteAndCheckReward(h, burr, 1542, 0, 130000, 6900);
            Assert.AreEqual(0U, W.Held(h, 111193));
            Assert.AreEqual(0U, W.Held(h, 111194));
        }
    }
}
