using System;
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
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentMalRoutesTests
    {
        [TestMethod]
        public void BothRoomsHaveReturnPassagesOnTheSameMap()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var (Walk, Ride) = LoadPassages(h, map, 936, 941);
            var fortuna = Npc(map, 510156).Position;
            var merrick = Npc(map, 510155).Position;
            Assert.IsLessThan(1f, Vector3.Distance(new(545, 417.6f, 164), fortuna));
            Assert.IsLessThan(1f, Vector3.Distance(new(382, 387.6f, 277), merrick));
            h.MoveTo(new(224.54f, 332.08f, 119.73f));
            Ride(936, 937);
            Ride(938, 939);
            Walk(fortuna);
            Ride(940, 941);
            Walk(merrick);
            Ride(941, 940);
            Ride(939, 938);
            Ride(937, 936);
        }

        [TestMethod]
        public void HatchToSanctuaryAndBackStaysInTheSameRefugeCopy()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2156);
            Assert.IsTrue(copy.IsSquadInstance);
            var (Walk, Ride) = LoadPassages(h, copy, 942, 943);
            var hatch = Npc(copy, 820043).Position;
            var sanctuary = Npc(copy, 500242).Position;
            h.MoveTo(hatch);
            Ride(942, 943);
            Walk(sanctuary);
            Ride(943, 942);
            Walk(hatch);
            Assert.IsNull(h.Client.PendingTransfer);
            Assert.AreSame(copy, h.Client.Player.MapChannel);
        }

        [TestMethod]
        public void BothGrottoShaftsReachTheSameTunnelAndAllowRecoveryBeforeAcceptance()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            Assert.IsTrue(copy.IsSquadInstance);
            var (Walk, Ride) = LoadPassages(h, copy, 1000, 1003);
            var valley = new Vector3(140, 163.44f, -75);
            h.MoveTo(valley);
            Ride(1000, 1001);
            Ride(1003, 1002);
            Walk(valley);
            Ride(1002, 1003);
            Ride(1001, 1000);
            Walk(new Vector3(60, 159, -111));
            Assert.IsNull(h.Client.PendingTransfer);
            Assert.AreSame(copy, h.Client.Player.MapChannel);
            Assert.IsFalse(h.Client.Player.Missions.ContainsKey(1771));
            Assert.IsFalse(copy.StalkersReprogrammed);
        }

        internal static (Action<Vector3> Walk, Action<uint, uint> Ride) LoadPassages(
            WildernessRuntimeTestHarness h, MapChannel map, uint first, uint last)
        {
            var context = map.MapInfo.MapContextId;
            long now = 1000;
            var objects = new DynamicObjectManager(h, h.Maps, () => now, missionManager: h.Manager);
            foreach (var row in h.World.TeleporterEntries.AsNoTracking().Where(r => r.MapContextId == context && r.Type == 1 && r.Id >= first && r.Id <= last))
            {
                Assert.AreEqual(29648U, row.ClassId);
                var pad = new DynamicObject
                {
                    Position = new Vector3((float)row.PosX, (float)row.PosY, (float)row.PosZ),
                    Rotation = row.Rotation, MapContextId = row.MapContextId, RuntimeMapChannel = map,
                    EntityClassId = (EntityClasses)row.ClassId, Comment = row.Description,
                    ObjectData = new WaypointInfo(row.Id, false, WaypointType.LocalTeleporter),
                    DynamicObjectType = DynamicObjectType.LocalTeleporter
                };
                map.Teleporters.TryAdd(row.Id, pad);
                objects.Teleporters.TryAdd(row.Id, pad);
            }
            objects.InitLocalTeleporters();
            objects.DynamicObjectWorker(map, 0);
            return (at => Walk(at), Ride);

            void Walk(Vector3 to, bool boarding = false)
            {
                var start = map.NavMesh.Nearest(h.Client.Player.Position).Value;
                var path = map.NavMesh.FindPath(start, to, out var complete);
                Assert.IsTrue(complete, $"walk from {start} to {to}");
                foreach (var corner in path.Append(to))
                {
                    var steps = (int)System.Math.Ceiling(Vector3.Distance(start, corner));
                    for (int step = 1; step <= steps; step++)
                    {
                        h.MoveTo(Vector3.Lerp(start, corner, (float)step / steps));
                        foreach (var pad in objects.Teleporters.Values)
                            objects.DynamicObjectProximityWorker(map, pad, 0);
                        if (h.Client.PendingTransfer != null)
                        {
                            Assert.IsTrue(boarding, "unexpected passage on approach to a contact");
                            Assert.IsLessThan(2.1f, Vector3.Distance(to, h.Client.Player.Position));
                            return;
                        }
                    }
                    start = corner;
                }
            }

            void Ride(uint from, uint to)
            {
                var destination = map.Teleporters[to];
                Walk(map.Teleporters[from].Position, boarding: true);
                Assert.IsNotNull(h.Client.PendingTransfer, $"pad {from}");
                now += DynamicObjectManager.PassageHoldMs;
                objects.PassagesWorker(map);
                objects.TeleportAcknowledge(h.Client);
                Assert.IsNull(h.Client.PendingTransfer);
                Assert.AreSame(map, h.Client.Player.MapChannel);
                Assert.IsLessThan(1.1f, Vector3.Distance(destination.Position, h.Client.Player.Position), $"arrival on {to}");
                objects.DynamicObjectProximityWorker(map, destination, 0);
                Assert.IsNull(h.Client.PendingTransfer, "no immediate return");
            }
        }
    }
}
