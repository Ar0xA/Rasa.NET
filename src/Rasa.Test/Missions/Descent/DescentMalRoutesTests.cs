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
        internal static Vector3[] KathToFork() =>
        [
            new(-256.2f, 672.2f, -296.6f), new(-253.59996f, 672.2f, -297.99997f),
            new(-247.99997f, 671.2f, -299.99997f), new(-246.39996f, 670.60004f, -300.39996f),
            new(-245.99997f, 670.2f, -299.59998f), new(-245.99997f, 670.2f, -298.8f),
            new(-246.79996f, 670.2f, -291.99997f), new(-247.19997f, 670f, -290.8f),
            new(-267.19995f, 668.2f, -273.59998f), new(-282.8f, 668.2f, -267.99997f),
            new(-321.59998f, 655f, -213.20001f), new(-323.59998f, 653.2f, -211.20001f),
            new(-327.19998f, 651.2f, -209.20001f), new(-335.19998f, 648f, -205.20001f),
            new(-395.2f, 623.2f, -188.40001f), new(-414.8f, 613.8f, -172.4f),
            new(-418f, 611.60004f, -168.8f), new(-420f, 610.2f, -166.4f),
            new(-419.6f, 609f, -165.2f), new(-412.8f, 606.4f, -150.8f),
            new(-411.6f, 606.4f, -150.4f), new(-406.4f, 606.4f, -152.8f),
            new(-398.4f, 607.60004f, -161.2f), new(-390.8f, 606.8f, -168.8f),
            new(-386.8f, 606.8f, -170.8f), new(-380.8f, 607.2f, -171.2f),
            new(-373.59998f, 607.4f, -171.2f), new(-353.59998f, 607.4f, -170f),
            new(-300.8f, 600.8f, -163.2f), new(-299.59998f, 600.60004f, -163.2f),
            new(-268.4f, 596.8f, -167f), new(-254.8f, 587.86f, -161f),
            new(-278f, 579.465f, -125f), new(-306.8f, 518.8f, -10.000024f),
            new(-307.99997f, 515.60004f, -2.4000244f), new(-308.39996f, 514.2f, 2.3999767f),
            new(-308.39996f, 511.2f, 9.599976f), new(-306.8f, 489.80002f, 64.400055f),
            new(-305.99997f, 485f, 72.80005f), new(-277f, 452.3595f, 108f),
        ];

        internal static Vector3[] ForkToLowerRoad() =>
        [
            new(-221.20001f, 416.6f, 74.400055f), new(-132f, 371.16537f, -4f),
            new(8.399977f, 351.80002f, -50.399975f), new(101f, 353.86972f, -107f),
            new(182.40007f, 356f, -124.79993f), new(251.59998f, 344.4f, -145.6f),
            new(252.79997f, 343.4f, -145.2f), new(254.79997f, 342f, -144f),
            new(256.8f, 338.6f, -137.2f),
        ];

        [TestMethod]
        public void KathAndThe1471SoldiersHaveOverlandWalksToMalDysWithoutWaypointTravel()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var pad = h.World.TeleporterEntries.AsNoTracking().Single(t => t.Id == 936 && t.MapContextId == 2047);
            var soldiers = map.SpawnPools.Single(pool => pool.DbId == 820018);

            // The roads meet west of Mal Dys. Traverse the entire shared section
            // through Lower Resonator on foot, including the ridge near 936.
            var cato = KathToFork();
            Vector3[] lower =
            [
                .. ForkToLowerRoad(), new(261.19998f, 329.6f, -93.99992f),
                new(266.8f, 331.2f, 2.3999767f), new(266.8f, 331.2f, 7.5999756f),
                new(263.99997f, 330.6f, 13.999977f), new(233.59998f, 333f, 80.000046f),
                new(224.54297f, 332.23483f, 119.734375f), new(340f, 331.40222f, 60f),
                new(450f, 329.34613f, 60f), new(507.19998f, 351.80002f, 103.2f),
                new(507.59998f, 352.6f, 104f), new(510f, 356.483f, 130f),
                new(540.8f, 356.6f, 131.20007f), new(593.2f, 357.80002f, 71.20005f),
                new(597.6f, 358.80002f, 70.80005f), new(619.2f, 358.6f, 70.400055f),
                new(631.6f, 357.4f, 70.400055f), new(633.2f, 357.4f, 71.20005f),
                new(643.2f, 357.4f, 76.80005f), new(644.80005f, 357.4f, 78.000046f),
                new(647.2001f, 358f, 82.8f), new(646.00006f, 359f, 86.4f),
                new(636.8f, 362f, 88.8f), new(634f, 364f, 94f),
                new(634f, 365f, 96.8f), new(635.2f, 366.2f, 98.8f),
                new(647.3f, 366.72424f, 104f),
            ];
            Vector3[] hunt =
            [
                new(-227.20001f, 420.2f, 80.000046f), new(-267f, 449.47687f, 150f),
                new(-299.19998f, 470.4f, 233.60002f), new(-300.39996f, 471f, 239.59998f),
                new(-299.59998f, 469.4f, 250.79997f), new(-266.79996f, 468.4f, 351.6f),
                new(-265.59998f, 469.4f, 354f), new(-264.79996f, 470.2f, 357.6f),
                new(-240.79996f, 480.80002f, 398.00006f), new(-237.99997f, 481.2f, 402.00006f),
                new(-228.39996f, 480.2f, 415.60007f), new(-191.20001f, 481.80002f, 461.60004f),
                new(-188.80002f, 483f, 465.60004f), new(-186.00002f, 484.80002f, 472.00003f),
                new(-184.40001f, 485.2f, 476.00003f), new(-184.00002f, 485f, 476.80002f),
                new(-179f, 487.0505f, 506f), new(-91.59993f, 472.6f, 578.4f),
                new(-89.19992f, 472.6f, 582.4f), new(-85.99992f, 472.4f, 592.00006f),
                new(-84.399925f, 472.6f, 598.4f), new(-77.99992f, 471.4f, 638f),
                new(-74.79993f, 473.4f, 676.4001f), new(-74.79993f, 473.4f, 681.2001f),
                new(-76.79993f, 477.2f, 716f), new(-76.79993f, 479f, 728.4f),
                new(-74.79993f, 478.4f, 734f), new(-58.399975f, 473f, 774.39996f),
                new(-56.399975f, 473.4f, 776.8f), new(-8.800024f, 480.2f, 828.4f),
                new(9.599976f, 485f, 844.80005f), new(55.60005f, 494.6f, 863.6f),
                new(142.40007f, 479.4f, 895.2f), new(152.40007f, 475.80002f, 896f),
                new(177.20007f, 473.6f, 894.8f), new(186.80002f, 471f, 892.8f),
                new(224.80002f, 471.6f, 880.8f), new(252.39998f, 468.6f, 864.8f),
                new(259.19998f, 468f, 860.4f), new(368f, 470.6f, 747.19995f),
                new(426.00006f, 469.6f, 666.4001f), new(449f, 486.50836f, 595f),
                new(528f, 487.4f, 488.00003f), new(530.8f, 489.2f, 481.60004f),
                new(530.8f, 489.2f, 476.40002f), new(491.59998f, 470.4f, 342.8f),
                new(491.59998f, 470.4f, 340.8f), new(491.73f, 470.3334f, 332.67f),
            ];

            var fromKath = cato.Concat(lower).ToArray();
            var toSoldiers = lower.Reverse().Concat(hunt).ToArray();
            Assert.IsLessThan(1f, Vector3.Distance(Npc(map, 820017).Position, fromKath[0]));
            Assert.IsLessThan(.1f, Vector3.Distance(pad.Position, fromKath[^1]));
            Assert.IsLessThan(1f, Vector3.Distance(SpawnPoolManager.SpreadCentre(map, soldiers), toSoldiers[^1]));

            var bend = SouthernBend();
            // Under Bane control the road via 303 passes within mortar detection range.
            // Keep a second approach between the two lines of emplacements.
            Vector3[] crossing =
            [
                new(260.92014f, 329.56165f, -96.747604f), new(276, 329.47476f, -25),
                new(276, 330, 15), new(285, 334.94547f, 55), new(340, 330, 65),
                new(355, 329.03058f, 67), new(439.5774f, 329.43347f, 60)
            ];
            var tracks = DescentWalk.CheckLegs(map, [
                fromKath, fromKath.Reverse().ToArray(), toSoldiers, toSoldiers.Reverse().ToArray(),
                bend, bend.Reverse().ToArray(), crossing, crossing.Reverse().ToArray()
            ]);
            CheckDetour(map, tracks[0], tracks[4]);
            CheckDetour(map, tracks[1], tracks[5]);
            var outward = CheckDetour(map, tracks[2], tracks[5]);
            var back = CheckDetour(map, tracks[3], tracks[4]);

            var defenders = map.SpawnPools.Where(p => p.DbId is 531136 or 531147 or 531148
                or 592305 or 592306 or 592307 or 592308).ToArray();
            Assert.HasCount(7, defenders);
            var alternatives = tracks[6].Concat(tracks[7]).ToList();
            foreach (var defender in defenders)
            {
                var origin = SpawnPoolManager.SpreadCentre(map, defender);
                var gap = alternatives.Min(p => Vector2.Distance(new(p.X, p.Z), new(origin.X, origin.Z))) - defender.Radius;
                Assert.IsTrue(gap >= AshenSpawnReach.Clearance, $"{defender.DbId} clearance {gap} m");
            }
            CheckDetour(map, back, tracks[6]);
            CheckDetour(map, outward, tracks[7]);

            // The return follows the bend in the same direction as Kath's approach.
            // Check every sample for premature boarding before walking the rooms.
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", map.MapInfo.MapName), meshes, 1);
            var (walk, ride) = LoadPassages(h, map, 936, 941,
                (corners, to) => FloorSamples(geometry, corners, to), back);
            h.MoveTo(back[0]);
            ride(936, 937);
            ride(938, 939);
            ride(940, 941);
            var merrick = Npc(map, 510155).Position;
            walk(merrick);
            Assert.IsLessThan(1f, Vector3.Distance(merrick, h.Client.Player.Position));
            Assert.IsNull(h.Client.PendingTransfer);
        }

        // Walk this section from its own endpoints. Resampling the whole
        // approach changes the footfalls on the narrow rise near (45, -133).
        internal static Vector3[] SouthernBend() =>
        [
            new(8.399977f, 351.80002f, -50.399975f), new(44.400047f, 362.6f, -130.8f),
            new(50, 360, -144), new(55.266712f, 358.16895f, -150.8f),
            new(80.000046f, 357.4f, -131.2f), new(86.4f, 357.6f, -129.2f),
            new(131.2f, 357.6f, -124.79993f), new(182.40007f, 356, -124.79993f)
        ];

        internal static List<Vector3> CheckDetour(MapChannel map, List<Vector3> road, List<Vector3> bypass)
        {
            var leave = road.FindIndex(p => Vector3.Distance(p, bypass[0]) < .3f);
            var rejoin = road.FindIndex(p => Vector3.Distance(p, bypass[^1]) < .3f);
            Assert.IsTrue(leave >= 0 && rejoin > leave, "Both ends must connect in walking order");
            Assert.IsFalse(MovementChecks.ThroughGeometry(map.Cover, road[leave], bypass[0]));
            Assert.IsFalse(MovementChecks.ThroughGeometry(map.Cover, bypass[^1], road[rejoin]));
            var walk = road.Take(leave + 1).Concat(bypass).Concat(road.Skip(rejoin)).ToList();
            var pool = map.SpawnPools.Single(p => p.DbId == 531166);
            var centre = SpawnPoolManager.SpreadCentre(map, pool);
            var gap = walk.Min(p => Vector2.Distance(new(p.X, p.Z), new(centre.X, centre.Z))) - pool.Radius;
            Assert.IsTrue(gap >= AshenSpawnReach.Clearance, $"531166 clearance {gap} m");
            return walk;
        }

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
                var track = FloorSamples(geometry, corners, to);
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

        private static IReadOnlyList<Vector3> FloorSamples(MapGeometry geometry, IReadOnlyList<Vector3> corners, Vector3 to)
        {
            var track = new List<Vector3>();
            var error = AshenFixBTests.ClientFloorLine(geometry, corners, to, track: track);
            Assert.IsNull(error, $"{corners[0]} to {to}: {error}");
            Assert.IsTrue(track.Count > 0);
            return track;
        }

        internal static (Action<Vector3> Walk, Action<uint, uint> Ride) LoadPassages(
            WildernessRuntimeTestHarness h, MapChannel map, uint first, uint last,
            Func<IReadOnlyList<Vector3>, Vector3, IReadOnlyList<Vector3>> floorTrack = null,
            IReadOnlyList<Vector3> initialApproach = null)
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
                var start = h.Client.Player.Position;
                IEnumerable<Vector3> corners;
                if (initialApproach != null)
                {
                    Assert.IsTrue(boarding);
                    Assert.IsLessThan(.3f, Vector3.Distance(start, initialApproach[0]));
                    Assert.IsLessThan(.3f, Vector3.Distance(to, initialApproach[^1]));
                    corners = initialApproach;
                    initialApproach = null;
                }
                else
                {
                    start = map.NavMesh.Nearest(start).Value;
                    var path = map.NavMesh.FindPath(start, to, out var complete);
                    Assert.IsTrue(complete, $"walk from {start} to {to}");
                    corners = floorTrack == null ? path.Append(to) : floorTrack(path.Prepend(start).ToList(), to);
                }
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
