using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Structures.World;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentGrottoTests
    {
        [TestMethod]
        public void SquadCanReviveAtTheEntranceLeaveAndRejoin()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            var grotto = PlateauInstanceMaps.LoadMap(h, 1823);
            // The harness initializes teleporters before loading either of these maps.
            var row = h.World.TeleporterEntries.AsNoTracking().Single(r => r.MapContextId == 1823 && r.Id == 595);
            var hospital = new DynamicObject
            {
                MapContextId = row.MapContextId, Comment = row.Description,
                Position = new Vector3((float)row.PosX, (float)row.PosY, (float)row.PosZ),
                ObjectData = new WaypointInfo(row.Id, false, (WaypointType)row.Type)
            };
            grotto.Teleporters.Add(row.Id, hospital);
            h.Objects.Teleporters.Add(row.Id, hospital);
            Hospitals.Reset();
            Assert.AreEqual(595U, Hospitals.OnMap(1823).Single().TeleporterId);
            var links = h.World.MapLinkEntries.AsNoTracking().Where(l => l.Id == 820103 || l.Id == 820104)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);
            var leader = h.Client;
            var member = h.Context.CreateAdditionalClient(81237, manager: h.Manager);
            var ids = new HashSet<uint> { leader.Player.Id, member.Player.Id };
            h.Maps.SquadFor = _ => new MapChannelManager.SquadMembership(leader.Player.Id, ids);
            DescentRefugeTests.PlaceMember(member, outside, leader.Player.Position);
            var mouth = new Vector3(-570.35f, 629.95f, 718.4f);
            var entrance = new Vector3(438, 234.95f, -168);

            void Cross(Client client, bool entering)
            {
                var start = entering ? mouth : entrance;
                var direction = entering ? Vector3.UnitX : -Vector3.UnitX;
                for (int i = 7; i >= 4; i--)
                {
                    Assert.IsNull(client.PendingTransfer);
                    client.SetWorldPosition(start + direction * i, 0);
                    CellManager.Instance.UpdateVisibility(client);
                    MapLinkManager.Instance.Worker(client.Player.MapChannel);
                }
                Assert.IsNotNull(client.PendingTransfer);
                h.Maps.MapLoaded(client);
                MissionTestContext.Drain(client);
                Assert.AreEqual(entering ? 1823U : 2047U, client.Player.MapContextId);
                Assert.AreEqual(entering ? entrance : mouth, client.Player.Position);
                MapLinkManager.Instance.Worker(client.Player.MapChannel);
                Assert.IsNull(client.PendingTransfer);
            }

            Cross(leader, true);
            var copy = leader.Player.MapChannel;
            Assert.IsTrue(copy.IsSquadInstance);
            Cross(member, true);
            Assert.AreSame(copy, member.Player.MapChannel);
            h.MoveTo(new Vector3(355, 212.93f, -134));
            MapLinkManager.Instance.Worker(copy);
            Assert.IsFalse(leader.Player.InsideMapLinks.Contains(820104U));
            leader.Player.Attributes[Attributes.Health].Current = 0;
            PlayerDeath.AtZero(copy, leader.Player, null);
            Assert.AreEqual(CharacterState.Dead, leader.Player.State);
            var offered = PlayerDeath.GraveyardsFor(copy, leader.Player).Single();
            Assert.AreEqual(entrance, offered.Position);
            var previous = InstanceEntrances.MapLinks;
            try
            {
                InstanceEntrances.MapLinks = h.Maps.MapLinks;
                PlayerDeath.ReviveMe(leader, (int)offered.Id);
            }
            finally
            {
                InstanceEntrances.MapLinks = previous;
            }
            Assert.AreNotEqual(CharacterState.Dead, leader.Player.State);
            Assert.AreEqual(entrance, leader.Player.Position);
            Assert.AreSame(copy, leader.Player.MapChannel);
            MapLinkManager.Instance.Worker(copy);
            Assert.IsNull(leader.PendingTransfer);
            Cross(leader, false);
            Assert.AreSame(outside, leader.Player.MapChannel);
            Cross(leader, true);
            Assert.AreSame(copy, leader.Player.MapChannel);
            Cross(member, false);
            Cross(leader, false);
        }
    }
}
