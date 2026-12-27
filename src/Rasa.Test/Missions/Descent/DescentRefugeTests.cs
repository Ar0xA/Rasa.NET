using Rasa.Test.Missions.Ashen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using Rasa.Structures.World;
using Rasa.Config;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentRefugeTests
    {
        [TestMethod]
        [DataRow(1553U, 510155U, 1471U, 2U)]
        [DataRow(1558U, 510156U, 1465U, 1U)]
        public void OnlyTheDeliveryRouteOpensItsHatchConversation(uint mission, uint contact, uint prior, uint path)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var giver = Npc(outside, contact);
            bool Offered() => PlateauRetreadCampTests.Offers(h, giver, mission);
            Assert.IsFalse(Offered());
            AshenRuntime.SeedCompleted(h, prior);
            AshenFormalComplaintsTests.SeedFlag(h, 1464001, 3 - path);
            Assert.IsFalse(Offered());
            AshenFormalComplaintsTests.SeedFlag(h, 1464001, path);
            Assert.IsTrue(Offered());
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, giver, mission == 1553 ? 1558U : 1553U));
            Accept(h, giver, mission);
            uint Marker() => h.Manager.BuildStatusSnapshot(h.Client.Player)[mission].ObjectivesList
                .SelectMany(o => o.IndicatorList).Single().MapContextId;
            Assert.AreEqual(2047U, Marker());
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, mission));
            Accept(h, giver, mission);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, giver.EntityId, mission, 1, 1));
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2156);
            W.Reload(h);
            Assert.AreEqual(2156U, Marker());
            var hatch = Npc(copy, 820043);
            h.MoveTo(hatch.Position);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, hatch.EntityId, mission, 1, 2));
            Talk(h, hatch, mission, 1);
            FailedTurnInPaysNothing(h, hatch, mission, null);
            W.CompleteAndCheckReward(h, hatch, mission, null, 75000, 4700);
            Assert.AreEqual(2U, W.Held(h, 111234));
            Assert.AreEqual(2U, W.Held(h, 118900));
            Assert.AreEqual(4U, W.Held(h, 111050));
            Assert.AreEqual(4U, W.Held(h, 111040));
        }

        internal static void PlaceMember(Client member, MapChannel outside, Vector3 position)
        {
            CellManager.Instance.RemoveFromWorld(member);
            member.Player.MapChannel.ClientList.Remove(member);
            member.Player.MapChannel = member.Player.RuntimeMapChannel = outside;
            member.Player.MapContextId = 2047;
            outside.ClientList.Add(member);
            member.SetWorldPosition(position, 0);
            CellManager.Instance.AddToWorld(member);
        }

        [TestMethod]
        public void FourNamedPointsProtectTheJumpButNeverPreventExit()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var links = h.World.MapLinkEntries.AsNoTracking().Where(l => l.Id == 820101 || l.Id == 820102)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);
            var leader = h.Client;
            var member = h.Context.CreateAdditionalClient(81234, manager: h.Manager);
            var ids = new HashSet<uint> { leader.Player.Id, member.Player.Id };
            h.Maps.SquadFor = _ => new MapChannelManager.SquadMembership(leader.Player.Id, ids);
            PlaceMember(member, outside, leader.Player.Position);
            var points = ControlPoints.Instance;
            var config = points.Config;
            try
            {
                points.Config = new ControlPointConfig();
                points.Load(h.World.ControlPointEntries.AsNoTracking().Where(p => p.Id >= 34 && p.Id <= 38).ToList(),
                    h.World.ControlPointLinkEntries.AsNoTracking().Where(p => p.ControlPointId >= 34 && p.ControlPointId <= 38).ToList(), null);
                points.Place(outside);
                void Step(Client c, Vector3 at)
                {
                    c.SetWorldPosition(at, 0);
                    CellManager.Instance.UpdateVisibility(c);
                    MapLinkManager.Instance.Worker(c.Player.MapChannel);
                }
                void Jump(Client c, bool open)
                {
                    for (int x = 254; x >= 245; x--)
                    {
                        Step(c, new Vector3(x, 146, 225));
                        Assert.IsNull(c.PendingTransfer);
                    }
                    for (int y = 145; y > 142; y--)
                    {
                        Step(c, new Vector3(245, y, 225));
                        Assert.IsNull(c.PendingTransfer);
                    }
                    Step(c, new Vector3(245, 142, 225));
                    if (!open)
                    {
                        Assert.IsNull(c.PendingTransfer);
                        Assert.AreEqual(links[820102].DestPosition, c.Player.Position);
                        return;
                    }
                    Assert.IsNotNull(c.PendingTransfer);
                    h.Maps.MapLoaded(c);
                    MissionTestContext.Drain(c);
                    Assert.IsTrue(c.Player.MapChannel.IsSquadInstance);
                    Assert.AreEqual(2156U, c.Player.MapContextId);
                    MapLinkManager.Instance.Worker(c.Player.MapChannel);
                    Assert.IsNull(c.PendingTransfer);
                }
                for (uint missing = 35; missing <= 38; missing++)
                {
                    points.SetOwner(points.ById(missing), ControlPoints.Bane, null);
                    Jump(leader, false);
                    points.SetOwner(points.ById(missing), ControlPoints.Afs, null);
                }
                points.SetOwner(points.ById(34), ControlPoints.Bane, null);
                Jump(leader, true);
                var copy = leader.Player.MapChannel;
                Jump(member, true);
                Assert.AreSame(copy, member.Player.MapChannel);
                points.SetOwner(points.ById(38), ControlPoints.Bane, null);
                var exit = links[820102].Position;
                for (int i = 1; i <= 6; i++)
                    Step(leader, exit + Vector3.UnitZ * i);
                Step(leader, exit + Vector3.UnitZ * 5);
                Step(leader, exit + Vector3.UnitZ * 4);
                Assert.IsNotNull(leader.PendingTransfer);
                h.Maps.MapLoaded(leader);
                MissionTestContext.Drain(leader);
                Assert.AreSame(outside, leader.Player.MapChannel);
                Jump(leader, false);
                points.SetOwner(points.ById(38), ControlPoints.Afs, null);
                Jump(leader, true);
                Assert.AreSame(copy, leader.Player.MapChannel);
            }
            finally
            {
                points.Load(new List<ControlPointEntry>(), new List<ControlPointLinkEntry>(), null);
                points.Config = config;
            }
        }
    }
}
