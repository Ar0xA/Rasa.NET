using Rasa.Test.Missions.Ashen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Packets.MapChannel.Client;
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
    public class DescentSidesTests
    {
        internal static Vector3[][] MawApproaches() =>
        [
            // Gangus wormhole to Sherk, or to the waypoint for the Welling branch.
            [
                new(-613.375f, 199.8f, -1090.2188f), new(-593.2f, 201.2f, -1074.8f), new(-573.6f, 200.2f, -1064.8f),
                new(-570.4f, 199.8f, -1049.2f), new(-554.4f, 199.8f, -1035.2f), new(-554.4f, 199.8f, -1034),
                new(-561.6f, 199.8f, -1018), new(-565.2f, 200, -1011.2f), new(-577.1f, 201, -1009.3f)
            ],
            [
                new(-613.375f, 199.8f, -1090.2188f), new(-593.2f, 201.2f, -1074.8f), new(-573.6f, 200.2f, -1064.8f),
                new(-570.4f, 199.8f, -1049.2f), new(-554.4f, 199.8f, -1035.2f), new(-540.9922f, 199.94f, -978.89844f)
            ],
            // Gangus waypoint to Sherk and Moroyo waypoint to Welling.
            [
                new(-540.9922f, 199.8f, -978.89844f), new(-552.8f, 199.8f, -992.4f),
                new(-564.8f, 200, -1007.6f), new(-577.1f, 201, -1009.3f)
            ],
            [
                new(-1158.168f, 239.06f, -730.1172f), new(-1130.4f, 239.2f, -696),
                new(-1129.6f, 239.2f, -694.4f), new(-1124.4f, 237.094f, -671.4f)
            ]
        ];

        private static MapChannel TakeGangusWormhole(WildernessRuntimeTestHarness h)
        {
            var descent = h.Client.Player.MapChannel;
            Assert.AreEqual(2047U, descent.MapInfo.MapContextId);
            var maw = PlateauInstanceMaps.LoadMap(h, 2051);
            // These maps loaded after the harness initialized its teleporters.
            foreach (var (map, id) in new[] { (descent, 406U), (maw, 346U) })
            {
                var row = h.World.TeleporterEntries.Single(t => t.Id == id && t.MapContextId == map.MapInfo.MapContextId);
                Assert.AreEqual((byte)WaypointType.Wormhole, row.Type);
                var pad = new DynamicObject
                {
                    Position = row.Position, Rotation = row.Rotation, MapContextId = row.MapContextId,
                    DynamicObjectType = DynamicObjectType.Wormhole,
                    ObjectData = new WaypointInfo(id, false, WaypointType.Wormhole)
                };
                map.Teleporters.Add(id, pad);
                h.Objects.Teleporters.Add(id, pad);
            }
            h.Objects.Wormholes.Load(h.World.WormholeLockEntries.AsNoTracking().ToArray());
            h.MoveTo(descent.Teleporters[406].Position);
            h.Objects.SelectWaypoint(h.Client, new SelectWaypointPacket { MapInstanceId = 2051, WaypointId = 346 });
            Assert.IsNotNull(h.Client.PendingTransfer);
            Assert.AreEqual(maw.Teleporters[346].Position + Vector3.UnitY, h.Client.PendingTransfer.DestinationPosition);
            h.Maps.MapLoaded(h.Client);
            h.Drain();
            Assert.AreSame(maw, h.Client.Player.MapChannel);
            h.Objects.DynamicObjectWorker(maw, 0);
            h.Drain();
            return maw;
        }

        [TestMethod]
        [DoNotParallelize]
        public void GangusWormholeHasWalksToSherkAndToTheWaypointForWelling()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var maw = PlateauInstanceMaps.LoadMap(h, 2051);
            var network = new Wormholes();
            network.Load(h.World.WormholeLockEntries.AsNoTracking().ToArray());
            Assert.IsTrue(network.IsOpen(h.Client.Player, 406, 346));
            Assert.IsTrue(h.World.TeleporterEntries.Any(t => t.Id == 406 && t.MapContextId == 2047 && t.Type == (byte)WaypointType.Wormhole));

            var paths = MawApproaches();
            var hole = Pad(346, WaypointType.Wormhole);
            var gangus = Pad(213, WaypointType.Waypoint);
            var moroyo = Pad(252, WaypointType.Waypoint);
            var sherk = Npc(maw, 510142).Position;
            var welling = Npc(maw, 510144).Position;
            (Vector3 Start, Vector3 End)[] endpoints = { (hole, sherk), (hole, gangus), (gangus, sherk), (moroyo, welling) };
            for (var i = 0; i < endpoints.Length; i++)
            {
                Assert.IsLessThan(1f, Vector3.Distance(endpoints[i].Start, paths[i][0]));
                Assert.IsLessThan(1f, Vector3.Distance(endpoints[i].End, paths[i][^1]));
            }
            DescentWalk.CheckBothWays(maw, paths);

            Vector3 Pad(uint id, WaypointType type) => h.World.TeleporterEntries
                .Single(t => t.Id == id && t.MapContextId == 2051 && t.Type == (byte)type).Position;
        }

        [TestMethod]
        [DataRow(1U, 510142U, 510144U)]
        [DataRow(2U, 510144U, 510142U)]
        public void OnlyOneOfficerReceivesTheData(uint step, uint chosen, uint other)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var giver = Npc(PlateauInstanceMaps.ThroughTheDoor(h, 2156), 820044);
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, giver, 1554));
            AshenRuntime.SeedCompleted(h, 1552);
            Accept(h, giver, 1554);
            Assert.AreEqual(1U, W.Held(h, 117042));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1554));
            Assert.AreEqual(0U, W.Held(h, 117042));
            Accept(h, giver, 1554);
            PlateauInstanceMaps.ThroughTheDoor(h, 2047);
            var maw = TakeGangusWormhole(h);
            W.Reload(h);
            var officer = Npc(maw, chosen);
            var alternate = Npc(maw, other);
            Assert.AreEqual(1U, W.Held(h, 117042));
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1554, null, null));
            h.MoveTo(officer.Position);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, officer.EntityId, 1554, 3 - step, 1));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, officer.EntityId, 1554, step, 2));
            Talk(h, officer, 1554, step);
            W.Reload(h);
            Assert.AreEqual(0U, W.Held(h, 117042));
            Assert.AreEqual(step, AshenFormalComplaintsTests.Flag(h, 1554001));
            h.MoveTo(alternate.Position);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, alternate.EntityId, 1554, 3 - step, 1));
            var before = h.Context.ReadRewardTotals();
            h.Context.BeforeSave = _ => throw new DbUpdateException("Injected reward failure.");
            try
            {
                Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1554, null, null));
            }
            finally
            {
                h.Context.BeforeSave = null;
            }
            Assert.AreEqual(before, h.Context.ReadRewardTotals());
            Assert.IsTrue(h.Manager.TryCompleteRadioMission(h.Client, 1554, null, null));
            W.Reload(h);
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1554, null, null));
            var after = h.Context.ReadRewardTotals();
            Assert.AreEqual(before.Experience + 75000, after.Experience);
            Assert.AreEqual(before.Credits + 4800, after.Credits);
            Assert.AreEqual(3U, W.Held(h, 45448));
            Assert.AreEqual(1U, W.Held(h, 111234));
            Assert.AreEqual(3U, W.Held(h, 111050));
            Assert.AreEqual(3U, W.Held(h, 45067));
        }
    }
}
