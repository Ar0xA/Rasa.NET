using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.ClientData;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Navigation;
using Rasa.Structures;
using Rasa.Structures.World;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Crucible;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using F = Rasa.Test.Missions.Marshes.MarshesClientFloorTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    [DoNotParallelize]
    public class DescentGrottoFloorTests
    {
        private const string Map = "adv_foreas_valverde_plateau_sanctusgrotto";

        [TestMethod]
        public void RecordedGrottoLandingsJoinTheSurveyedWalks()
        {
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", Map), meshes, 1);
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var pads = h.World.TeleporterEntries.AsNoTracking().Where(p => p.MapContextId == 1823 && p.Type == 1).ToArray();

            // Set 12a. Sampled client positions, including airborne points. Only the
            // link from each landing to the surveyed route is a two-way walk.
            // Western gap
            Check(new(-63.75f, 200.293f, -69.5f),
            [
                new(-63.75f, 204.206f, -57.0f), new(-63.678f, 204.297f, -58.155f), new(-63.571f, 203.693f, -59.88f),
                new(-63.468f, 204.962f, -61.541f), new(-63.364f, 205.591f, -63.215f), new(-63.262f, 205.576f, -64.856f),
                new(-63.16f, 204.929f, -66.504f), new(-63.045f, 203.452f, -68.353f), new(-62.937f, 201.341f, -70.092f),
                new(-62.87f, 200.917f, -71.172f),
            ]);
            // Rear exit
            Check(new(352, 199, -164),
            [
                new(353.0f, 212.438f, -176.0f), new(353.062f, 212.172f, -175.027f), new(353.186f, 212.585f, -173.087f),
                new(353.305f, 213.972f, -171.213f), new(353.42f, 214.518f, -169.403f), new(353.545f, 214.241f, -167.444f),
                new(353.658f, 213.206f, -165.679f), new(353.699f, 211.176f, -165.031f), new(353.699f, 208.064f, -165.031f),
                new(353.699f, 203.849f, -165.031f), new(353.699f, 199.078f, -165.031f), new(353.699f, 199.013f, -165.031f),
            ]);
            // Targeting ledge
            Check(new(113, 161.432f, -70),
            [
                new(113.0f, 173.623f, -73.0f), new(113.028f, 173.225f, -72.565f), new(113.138f, 172.03f, -70.833f),
                new(113.234f, 171.552f, -69.322f), new(113.234f, 170.374f, -69.322f), new(113.234f, 168.497f, -69.322f),
                new(113.234f, 165.933f, -69.322f), new(113.234f, 162.648f, -69.322f), new(113.234f, 161.285f, -69.322f),
            ]);

            // Set 12b. The same run-up with different armor and Sprint ranks lands
            // at different points along the western cave floor.
            // Motor Assist, Sprint rank 1
            Check(new(-63.75f, 200.293f, -69.5f),
            [
                new(-63.75f, 204.206f, -57.0f), new(-63.701f, 204.267f, -57.796f), new(-63.553f, 204.016f, -60.177f),
                new(-63.41f, 205.213f, -62.472f), new(-63.276f, 205.7f, -64.63f), new(-63.14f, 205.559f, -66.814f),
                new(-63.003f, 204.767f, -69.023f), new(-62.852f, 203.137f, -71.464f), new(-62.703f, 200.761f, -73.862f),
                new(-62.703f, 200.554f, -73.862f),
            ]);
            // Hazmat, Sprint rank 5
            Check(new(-63.75f, 200.293f, -69.5f),
            [
                new(-63.75f, 204.206f, -57.0f), new(-63.595f, 203.811f, -59.491f), new(-63.433f, 205.069f, -62.097f),
                new(-63.25f, 205.752f, -65.045f), new(-63.077f, 205.674f, -67.837f), new(-62.904f, 204.891f, -70.619f),
                new(-62.76f, 203.404f, -72.933f), new(-62.76f, 201.037f, -72.933f), new(-62.76f, 200.695f, -72.933f),
            ]);

            // Sprint off. Connect the observed Motor Assist and Hazmat landings to
            // the same walking legs as the Mech run, in both directions.
            CheckRoute(geometry, copy, pads, null,
                [new(-62.823f, 200.839f, -71.927f), new(-63.75f, 200.293f, -69.5f), new(-62.876f, 200.897f, -71.071f)], [1, 2]);
            CheckRoute(geometry, copy, pads, null,
                [new(353.725f, 199.013f, -164.626f), new(352, 199, -164), new(353.723f, 199.012f, -164.661f)], [1, 2]);
            CheckRoute(geometry, copy, pads, null,
                [new(113.212f, 161.371f, -69.675f), new(113, 161.432f, -70), new(113.235f, 161.284f, -69.315f)], [1, 2]);

            // Releasing forward early landed on the floor below the western route.
            Vector3[] shortJump = [new(-63.094f, 188.945f, -67.568f), new(-63.75f, 200.293f, -69.5f)];
            Assert.IsNotNull(AshenFixBTests.ClientFloorLine(geometry, shortJump, shortJump[^1],
                halfWidth: .6f, rampFoot: true), "The missed landing must not count as a walk onto the upper floor.");

            void Check(Vector3 join, Vector3[] trace)
            {
                CheckRoute(geometry, copy, pads, null, [trace[^1], join], [1]);
                var near = F.Near(geometry, trace.ToList(), 6);
                for (var i = 1; i < trace.Length; i++)
                {
                    var from = trace[i - 1];
                    var to = trace[i];
                    Assert.IsTrue(F.Clear(near[i], from + Vector3.UnitY * 1.2f, to + Vector3.UnitY * 1.2f),
                        $"Client obstruction from {from} to {to}");
                    Assert.IsFalse(MovementChecks.ThroughGeometry(copy.Cover, from, to),
                        $"Server collision from {from} to {to}");
                }
            }
        }

        [TestMethod]
        public void ProtectorSpawnDiscIsReachableFromTheInnerDoorAndFunctionShrine()
        {
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", Map), meshes, 1);
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var pads = h.World.TeleporterEntries.AsNoTracking().Where(p => p.MapContextId == 1823 && p.Type == 1).ToArray();
            var pool = copy.SpawnPools.Single(p => p.DbId == 820054);
            var shrine = copy.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402);
            var door = new Vector3(201, 172.09f, -284);
            var approach = new Vector3(232, 170.93f, -284);
            var stand = new Vector3(254, 170.93f, -284);
            Assert.IsLessThan(6f, Vector3.Distance(stand, shrine.Position));
            CheckRoute(geometry, copy, pads, null, [door, approach, pool.Position, stand], [3]);

            // SpawnReach visits whole polygons. The server retries draws outside the placement disc.
            var centre = SpawnPoolManager.SpreadCentre(copy, pool);
            Assert.AreEqual(pool.Position, centre);
            var points = CrucibleGuardTests.SpawnReach(copy.NavMesh, centre, pool.Radius)
                .Where(p => Vector2.Distance(new(p.X, p.Z), new(centre.X, centre.Z)) <= pool.Radius).ToArray();
            Assert.HasCount(49, points.Select(p => (p.X, p.Z)).Distinct().ToArray()); // One-metre grid including the four cardinal edges.
            var player = new Manifestation { Position = approach };
            // Alternate directions so the client geometry is scanned once per sweep.
            var sweep = new List<Vector3> { approach };
            foreach (var point in points)
            {
                copy.NavMesh.FindPath(point, approach, out var complete);
                Assert.IsTrue(complete, $"Protector cannot reach the approach from {point}");
                Assert.IsTrue(BehaviorManager.Sees(copy.Cover, new Creature { Position = point }, player),
                    $"Approach hidden from {point}");
                var end = sweep[^1] == approach ? stand : approach;
                sweep.Add(point);
                sweep.Add(end);
            }
            CheckRoute(geometry, copy, pads, null, sweep.ToArray(), [sweep.Count - 1]);
        }

        [TestMethod]
        public void StatueAndTempleApproachesCrossTheirOwnGates()
        {
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var directory = Path.Combine(F.ClientData(), "maps", Map);
            var jamb = MapFile.Load(Path.Combine(directory, Map + ".map")).Entities.Single(e => e.ClassId == 10641);
            Assert.IsLessThan(.001f, Vector3.Distance(jamb.Position, GrottoTemple.DoorAt));
            var yaw = Quaternion.CreateFromYawPitchRoll(GrottoTemple.GateYaw, 0, 0);
            Assert.IsLessThan(.001f, Vector3.Distance(Vector3.Transform(Vector3.UnitX, jamb.Rotation),
                Vector3.Transform(Vector3.UnitX, yaw)));
            var door = ForceFields.ClassOf("grotto");
            Assert.AreEqual(10640U, door.ClassId);
            var vertices = meshes.GetForClass(10640).Vertices;
            Assert.IsLessThan(.001f, Vector3.Distance(vertices.Aggregate(Vector3.Min), door.Min));
            Assert.IsLessThan(.001f, Vector3.Distance(vertices.Aggregate(Vector3.Max), door.Max));

            var files = NavMeshManager.LoadFiles(Path.Combine(F.RepositoryRoot(), "navmesh"), Map);
            void Approach(Vector3 from, Vector3 to, ForceFields.FieldClass gate, Vector3 at)
            {
                var path = files.NavMesh.FindPath(from, to, out var complete);
                Assert.IsTrue(complete);
                var crossed = false;
                foreach (var next in path)
                {
                    crossed |= ForceFields.Crosses(gate, at, GrottoTemple.GateYaw, from, next);
                    from = next;
                }
                Assert.IsTrue(crossed);
            }
            Approach(new(80, 161, -70), new(-15, 175, -55), ForceFields.ClassOf("banemajor"), GrottoTemple.FieldAt);
            Approach(new(110, 166, -286), new(201, 172, -286), door, GrottoTemple.DoorAt);
        }

        [TestMethod]
        public void TemplePedestalsAreReachableUnderTheirOwnSigns()
        {
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var directory = Path.Combine(F.ClientData(), "maps", Map);
            var geometry = MapGeometry.Load(directory, meshes, 1);
            var signs = MapFile.Load(Path.Combine(directory, Map + ".map")).Entities;
            var files = NavMeshManager.LoadFiles(Path.Combine(F.RepositoryRoot(), "navmesh"), Map);
            foreach (var post in GrottoTemple.GuardPosts)
            {
                var near = F.Near(geometry, new() { post }, 2)[0];
                Assert.IsTrue(F.FloorAt(near, post, post.Y - .05f, post.Y + .05f).HasValue);
                Assert.IsTrue(F.Clear(near, post + Vector3.UnitY * .1f, post + Vector3.UnitY * 2.2f));
                foreach (var piece in GrottoTemple.Solution)
                {
                    var stand = piece.Position + Vector3.UnitZ * (piece.Position.Z < -286 ? 5 : -5);
                    files.NavMesh.FindPath(post, stand, out var reaches);
                    Assert.IsTrue(reaches);
                    Assert.IsLessThan(20f, Vector3.Distance(post, stand));
                    Assert.IsFalse(files.Cover.GeometryBlocks(post + Vector3.UnitY * 1.5f, stand + Vector3.UnitY));
                }
            }
            var previous = new Vector3(110, 166.43f, -286);
            foreach (var pedestal in GrottoTemple.Solution)
            {
                var sign = signs.Single(e => e.ClassId == pedestal.SignClass);
                var at = pedestal.Position;
                Assert.IsLessThan(.02f, Vector3.Distance(at, sign.Position with { Y = at.Y }));
                Assert.IsTrue(sign.Position.Y - at.Y is > 6 and < 6.3f);
                var stand = at + Vector3.UnitZ * (at.Z < -286 ? 5 : -5);
                var near = F.Near(geometry, new() { at }, 8)[0];
                Assert.IsTrue(F.FloorAt(near, at, at.Y - .05f, at.Y + .05f).HasValue);
                Assert.IsTrue(F.FloorAt(near, stand, stand.Y - .05f, stand.Y + .05f).HasValue);
                Assert.IsTrue(F.Clear(near, stand + Vector3.UnitY * .1f, stand + Vector3.UnitY * 2.2f));
                Assert.IsFalse(files.Cover.GeometryBlocks(stand + Vector3.UnitY * 1.5f, at + Vector3.UnitY));
                files.NavMesh.FindPath(previous, stand, out var complete);
                Assert.IsTrue(complete, $"No walk from {previous} to {stand}");
                previous = stand;
            }
        }

        [TestMethod]
        public void LowerTunnelAllowsCreatureSightUnderTheSurface()
        {
            var files = NavMeshManager.LoadFiles(Path.Combine(F.RepositoryRoot(), "navmesh"), Map);
            Assert.IsNotNull(files.Cover, files.CoverError);
            var soldier = new Creature { Position = new(57.82024f, 143.09506f, -69.0666f) };
            var player = new Manifestation { Position = new(57.90951f, 140.94328f, -64.06739f) };
            Assert.IsFalse(files.Cover.GeometryBlocks(Cover.EyeOf(soldier), Cover.Middle(player)));
            Assert.IsTrue(BehaviorManager.Sees(files.Cover, soldier, player));

            // The route turns around a rock here. Both actors are under the grid.
            soldier.Position = new(-26.6407f, 139.2625f, -14.9844f);
            player.Position = new(-35.9791f, 138.7406f, -22.1669f);
            Assert.IsFalse(files.Cover.TerrainBlocks(Cover.EyeOf(soldier), Cover.Middle(player)));
            Assert.IsTrue(files.Cover.GeometryBlocks(Cover.EyeOf(soldier), Cover.Middle(player)));
            Assert.IsFalse(BehaviorManager.Sees(files.Cover, soldier, player));

            // A player directly above the soldier on the surface is on a different deck.
            var at = soldier.Position;
            player.Position = at with { Y = files.Cover.TerrainSurface(at.X, at.Z).Value };
            Assert.IsFalse(BehaviorManager.Sees(files.Cover, soldier, player));
        }

        [TestMethod]
        public void BowersRampReachesBothSouthExcavationAndTheWesternJump()
        {
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", Map), meshes, 1);
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var pads = h.World.TeleporterEntries.AsNoTracking().Where(p => p.MapContextId == 1823 && p.Type == 1).ToArray();
            var route = new Vector3[]
            {
                new(312, 203.808f, -183),
                new(278, 201.31f, -179),
                new(277, 201.05775f, -180),
                new(274, 201.25786f, -181),
                new(274, 201.37505f, -180.5f),
                new(270, 202.85333f, -180.5f),
                new(270, 202.73422f, -181),
                new(260.5f, 204.6792f, -180.5f),
                new(260, 204.6f, -181),
                new(257, 204.408f, -179),
                new(257, 204.4862f, -178.5f),
                new(256.5f, 204.14034f, -178.5f),
                new(256, 203.27156f, -178),
                new(253, 200.4776f, -176),
                new(252, 199.77657f, -175),
                new(252, 199.66412f, -174),
                new(251.5f, 198.92854f, -173.5f),
                new(252, 199.00911f, -173),
                new(251.5f, 198.67204f, -173),
                new(251, 197.78035f, -173),
                new(251, 197.52663f, -172.5f),
                new(250, 196.3748f, -171.5f),
                new(249.5f, 193.62189f, -157.5f),
                new(250, 193, -156),
                new(257, 190.43259f, -144),
                new(281, 184.0575f, -118),
                new(280, 183.5575f, -117),
                new(281, 182.80748f, -112),
                new(297, 180.68245f, -96),
                new(301, 179.43242f, -98),
                new(305, 178.80742f, -98),
                new(310, 177.54741f, -91),
                new(310, 178.10753f, -89),
                new(309, 178.2803f, -89),
                new(309, 178.74013f, -87),
                new(310, 178.69771f, -86),
                new(312, 171.82957f, -58),
                new(311, 170.96f, -55.5f),
                new(314, 169.59325f, -50.5f),
                new(315, 168.99303f, -51.5f),
                new(319, 166.20703f, -47.5f),
                new(319, 165.17615f, -46.5f),
                new(311, 159.60074f, -39.5f),
                new(310, 158.34996f, -38.5f),
                new(311, 155.29f, -33),
                new(309, 154.96184f, -29),
                new(309, 154.93205f, -23),
                new(301, 155.55707f, -13),
                new(293, 156.68208f, -11),
                new(291, 157.43208f, -11),
                new(289, 157.43208f, -9),
                new(249, 167.05724f, -15),
                new(201, 161.68216f, -7),
                new(195, 161.55716f, -9),
                new(129, 162.74788f, -69),
                new(127, 162.3642f, -67),
                new(123, 161.55716f, -69),
                new(115, 161.93216f, -73),
                new(113, 161.55716f, -71),
                new(101, 161.79153f, -79),
                new(77, 162.43216f, -104),
                new(77, 162.55717f, -105),
                new(61, 160.28964f, -129),
                new(63, 159.38075f, -133),
                new(60, 158.88f, -136),
            };
            Assert.IsLessThan(.1f, Vector3.Distance(Npc(copy, 510194).Position, route[0]));
            Assert.IsLessThan(.1f, Vector3.Distance(pads.Single(p => p.Id == 1002).Position, route[^1]));

            // Stop at turns and changes of grade. The straight navmesh route misses
            // the east bend at x 319 and the west step at x 310 on the lower ramp.
            var outward = new List<Vector3>();
            CheckRoute(geometry, copy, pads, null, route[..58],
                [1, 4, 7, 8, 9, 12, 15, 18, 19, 23, 34, 37, 38, 42, 43, 44, 54, 56, 57], outward);
            CheckRoute(geometry, copy, pads, 1002, route[57..], [4, 7]);

            // Branch at the valley junction after the excavation field opens.
            // Pass the colossus (1772 objective 1) and stop before the western jump.
            Vector3[] approach =
            [
                route[57],
                new(113.6f, 161.733f, -71.6f),
                new(48f, 161.933f, -82.8f),
                new(26.8f, 166.933f, -84.4f),
                new(25.6f, 166.933f, -84.4f),
                new(2f, 172.333f, -64f),
                new(-8f, 176.5f, -55f),
                new(-8.25f, 176.5f, -55f),
                new(-10.25f, 176.589f, -54f),
                new(-11f, 177.057f, -53.25f),
                new(-11.25f, 177.182f, -53.25f),
                new(-12f, 177.638f, -52.5f),
                new(-12f, 178.1f, -51.75f),
                new(-13.5f, 179.269f, -51.75f),
                new(-13.75f, 179.512f, -51.5f),
                new(-17f, 181.683f, -51.5f),
                new(-17.25f, 181.926f, -51.25f),
                new(-17.5f, 182.093f, -51.25f),
                new(-17.5f, 182.17f, -51f),
                new(-18f, 182.875f, -50.75f),
                new(-19.75f, 183.059f, -49f),
                new(-21f, 183.674f, -48.25f),
                new(-22.25f, 184.624f, -48.25f),
                new(-23f, 185.338f, -47.5f),
                new(-24.25f, 186.379f, -47.5f),
                new(-24.5f, 186.625f, -47.25f),
                new(-25.75f, 187.611f, -47.25f),
                new(-26.5f, 188.351f, -46.5f),
                new(-27.25f, 188.774f, -46.5f),
                new(-27.5f, 189.154f, -46.25f),
                new(-27.75f, 189.279f, -46.25f),
                new(-27.75f, 189.512f, -46f),
                new(-28.5f, 189.906f, -46f),
                new(-28.5f, 190.147f, -45.75f),
                new(-31f, 191.402f, -45.75f),
                new(-31.5f, 191.724f, -45.5f),
                new(-33.75f, 193.144f, -43.25f),
                new(-34f, 193.296f, -43.25f),
                new(-34.75f, 193.767f, -42.5f),
                new(-34.75f, 194.06f, -42.25f),
                new(-35.25f, 194.49f, -42.25f),
                new(-35.25f, 194.675f, -42f),
                new(-35.5f, 194.897f, -42f),
                new(-35.5f, 195.003f, -41.75f),
                new(-35.75f, 195.245f, -41.75f),
                new(-36f, 195.573f, -41.5f),
                new(-36.25f, 195.73f, -41.75f),
                new(-36.75f, 196.524f, -42f),
                new(-36.75f, 196.607f, -41.75f),
                new(-37.25f, 196.888f, -42f),
                new(-37.5f, 196.882f, -42.5f),
                new(-38.5f, 197.269f, -43.5f),
                new(-40f, 198.334f, -43.5f),
                new(-41f, 198.933f, -44.5f),
                new(-42f, 199.169f, -45f),
                new(-42.25f, 199.284f, -45f),
                new(-42.75f, 199.408f, -45.25f),
                new(-45.25f, 199.771f, -45.25f),
                new(-45.75f, 199.976f, -45.5f),
                new(-50.25f, 203.01f, -50f),
                new(-50.5f, 203.115f, -50f),
                new(-52f, 203.952f, -51.5f),
                new(-52.5f, 204.354f, -51.5f),
                new(-55.5f, 205.046f, -52.5f),
                new(-62f, 204.461f, -59f),
                new(-63.75f, 204.206f, -57f),
            ];
            CheckRoute(geometry, copy, pads, null, approach, [6, 21, 34, 62, 64, 65], outward);

            Accept(h, Npc(copy, 510194), 1772);
            DescentExcavationsTests.CompleteExcavations(h, true, 0);
            Assert.IsTrue(copy.StatueField.IsDestroyed);
            var objectives = h.Client.Player.Missions[1772].Objectives;
            Assert.AreEqual(MissionObjectiveState.Incomplete, objectives[1].State);
            // Reset once after the switches. Replay only outbound floor samples.
            h.MoveTo(outward[0]);
            for (var i = 1; i < outward.Count; i++)
            {
                var from = outward[i - 1];
                var to = outward[i];
                var step = Vector2.Distance(new(from.X, from.Z), new(to.X, to.Z));
                Assert.IsTrue(step <= .51f, $"Discontinuous walk from {from} to {to}");
                h.MoveTo(to);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
            }
            Assert.AreEqual(MissionObjectiveState.Incomplete, objectives[3].State);
        }

        [TestMethod]
        public void BothLandingsReachTheLowerCavesAndOperationsConsole()
        {
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", Map), meshes, 1);
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var pads = h.World.TeleporterEntries.AsNoTracking().Where(p => p.MapContextId == 1823 && p.Type == 1).ToArray();
            var south = pads.Single(p => p.Id == 1003).Position;
            var north = pads.Single(p => p.Id == 1001).Position;

            // Pass west of the north return trigger, then loop around the pond.
            // The south end of the landing tunnel stops short of the lower chambers.
            var caves = new Vector3[]
            {
                new(60, 144.97f, -136),
                new(57.5f, 145.2674f, -87),
                new(58, 139.90788f, -59),
                new(59, 139.35646f, -58),
                new(59, 138.10905f, -56),
                new(41, 139.41055f, -22),
                new(39, 140.19377f, -18),
                new(30, 137.43492f, -10),
                new(22, 136.4f, -9),
                new(20, 136.27513f, -4),
                new(17, 137.48633f, -1),
                new(5, 137.20497f, 1),
                new(-5, 139, -2),
                new(-30, 140.16483f, -17),
                new(-30, 141.00703f, -18),
                new(-31, 141.32518f, -19),
                new(-32, 140.56053f, -19),
                new(-36, 138.76007f, -22),
                new(-34, 141.27711f, -38),
                new(-25, 145.60468f, -45),
                new(-16, 144.95f, -46),
                new(-2, 140.89122f, -47),
                new(1, 141.09872f, -49),
                new(2, 140.6843f, -50),
                new(11, 137.28087f, -72),
                new(7, 137.74509f, -98),
                new(11, 145, -125),
                new(13, 142.7231f, -152),
                new(7, 136.3237f, -175),
                new(4, 133.09407f, -179),
                new(-24, 128.3924f, -188),
                new(-28, 129, -190),
                new(-14, 130.08698f, -183),
                new(-14, 130.62161f, -181),
                new(-15, 131.28008f, -181),
                new(-17, 129.20264f, -177),
                new(-18, 128.81528f, -176),
                new(-18, 129.32425f, -175),
                new(-21, 129.56252f, -175),
                new(-22, 129.5183f, -176),
                new(-23, 129.5183f, -176),
                new(-24, 129.33113f, -177),
                new(-25, 129.18112f, -176),
                new(-37, 128.59937f, -176),
                new(-53, 129.0649f, -181),
                new(-58, 129.66556f, -176),
                new(-59, 129.17451f, -174),
                new(-52, 124.585266f, -158),
                new(-54, 122.45488f, -156),
                new(-57, 119.68044f, -155),
                new(-58, 119.00442f, -156),
                new(-61, 113.59999f, -187),
                new(-65, 113.59999f, -190),
                new(-68, 113.59999f, -195),
                new(-57, 117.06332f, -217),
                new(-55, 116.933014f, -219),
                new(-52, 117.48365f, -220),
                new(-35, 121, -221),
                new(-28, 123.79479f, -223),
                new(-18, 129.88335f, -240),
                new(-19, 130.7196f, -242),
                new(-13, 138, -253),
            };
            Assert.IsLessThan(.1f, Vector3.Distance(south, caves[0]));
            CheckRoute(geometry, copy, pads, 1001, new[] { north, caves[1] }, new[] { 1 });
            var walk = CheckRoute(geometry, copy, pads, 1003, caves, new[] { 25, 33, 34, 37, 46, 47, 48, 50, 60, 61 });

            var mounts = h.World.Set<WorldDestructibleEntry>().AsNoTracking()
                .Where(row => row.MapContextId == 1823 && row.ClassId == 21805)
                .OrderBy(row => row.Id).ToArray().Select(row => row.Position).ToArray();
            CheckHives(geometry, meshes, copy, walk, mounts);

            var queen = copy.SpawnPools.Single(pool => pool.DbId == 820052).Position;
            var approach = walk.MinBy(p => Vector3.DistanceSquared(p, queen));
            copy.NavMesh.FindPath(approach, queen, out var complete);
            Assert.IsTrue(complete, $"No path to the queen from {approach}");
            var lair = F.Near(geometry, new() { queen }, 5)[0];
            Assert.IsTrue(F.FloorAt(lair, queen, queen.Y - .5f, queen.Y + .5f).HasValue);
            Assert.IsTrue(F.Clear(lair, queen + Vector3.UnitY * .25f, queen + Vector3.UnitY * 4));
            Assert.IsTrue(BehaviorManager.Sees(copy.Cover, new Creature { Position = queen },
                new Manifestation { Position = approach }));

            // The three 10424 monitors lead up to the 10422 console.
            var climb = new Vector3[]
            {
                new(-13, 138, -253),
                new(-3, 137.64526f, -249.5f),
                new(-0.5f, 139.03795f, -250.5f),
                new(-0.5f, 139.6836f, -250),
                new(0, 140.0752f, -250),
                new(0, 140.32968f, -249.5f),
                new(1, 141.06728f, -249.5f),
                new(1, 141.66649f, -249),
                new(1, 142.45773f, -248.5f),
                new(1.5f, 142.51915f, -248.5f),
                new(2.5f, 143.28217f, -247.5f),
                new(2.5f, 143.43678f, -247),
                new(3.5f, 143.3341f, -247),
                new(3.5f, 144.59277f, -245.5f),
                new(5.5f, 144.91391f, -245.5f),
                new(7.5f, 146.87067f, -243),
                new(10, 146.99695f, -232.5f),
                new(10.5f, 146.85573f, -232),
                new(10.5f, 147.0129f, -231.5f),
                new(11, 146.74281f, -231.5f),
                new(11.5f, 146.69577f, -231),
                new(11.5f, 146.81558f, -230.5f),
                new(12, 146.98222f, -230),
                new(9.5f, 146.02441f, -223),
                new(9.5f, 145.5859f, -221),
                new(10, 145.4f, -219),
                new(9.5f, 145.35315f, -219),
                new(10, 145.08f, -212),
                new(13, 147.63318f, -205),
                new(21, 150.89246f, -200),
                new(35, 155.15288f, -198),
                new(46, 161.39883f, -215),
                new(45, 162.7196f, -218),
                new(46, 164.28233f, -220),
                new(52, 169.77505f, -226),
                new(53, 170.55772f, -226),
                new(54, 169.85f, -227.5f),
                new(57, 169.22478f, -229.5f),
                new(60, 168.89133f, -228.5f),
                new(61, 169.77664f, -228.5f),
                new(61, 169.92749f, -227.5f),
                new(63, 170.53998f, -226.5f),
                new(64, 171.29701f, -226.5f),
                new(64, 172.32968f, -225.5f),
                new(66, 173.41177f, -225.5f),
                new(66, 175.3473f, -223.5f),
                new(67, 174.24515f, -224.5f),
                new(68, 174.25084f, -224.5f),
                new(78, 176.74043f, -210.5f),
                new(77, 176.81546f, -209.5f),
                new(76, 176.88168f, -205.5f),
                new(77, 176.87183f, -205.5f),
                new(77, 177.55234f, -203.5f),
                new(78, 177.7761f, -201.5f),
                new(92, 181.11995f, -189.5f),
                new(93, 181.05745f, -189.5f),
                new(105, 179.93243f, -177.5f),
                new(105, 178.80742f, -173.5f),
                new(115, 178.47928f, -158.5f),
                new(114, 178.12f, -141.5f),
            };
            Assert.AreEqual(caves[^1], climb[0]);
            Assert.IsLessThan(3f, Vector3.Distance(climb[^1], new Vector3(115.8f, 178.1f, -140.6f)));
            CheckRoute(geometry, copy, pads, null, climb, new[] { 1, 2, 7, 11, 16, 18, 20, 22, 23, 40, 41, 45, 46, 47, 51, 52, 59 });
        }

        private static void CheckHives(MapGeometry geometry, MeshLibrary meshes, MapChannel copy, List<Vector3> walk, Vector3[] mounts)
        {
            Assert.HasCount(12, mounts);
            var hive = meshes.GetForClass(21805);
            Assert.IsTrue(hive.HasBounds);
            var triangles = F.Near(geometry, mounts.ToList(), 13);
            for (var i = 0; i < mounts.Length; i++)
            {
                var mount = mounts[i];
                var near = triangles[i];
                var bottom = mount.Y + hive.BoundsMin.Y;
                var top = mount.Y + hive.BoundsMax.Y;
                Assert.IsTrue(F.FloorAt(near, mount, bottom - 1.1f, bottom - .25f).HasValue, $"Floor under {mount}");
                Assert.IsTrue(F.Clear(near, mount with { Y = bottom }, mount with { Y = top }), $"Obstruction at {mount}");
                Assert.IsFalse(F.Clear(near, mount with { Y = top }, mount + Vector3.UnitY * 1.1f), $"Missing ceiling at {mount}");
                Assert.IsTrue(walk.Any(p => Vector3.Distance(p, mount) < 11 &&
                    MathF.Abs(p.Y - mount.Y) <= PlacedDestructibles.SpawnerTriggerHeight &&
                    F.Clear(near, p + Vector3.UnitY * 1.2f, mount) &&
                    !copy.Cover.Blocked(p + Vector3.UnitY * 1.2f, mount)), $"No shot from tunnel at {mount}");
                Assert.IsTrue(mounts.Take(i).All(p => Vector3.Distance(p, mount) >= 19), $"Crowded at {mount}");
                var player = new Manifestation { Position = walk.MinBy(p => Vector3.DistanceSquared(p, mount)) };
                var hiveObject = new DynamicObject { MapContextId = 1823, EntityClassId = (Rasa.Data.EntityClasses)21805, Position = mount };
                for (var j = 0; j < 8; j++)
                {
                    var angle = j * MathF.PI / 4;
                    var spawn = FithikEggClusters.BirthSpot(copy, hiveObject, angle);
                    Assert.IsTrue(copy.NavMesh.Nearest(spawn) is Vector3 ground && Vector3.Distance(spawn, ground) < .1f &&
                        F.FloorAt(near, spawn, spawn.Y - 1, spawn.Y + 1).HasValue && mount.Y - spawn.Y is > 5 and < 9,
                        $"Brood off the lower floor at {spawn} below {mount}");
                    Assert.IsTrue(BehaviorManager.Sees(copy.Cover, new Creature { Position = spawn }, player),
                        $"No sight from {spawn} to {player.Position}");
                    var edge = mount + new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle)) * 1.5f;
                    Assert.IsTrue(F.Clear(near, edge with { Y = bottom + .9f }, edge - Vector3.UnitY * .7f),
                        $"Hive edge obstructed at {edge}");
                }
            }
        }

        private static List<Vector3> CheckRoute(MapGeometry geometry, MapChannel copy, TeleporterEntry[] pads,
            uint? allowedPad, Vector3[] route, int[] stops, List<Vector3> outward = null)
        {
            if (copy.Cover == null || copy.NavMesh == null)
            {
                var files = NavMeshManager.LoadFiles(Path.Combine(F.RepositoryRoot(), "navmesh"), Map);
                Assert.IsNotNull(files.Cover, files.CoverError);
                Assert.IsNotNull(files.NavMesh, files.NavMeshError);
                copy.Cover = files.Cover;
                copy.NavMesh = files.NavMesh;
            }
            var start = 0;
            var samples = new List<Vector3>();
            foreach (var end in stops)
            {
                var leg = route[start..(end + 1)];
                var first = samples.Count;
                Check(leg);
                outward?.AddRange(samples.GetRange(first, samples.Count - first));
                Array.Reverse(leg);
                Check(leg);
                start = end;
            }
            Assert.AreEqual(route.Length - 1, start);
            var near = F.Near(geometry, samples, 1);
            for (var i = 0; i < samples.Count; i++)
            {
                var at = samples[i];
                Assert.IsTrue(F.Clear(near[i], at + Vector3.UnitY * .12f, at + Vector3.UnitY * 2.2f), $"Headroom at {at}");
                Assert.IsFalse(pads.Any(p => p.Id != allowedPad && Vector3.Distance(at, p.Position) < 2), $"Unexpected passage at {at}");
            }

            return samples;

            void Check(Vector3[] leg)
            {
                var first = samples.Count;
                var error = AshenFixBTests.ClientFloorLine(geometry, leg, leg[^1], halfWidth: .6f, track: samples, rampFoot: true);
                Assert.IsNull(error, $"{leg[0]} to {leg[^1]}: {error}");
                for (int i = first + 1; i < samples.Count; i++)
                {
                    Assert.IsTrue(MovementChecks.IsSupported(copy, samples[i]), $"No support at {samples[i]}");
                    Assert.IsFalse(MovementChecks.ThroughGeometry(copy.Cover, samples[i - 1], samples[i]),
                        $"Server collision from {samples[i - 1]} to {samples[i]}");
                }
            }
        }
    }
}
