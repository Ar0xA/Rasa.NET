using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Rasa.Config;
using Rasa.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Structures.World;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesPreoDasTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentBeaconTests
    {
        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        public void EitherOwnerAllowsOneSwitchAndOnePayout(int index)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var tick = Npc(map, 820023);
            var points = ControlPoints.Instance;
            var config = points.Config;
            uint cp = (uint)(34 + index);
            DynamicObject Switch(int at) => map.DynamicObjects.Single(o => o.IsInWorld && o.SceneMissionId == 1467 &&
                o.SceneOwnerCharacterId == h.Client.Player.Id && o.SceneActorRole == $"beacon-{at}");
            try
            {
                points.Config = new ControlPointConfig();
                points.Load(h.World.ControlPointEntries.AsNoTracking().Where(p => p.Id == cp).ToList(),
                    h.World.ControlPointLinkEntries.AsNoTracking().Where(p => p.ControlPointId == cp).ToList(), null);
                points.Place(map);
                var site = points.ById(cp);
                Assert.IsNotNull(site);
                foreach (var owner in new[] { ControlPoints.Bane, ControlPoints.Afs })
                {
                    points.SetOwner(site, owner, null);
                    Accept(h, tick, 1467);
                    h.Manager.Scenes.Resume(h.Client);
                    var beacon = Switch(index);
                    Assert.AreEqual(7468U, (uint)beacon.EntityClassId);
                    Use(h, map, beacon, 3);
                    Assert.AreEqual(55U, (uint)beacon.StateId);
                    Assert.IsFalse(h.Client.Player.Missions[1467].Completeable);
                    Use(h, map, beacon, 1);
                    Assert.IsTrue(h.Client.Player.Missions[1467].Completeable);
                    Assert.AreEqual(56U, (uint)beacon.StateId);
                    Assert.AreEqual(owner, site.Owner);
                    if (owner == ControlPoints.Bane)
                        Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1467));
                }
                h.Manager.Scenes.Detach(h.Client, map);
                W.Reload(h);
                h.Manager.Scenes.Resume(h.Client);
                Assert.AreEqual(56U, (uint)Switch(index).StateId);
                var other = Switch(index % 4 + 1);
                Use(h, map, other, 1);
                Assert.AreEqual(55U, (uint)other.StateId);
                var choice = index - 1;
                var weapon = new uint[] { 11964, 12064, 12004, 48374 }[choice];
                var before = W.Held(h, weapon);
                FailedTurnInPaysNothing(h, tick, 1467, choice);
                Assert.AreEqual(before, W.Held(h, weapon));
                W.CompleteAndCheckReward(h, tick, 1467, choice, 140000, 7050);
                Assert.AreEqual(before + 1, W.Held(h, weapon));
            }
            finally
            {
                points.Load(new List<ControlPointEntry>(), new List<ControlPointLinkEntry>(), null);
                points.Config = config;
            }
        }

        [TestMethod]
        public void TwoOwnersHaveIndependentBeacons()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var tick = Npc(map, 820023);
            Accept(h, tick, 1467);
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
                other.SetWorldPosition(tick.Position, 0);
                CellManager.Instance.AddToWorld(other);
                Assert.IsTrue(h.Manager.AcceptOfferedMission(other, tick.EntityId, 1467));
                h.Manager.Scenes.Resume(other);
                DynamicObject First(uint owner) => map.DynamicObjects.Single(o => o.IsInWorld &&
                    o.SceneMissionId == 1467 && o.SceneOwnerCharacterId == owner && o.SceneActorRole == "beacon-1");
                var own = First(h.Client.Player.Id);
                var theirs = First(other.Player.Id);
                Assert.AreNotEqual(own.EntityId, theirs.EntityId);
                Use(h, map, theirs, 1);
                Assert.IsFalse(h.Client.Player.Missions[1467].Completeable);
                Use(h, map, own, 1);
                Assert.IsTrue(h.Client.Player.Missions[1467].Completeable);
                Assert.IsFalse(other.Player.Missions[1467].Completeable);
                Assert.AreEqual(55U, (uint)theirs.StateId);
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
