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

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentInfernoTests
    {
        [TestMethod]
        public void RichardsonDispatchesToTheSquadCopyAndKaylePaysOnce()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            void CheckMarker(uint mapId, uint indicator)
            {
                var info = h.Manager.BuildStatusSnapshot(h.Client.Player)[1528];
                var marker = info.ObjectivesList.SelectMany(o => o.IndicatorList).Single();
                Assert.AreEqual(mapId, marker.MapContextId);
                Assert.AreEqual(indicator, marker.IndicatorId);
            }

            var richardson = Npc(outside, 820033);
            Accept(h, richardson, 1528);
            CheckMarker(2047, 1000000001);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1528));
            Accept(h, richardson, 1528);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, richardson.EntityId, 1528, 2, 1));
            var door = new Vector3(26.9251f, 444.5034f, -317.1158f);
            var previous = richardson.Position;
            for (int step = 1; step <= 20; step++)
            {
                var point = Vector3.Lerp(richardson.Position, door, step / 20f);
                h.MoveTo(point);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, previous, point);
                previous = point;
            }
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1528, 1));

            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            Assert.IsTrue(copy.IsSquadInstance);
            // The harness omits ManifestationManager.MissionArrival after MapLoaded.
            Assert.IsTrue(h.Client.MissionAreaService.RecordArrival(h.Client));
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1528, 1));
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1528, 2));
            W.Reload(h);
            CheckMarker(2163, 1000000002);
            var kayle = Npc(copy, 820036);
            Assert.IsFalse(h.Client.Player.Missions[1528].Completeable);
            Talk(h, kayle, 1528, 2);
            Assert.IsTrue(h.Client.Player.Missions[1528].Completeable);
            FailedTurnInPaysNothing(h, kayle, 1528, null);
            W.CompleteAndCheckReward(h, kayle, 1528, null, 75000, 4800);
            Assert.AreEqual(2U, W.Held(h, 45068));
            Assert.AreEqual(2U, W.Held(h, 118909));
            Assert.AreEqual(4U, W.Held(h, 111050));
            Assert.AreEqual(4U, W.Held(h, 111040));
        }

        [TestMethod]
        public void BothMembersCrossInfernoDoorsWithoutBouncingOnArrival()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            var template = PlateauInstanceMaps.LoadMap(h, 2163);
            var links = h.World.MapLinkEntries.AsNoTracking().Where(l => l.Id == 107 || l.Id == 129)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            Assert.AreEqual(2047U, links[107].MapContextId);
            Assert.AreEqual(2163U, links[129].MapContextId);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);

            var leader = h.Client;
            var member = h.Context.CreateAdditionalClient(81234, manager: h.Manager);
            var outsider = h.Context.CreateAdditionalClient(81235, manager: h.Manager);
            var ids = new HashSet<uint> { leader.Player.Id, member.Player.Id };
            h.Maps.SquadFor = client => ids.Contains(client.Player.Id)
                ? new MapChannelManager.SquadMembership(leader.Player.Id, ids)
                : new MapChannelManager.SquadMembership(client.Player.Id, null);
            CellManager.Instance.RemoveFromWorld(member);
            member.Player.MapChannel.ClientList.Remove(member);
            member.Player.MapChannel = member.Player.RuntimeMapChannel = outside;
            member.Player.MapContextId = 2047;
            outside.ClientList.Add(member);
            member.SetWorldPosition(leader.Player.Position, 0);
            CellManager.Instance.AddToWorld(member);

            void Cross(Client client, uint id, uint reverse, Vector3 approach)
            {
                var source = client.Player.MapChannel;
                var link = links[id];
                Assert.AreEqual(source.MapInfo.MapContextId, link.MapContextId);
                Assert.AreEqual(links[reverse].MapContextId, link.DestMapContextId);
                Assert.IsTrue(link.Enabled);
                Assert.AreEqual(6f, link.Radius);
                Assert.IsFalse(MapLinkManager.Contains(link, approach));
                void Step(Vector3 position)
                {
                    client.SetWorldPosition(position, 0);
                    CellManager.Instance.UpdateVisibility(client);
                    MapLinkManager.Instance.Worker(source);
                }

                Step(approach);
                Assert.IsFalse(client.Player.InsideMapLinks.Contains(id));
                Assert.IsNull(client.PendingTransfer);
                // Walk across the boundary in steps no longer than one metre.
                int steps = (int)Math.Ceiling(Vector3.Distance(approach, link.Position));
                for (int i = 1; i <= steps; i++)
                {
                    var position = Vector3.Lerp(approach, link.Position, (float)i / steps);
                    Step(position);
                    if (Vector2.Distance(new Vector2(position.X, position.Z),
                        new Vector2(link.Position.X, link.Position.Z)) <= 6)
                        break;
                    Assert.IsNull(client.PendingTransfer, $"early transfer through {id}");
                }
                Assert.IsNotNull(client.PendingTransfer, $"trigger {id}");
                h.Maps.MapLoaded(client);
                MissionTestContext.Drain(client);
                var destination = client.Player.MapChannel;
                Assert.AreEqual(links[reverse].MapContextId, destination.MapInfo.MapContextId);
                Assert.IsTrue(MapLinkManager.Contains(links[reverse], client.Player.Position));
                Assert.IsTrue(client.Player.InsideMapLinks.Contains(reverse), $"arrival at {reverse}");
                MapLinkManager.Instance.Worker(destination);
                Assert.IsNull(client.PendingTransfer);
            }

            var road = new Vector3(26.9251f, 443.13852f, -299.1158f);
            var hall = new Vector3(188.1737f, 32.692436f, 43.9795f);
            Cross(leader, 107, 129, road);
            var copy = leader.Player.MapChannel;
            Assert.IsTrue(copy.IsSquadInstance);
            Assert.AreNotSame(template, copy);
            Assert.IsNull(h.Maps.SquadInstanceFor(outsider, 2163, create: false));
            var otherCopy = h.Maps.SquadInstanceFor(outsider, 2163, create: true);
            Assert.IsNotNull(otherCopy);
            Assert.AreNotSame(copy, otherCopy);
            Cross(member, 107, 129, road);
            Assert.AreSame(copy, member.Player.MapChannel);
            Cross(member, 129, 107, hall);
            Assert.AreSame(outside, member.Player.MapChannel);
            Assert.AreSame(copy, leader.Player.MapChannel);
            Cross(member, 107, 129, road);
            Assert.AreSame(copy, member.Player.MapChannel);
            Cross(leader, 129, 107, hall);
            Assert.AreSame(copy, member.Player.MapChannel);
            Cross(member, 129, 107, hall);
            Assert.AreSame(outside, member.Player.MapChannel);
            Assert.AreSame(outside, leader.Player.MapChannel);
        }
    }
}
