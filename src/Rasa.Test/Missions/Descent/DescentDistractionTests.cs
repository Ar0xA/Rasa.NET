using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures.World;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using Rasa.Test.Missions.Plateau;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Structures;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesPreoDasTests;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentDistractionTests
    {
        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 1)]
        [DataRow(2, 2)]
        [DataRow(2, 3)]
        public void EntryAloneEarnsOneReward(int opened, int choice)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var map = PlateauInstanceMaps.ThroughTheDoor(h, 2156);
            var contact = Npc(map, 820045);
            uint[] modules = { 123197, 123002, 123272, 123147 };
            CollectionAssert.AreEqual(modules, W.Offer(h, contact, 1557).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            Accept(h, contact, 1557);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1557));
            Accept(h, contact, 1557);
            h.Manager.Scenes.Resume(h.Client);
            var from = new Vector3(-101, 11, 56);
            h.MoveTo(from);
            for (int z = 57; z <= 61; z++)
            {
                Assert.IsFalse(h.Client.Player.Missions[1557].Completeable);
                var to = new Vector3(-101, 11, z);
                h.MoveTo(to);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
                from = to;
            }
            Assert.IsTrue(h.Client.Player.Missions[1557].Completeable);
            for (int i = 1; i <= opened; i++)
            {
                var chest = Chest(choice == 3 ? 3 - i : i);
                Assert.AreEqual(10308U, (uint)chest.EntityClassId);
                Use(h, map, chest, 3);
                Assert.AreEqual(200U, (uint)chest.StateId);
                Use(h, map, chest, 1);
                Assert.AreEqual(201U, (uint)chest.StateId);
                Use(h, map, chest, 1);
                Assert.IsTrue(h.Client.Player.Missions[1557].Completeable);
            }
            W.Reload(h);
            h.MoveTo(contact.Position);
            FailedTurnInPaysNothing(h, contact, 1557, choice);
            W.CompleteAndCheckReward(h, contact, 1557, choice, 0, 4800);
            Assert.AreEqual(1U, W.Held(h, modules[choice]));
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, contact, 1557));

            DynamicObject Chest(int index) => map.DynamicObjects.Single(o => o.IsInWorld && o.SceneMissionId == 1557 &&
                o.SceneOwnerCharacterId == h.Client.Player.Id && o.SceneActorRole == $"reliquary-{index}");
        }

        [TestMethod]
        public void SquadMembersOpenOnlyTheirOwnReliquaries()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var map = PlateauInstanceMaps.ThroughTheDoor(h, 2156);
            var contact = Npc(map, 820045);
            using var mate = new Mate(h, map, contact.Position);
            Accept(h, contact, 1557);
            mate.Accept(contact, 1557);
            mate.Settle(map);
            DynamicObject First(uint owner) => map.DynamicObjects.Single(o => o.IsInWorld &&
                o.SceneMissionId == 1557 && o.SceneOwnerCharacterId == owner && o.SceneActorRole == "reliquary-1");
            var own = First(h.Client.Player.Id);
            var theirs = First(mate.Client.Player.Id);
            Assert.AreNotEqual(own.EntityId, theirs.EntityId);
            Use(h, map, theirs, 1);
            Assert.AreEqual(200U, (uint)theirs.StateId);
            Use(h, map, own, 1);
            Assert.AreEqual(201U, (uint)own.StateId);
            Assert.AreEqual(200U, (uint)theirs.StateId);
            Assert.IsFalse(mate.Client.Player.Missions[1557].Completeable);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1557));
            mate.Settle(map);
            Assert.IsFalse(own.IsInWorld);
            Assert.IsTrue(theirs.IsInWorld);
        }
    }
}
