using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.ClientData;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Structures.World;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using F = Rasa.Test.Missions.Marshes.MarshesClientFloorTests;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentMalRoutesTests
    {
        [TestMethod]
        public void LowerResonatorDetourClearsBothSoldierCirclesOnTheWayInAndOut()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var waypoint = h.World.TeleporterEntries.AsNoTracking().Single(t => t.Id == 303);
            var start = new Vector3((float)waypoint.PosX, (float)waypoint.PosY, (float)waypoint.PosZ);
            var bend = new Vector3(340, 331.40222f, 60);
            var approach = new Vector3(450, 329.34613f, 60);
            var ridge = new Vector3(510, 356.483f, 130);
            var pools = map.SpawnPools.Where(p => p.DbId is 531148 or 531154).ToArray();
            Assert.HasCount(2, pools);
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", "adv_foreas_valverde_descent"), meshes, 1);

            // Run proximity checks on the client floor samples themselves. A separate
            // walk through the navmesh corners can board a pad at a different height.
            var (walk, ride) = LoadPassages(h, map, 936, 941, FloorTrack);
            IReadOnlyList<Vector3> FloorTrack(IReadOnlyList<Vector3> corners, Vector3 to)
            {
                var track = new List<Vector3>();
                var error = AshenFixBTests.ClientFloorLine(geometry, corners, to, track: track);
                Assert.IsNull(error, $"{corners[0]} to {to}: {error}");
                Assert.IsTrue(track.Count > 0);
                // Wander is bounded in X/Z. This check covers the normal circles, not
                // outlying fallback spawns, pursuit or a contested control point.
                foreach (var pool in pools)
                {
                    var centre = SpawnPoolManager.SpreadCentre(map, pool);
                    var gap = track.Min(p => Vector2.Distance(new(p.X, p.Z), new(centre.X, centre.Z))) - pool.Radius;
                    Assert.IsTrue(gap >= AshenSpawnReach.Clearance, $"{pool.DbId} clearance {gap} m");
                }
                return track;
            }

            h.MoveTo(start);
            walk(bend);
            walk(approach);
            walk(ridge);
            ride(936, 937);
            walk(Vector3.Lerp(map.Teleporters[937].Position, map.Teleporters[938].Position, 0.5f));
            ride(937, 936);
            walk(ridge);
            walk(approach);
            walk(bend);
            walk(start);
            Assert.IsLessThan(1f, Vector3.Distance(start, h.Client.Player.Position));
            Assert.IsNull(h.Client.PendingTransfer);
        }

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
            WildernessRuntimeTestHarness h, MapChannel map, uint first, uint last,
            Func<IReadOnlyList<Vector3>, Vector3, IReadOnlyList<Vector3>> floorTrack = null)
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
                var corners = floorTrack == null ? path.Append(to) : floorTrack(path.Prepend(start).ToList(), to);
                foreach (var corner in corners)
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
                var boarding = h.Client.Player.Position;
                now += DynamicObjectManager.PassageHoldMs - 1;
                objects.PassagesWorker(map);
                Assert.IsTrue(h.Client.PendingTransfer.IsHeld);
                Assert.AreEqual(boarding, h.Client.Player.Position);
                now++;
                objects.PassagesWorker(map);
                objects.TeleportAcknowledge(h.Client);
                Assert.IsNull(h.Client.PendingTransfer);
                Assert.AreSame(map, h.Client.Player.MapChannel);
                Assert.AreEqual(destination.Position + Vector3.UnitY, h.Client.Player.Position, $"arrival on {to}");
                objects.DynamicObjectProximityWorker(map, destination, 0);
                Assert.IsNull(h.Client.PendingTransfer, "no immediate return");
            }
        }
    }
}
