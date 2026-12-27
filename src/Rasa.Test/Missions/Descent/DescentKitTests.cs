using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesPreoDasTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentKitTests
    {
        private static DynamicObject Kit(MapChannel map, uint owner, int index) =>
            map.DynamicObjects.Single(o => o.IsInWorld && o.SceneMissionId == 1463 &&
                o.SceneOwnerCharacterId == owner && o.SceneActorRole == $"artifact-kit-{index}");

        [TestMethod]
        public void TenDifferentKitsPersistAndPayOnlyOnce()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var yardley = Npc(map, 820016);
            Accept(h, yardley, 1463);
            h.Manager.Scenes.Resume(h.Client);
            var owner = h.Client.Player.Id;
            var first = Kit(map, owner, 1);
            Use(h, map, first, 1);
            Assert.AreEqual(0U, W.Held(h, 111192));
            Assert.AreEqual(200U, (uint)first.StateId);
            uint count = 0;
            foreach (var index in new[] { 1, 10, 4, 3, 5, 6, 9, 7, 8, 2 })
            {
                var kit = Kit(map, owner, index);
                Assert.AreEqual((7112U, 176U, 200U), ((uint)kit.EntityClassId, kit.NameOverrideId, (uint)kit.StateId));
                Assert.IsFalse(h.Client.Player.Missions[1463].Completeable);
                Use(h, map, kit, 3);
                Assert.AreEqual(++count, W.Held(h, 111192));
                Assert.AreEqual(201U, (uint)kit.StateId);
                if (count == 5)
                {
                    h.Manager.Scenes.Detach(h.Client, map);
                    W.Reload(h);
                    h.Manager.Scenes.Resume(h.Client);
                    kit = Kit(map, owner, index);
                    Assert.AreEqual(201U, (uint)kit.StateId);
                }
                Use(h, map, kit, 3);
                Assert.AreEqual(count, W.Held(h, 111192));
            }
            Assert.IsTrue(h.Client.Player.Missions[1463].Completeable);
            FailedTurnInPaysNothing(h, yardley, 1463, 0);
            Assert.AreEqual(10U, W.Held(h, 111192));
            W.CompleteAndCheckReward(h, yardley, 1463, 0, 130000, 6900);
            Assert.AreEqual(0U, W.Held(h, 111192));
        }

        [TestMethod]
        public void FullInventoryLeavesKitClosedAndAbandonResetsIt()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var yardley = Npc(map, 820016);
            Accept(h, yardley, 1463);
            h.Manager.Scenes.Resume(h.Client);
            var kit = Kit(map, h.Client.Player.Id, 1);
            WildernessAliaBranchesTests.FillCategory(h, 11519, 50);
            Use(h, map, kit, 3);
            Assert.AreEqual(0U, W.Held(h, 111192));
            Assert.AreEqual(200U, (uint)kit.StateId);
            WildernessAliaBranchesTests.FreeOneSlot(h, 11519);
            Use(h, map, kit, 3);
            Assert.AreEqual(1U, W.Held(h, 111192));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1463));
            Assert.AreEqual(0U, W.Held(h, 111192));
            Accept(h, yardley, 1463);
            h.Manager.Scenes.Resume(h.Client);
            var fresh = Kit(map, h.Client.Player.Id, 1);
            Assert.AreEqual(200U, (uint)fresh.StateId);
            Use(h, map, fresh, 3);
            Assert.AreEqual(1U, W.Held(h, 111192));
        }

        [TestMethod]
        public void TwoOwnersHaveIndependentKits()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var yardley = Npc(map, 820016);
            Accept(h, yardley, 1463);
            h.Manager.Scenes.Resume(h.Client);
            var other = h.Context.CreateAdditionalClient(2, manager: h.Manager);
            try
            {
                CellManager.Instance.RemoveFromWorld(other);
                other.Player.MapChannel.ClientList.Remove(other);
                other.Player.MapChannel = map;
                other.Player.RuntimeMapChannel = map;
                other.Player.MapContextId = 2047;
                map.ClientList.Add(other);
                other.SetWorldPosition(yardley.Position, 0);
                CellManager.Instance.AddToWorld(other);
                Assert.IsTrue(h.Manager.AcceptOfferedMission(other, yardley.EntityId, 1463));
                h.Manager.Scenes.Resume(other);
                var own = Kit(map, h.Client.Player.Id, 1);
                var theirs = Kit(map, other.Player.Id, 1);
                Assert.AreNotEqual(own.EntityId, theirs.EntityId);
                Use(h, map, theirs, 3);
                Assert.AreEqual(0U, W.Held(h, 111192));
                Use(h, map, own, 3);
                Assert.AreEqual(1U, W.Held(h, 111192));
                Assert.AreEqual(200U, (uint)theirs.StateId);
            }
            finally
            {
                h.Manager.Scenes.Detach(other, map);
                CellManager.Instance.RemoveFromWorld(other);
                map.ClientList.Remove(other);
            }
        }
    }
}
