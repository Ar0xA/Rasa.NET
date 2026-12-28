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
using Rasa.Packets.ClientMethod.Server;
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
            WithPit(h, outside, (points, links) =>
            {
                points.SetOwner(points.ById(38), ControlPoints.Bane, null);
                h.Drain();
                ReplayJump(h, outside, delayedCheck: true);
                Assert.IsNull(h.Client.PendingTransfer);
                Assert.AreEqual(1, h.Drain().OfType<DisplaySystemMessagePacket>()
                    .Count(p => p.MsgId == PlayerMessage.PmMissionAccessDenied));
                Assert.AreEqual(links[820102].DestPosition, h.Client.Player.Position);
                Assert.IsFalse(h.Client.Player.Fall.Descending);
                Assert.AreEqual(2047U, Marker());
                points.SetOwner(points.ById(38), ControlPoints.Afs, null);
                ReplayJump(h, outside, delayedCheck: false);
                Assert.IsNotNull(h.Client.PendingTransfer);
                h.Maps.MapLoaded(h.Client);
                h.Drain();
                Assert.AreEqual(links[820101].DestPosition, h.Client.Player.Position);
                Assert.IsFalse(h.Client.Player.Fall.Descending);
                MapLinkManager.Instance.Worker(h.Client.Player.MapChannel);
                Assert.IsNull(h.Client.PendingTransfer);
            });
            var copy = h.Client.Player.MapChannel;
            Assert.IsTrue(copy.IsSquadInstance);
            h.Objects.DynamicObjectWorker(copy, 0);
            h.Drain();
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

        // Two assisted jumps west from the marker. Map triggers run once per second.
        // On the denied run the client was already below the centre before recovery.
        private static void ReplayJump(WildernessRuntimeTestHarness h, MapChannel outside, bool delayedCheck)
        {
            (int Ms, Vector3 At)[] trace = delayedCheck ?
            [
                (0, new(254, 146.297f, 225)),
                (394, new(252.054f, 146.288f, 224.879f)),
                (705, new(250.075f, 146.288f, 224.756f)),
                (952, new(248.447f, 146.149f, 224.655f)),
                (1209, new(246.799f, 147.048f, 224.552f)),
                (1470, new(245.151f, 147.865f, 224.450f)),
                (1718, new(243.464f, 148.046f, 224.345f)),
                (1998, new(241.687f, 147.514f, 224.234f)),
                (2273, new(240.389f, 146.284f, 224.153f)),
                (2540, new(240.389f, 144.306f, 224.153f)),
                (2811, new(240.389f, 141.678f, 224.153f)),
                (3124, new(240.389f, 137.510f, 224.153f)),
                (3394, new(240.389f, 133.240f, 224.153f)),
                (3695, new(240.389f, 127.620f, 224.153f)),
            ] :
            [
                (0, new(254, 146.297f, 225)),
                (229, new(253.170f, 146.288f, 224.948f)),
                (463, new(251.548f, 146.288f, 224.847f)),
                (770, new(249.569f, 146.288f, 224.724f)),
                (1043, new(247.869f, 145.897f, 224.619f)),
                (1317, new(246.066f, 147.266f, 224.506f)),
                (1610, new(244.237f, 147.879f, 224.393f)),
                (1874, new(242.466f, 147.733f, 224.283f)),
                (2152, new(240.624f, 146.802f, 224.168f)),
                (2465, new(240.137f, 144.939f, 224.138f)),
                (2764, new(240.137f, 142.204f, 224.138f)),
                (3017, new(240.137f, 139.068f, 224.138f)),
            ];
            var client = h.Client;
            h.MoveTo(trace[0].At);
            var start = Environment.TickCount64;
            var nextPoll = trace[^1].Ms % 1000;
            for (var i = 0; i < trace.Length; i++)
            {
                var (ms, at) = trace[i];
                Assert.IsNull(client.PendingTransfer);
                var from = client.Player.Position;
                client.Player.Position = at;
                CellManager.Instance.UpdateVisibility(client);
                Assert.IsNull(FallDamage.OnMove(client, from, at, start + ms));
                // Poll the last position available at each tick.
                if (i == trace.Length - 1 || trace[i + 1].Ms > nextPoll)
                {
                    MapLinkManager.Instance.Worker(outside);
                    nextPoll += 1000;
                }
                if (ms < trace[^1].Ms)
                    Assert.AreEqual(at, client.Player.Position);
            }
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
            var leader = h.Client;
            var member = h.Context.CreateAdditionalClient(81234, manager: h.Manager);
            var ids = new HashSet<uint> { leader.Player.Id, member.Player.Id };
            h.Maps.SquadFor = _ => new MapChannelManager.SquadMembership(leader.Player.Id, ids);
            PlaceMember(member, outside, leader.Player.Position);
            WithPit(h, outside, (points, links) =>
            {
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
            });
        }

        private static void WithPit(WildernessRuntimeTestHarness h, MapChannel outside,
            Action<ControlPoints, Dictionary<uint, MapLink>> check)
        {
            var links = h.World.MapLinkEntries.AsNoTracking().Where(l => l.Id == 820101 || l.Id == 820102)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);
            var points = ControlPoints.Instance;
            var config = points.Config;
            try
            {
                points.Config = new ControlPointConfig();
                points.Load(h.World.ControlPointEntries.AsNoTracking().Where(p => p.Id >= 34 && p.Id <= 38).ToList(),
                    h.World.ControlPointLinkEntries.AsNoTracking().Where(p => p.ControlPointId >= 34 && p.ControlPointId <= 38).ToList(), null);
                points.Place(outside);
                check(points, links);
            }
            finally
            {
                points.Load(new List<ControlPointEntry>(), new List<ControlPointLinkEntry>(), null);
                points.Config = config;
            }
        }
    }
}
