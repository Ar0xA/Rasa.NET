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
using Rasa.Packets.MapChannel.Server;
using Rasa.Packets.Mission.Server;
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

        // A first visit to Howling Maw need not depend on Moroyo waypoint 252.
        private static Vector3[] GangusToWelling() =>
        [
            new(-613.375f, 199.8f, -1090.2188f), new(-631.99994f, 200.8f, -1074.8f),
            new(-641.6f, 200.40001f, -1068.4f), new(-649.6f, 200.2f, -1053.6001f),
            new(-650.39996f, 200.8f, -1052.8f), new(-710.8f, 200f, -1034f),
            new(-712.8f, 200f, -1033.6f), new(-719.6f, 199.40001f, -1036.4f),
            new(-729.6f, 199.2f, -1040f), new(-774f, 200.8f, -1041.6f),
            new(-776f, 201f, -1043.6001f), new(-778f, 201.40001f, -1043.6001f),
            new(-800f, 206.44911f, -1045f), new(-849.2f, 214.8f, -1007.6f),
            new(-947.6f, 227.6f, -889.6f), new(-1019f, 238.27588f, -828f),
            new(-1126f, 234.2f, -755.6f), new(-1128f, 235f, -753.19995f),
            new(-1130f, 239.2f, -740f), new(-1127.6f, 238.6f, -691.99994f),
            new(-1124.4f, 237.09384f, -671.4f),
        ];

        internal static void LoadWormholes(WildernessRuntimeTestHarness h, params (MapChannel Map, uint Id)[] pads)
        {
            // These maps loaded after the harness initialized its teleporters.
            foreach (var (map, id) in pads)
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
        }

        internal static MapChannel TakeGangusWormhole(WildernessRuntimeTestHarness h)
        {
            var descent = h.Client.Player.MapChannel;
            Assert.AreEqual(2047U, descent.MapInfo.MapContextId);
            var maw = PlateauInstanceMaps.LoadMap(h, 2051);
            LoadWormholes(h, (descent, 406), (maw, 346));
            Assert.IsLessThan(2f, Vector3.Distance(h.Client.Player.Position, descent.Teleporters[406].Position));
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
        public void PoolsExitRearmsAfterLeavingTheArrivalAndHasAWalkToSherkAndBack()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var maw = PlateauInstanceMaps.LoadMap(h, 2051);
            PlateauInstanceMaps.LoadMap(h, 1763);
            var links = h.World.MapLinkEntries.AsNoTracking().Where(l => l.MapContextId == 1763 || l.MapContextId == 2051)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);

            var pools = PlateauInstanceMaps.ThroughTheDoor(h, 1763);
            Assert.IsTrue(pools.IsSquadInstance);
            var player = h.Client.Player;
            Assert.IsTrue(player.InsideMapLinks.Contains(71));
            MapLinkManager.Instance.Worker(pools);
            Assert.IsNull(h.Client.PendingTransfer);

            var door = links[71].Position;
            for (int step = 1; step <= 10; step++)
            {
                h.MoveTo(door + Vector3.UnitZ * step);
                MapLinkManager.Instance.Worker(pools);
                Assert.IsNull(h.Client.PendingTransfer);
            }
            Assert.IsFalse(player.InsideMapLinks.Contains(71));
            for (int step = 9; step >= 6; step--)
            {
                h.MoveTo(door + Vector3.UnitZ * step);
                MapLinkManager.Instance.Worker(pools);
            }
            Assert.IsNotNull(h.Client.PendingTransfer);
            h.Maps.MapLoaded(h.Client);
            h.Drain();
            Assert.AreSame(maw, player.MapChannel);
            Assert.AreEqual(links[71].DestPosition, player.Position);
            Assert.IsTrue(player.InsideMapLinks.Contains(108));
            MapLinkManager.Instance.Worker(maw);
            Assert.IsNull(h.Client.PendingTransfer);

            // Alternate 1554 approach. The ridge, step near (440, 35) and southern
            // obstacles require detours. Check the continuous walk in each direction.
            Vector3[] approach =
            [
                new(1148.75f, 247.5f, 887.25f), new(1117.2001f, 247f, 884.80005f),
                new(1100.0001f, 246.6f, 858.00006f), new(1065.6001f, 246.8f, 815.6001f),
                new(1064.4001f, 246.8f, 814.4001f), new(1021.6f, 246.8f, 796.0001f),
                new(1009.2f, 246.2f, 758.8002f), new(994f, 246.2f, 757.20013f),
                new(918.80005f, 248.2f, 774.8002f), new(914.80005f, 248.40001f, 774.8002f),
                new(908.80005f, 246.6f, 772.0001f), new(906.8001f, 246.8f, 770.8002f),
                new(884f, 244.10439f, 716f), new(815.60016f, 243f, 704.39996f),
                new(813.20013f, 244.40001f, 701.6f), new(762.7999f, 249f, 634.4f),
                new(713f, 246.28043f, 621f), new(714f, 245.72676f, 596f),
                new(724.8f, 249.40001f, 561.6f), new(725.283f, 252.34058f, 544.4906f),
                new(702.4f, 245f, 533.60004f), new(690.4f, 234.40001f, 465.60007f),
                new(702.4f, 228.6f, 437.2f), new(702.4f, 227.2f, 432f),
                new(652.80005f, 198f, 340.80005f), new(625.6001f, 199.40001f, 268.80002f),
                new(623.2001f, 201f, 260.80002f), new(622.0001f, 201.2f, 253.20003f),
                new(621.6001f, 201.2f, 252.00003f), new(600.40015f, 204.40001f, 201.60007f),
                new(589.60016f, 204.40001f, 187.20007f), new(588.8002f, 204.40001f, 186f),
                new(582.8002f, 204.40001f, 170.8f), new(577.20013f, 204.40001f, 162f),
                new(508.79996f, 203.2f, 115.60005f), new(466f, 199.8f, 61.999977f),
                new(429f, 202.78256f, 37f), new(383.59998f, 216f, -1.199976f),
                new(380.39996f, 220.2f, -4.399976f), new(345.59998f, 215.8f, -17.599976f),
                new(338.80002f, 216.2f, -33.199924f), new(334.80002f, 216.40001f, -29.199924f),
                new(294.40002f, 211f, -17.599926f), new(172.40005f, 209.2f, -84.399994f),
                new(107.99998f, 213.2f, -116.8f), new(92.39998f, 216f, -122.79995f),
                new(28.800076f, 207.2f, -141.59995f), new(-4f, 206.53104f, -142f),
                new(-12.799999f, 207.2f, -222.40002f), new(-15f, 205.68298f, -250f),
                new(-34.4f, 205f, -290.39993f), new(-67.19995f, 204.8f, -333.2f),
                new(-161.60002f, 208.40001f, -425.6f), new(-163.20003f, 209.2f, -431.19995f),
                new(-166.79997f, 210f, -451.99997f), new(-167.19998f, 209.8f, -453.99997f),
                new(-174.39998f, 206.6f, -480.39996f), new(-228.79993f, 210.6f, -589.6f),
                new(-231.99992f, 202.8f, -613.2f), new(-232.39993f, 202f, -614.8f),
                new(-237.19992f, 199.2f, -620.4f), new(-268.8f, 200f, -683.19995f),
                new(-276.4f, 200f, -703.19995f), new(-282f, 200.76001f, -710f),
                new(-286f, 200.8f, -716.8f), new(-299.2f, 202.8f, -723.99994f),
                new(-304.8f, 202.8f, -726.8f), new(-320f, 200f, -734.39996f),
                new(-326.39996f, 200.8f, -740.39996f), new(-326.79996f, 200.8f, -741.19995f),
                new(-338f, 201.77095f, -771f), new(-356.79996f, 201f, -788f),
                new(-359f, 201.47807f, -792f), new(-366.39996f, 201.8f, -827.6f),
                new(-370.79996f, 201.6f, -858.4f), new(-371.19995f, 201.6f, -860f),
                new(-489.5999f, 201f, -977.60004f), new(-505.99994f, 200.40001f, -988f),
                new(-510f, 200.92842f, -1008f), new(-577.1f, 201f, -1009.3f),
            ];
            Assert.AreEqual(player.Position, approach[0]);
            Assert.IsLessThan(1f, Vector3.Distance(Npc(maw, 510142).Position, approach[^1]));
            var tracks = DescentWalk.CheckLegs(maw, [approach, approach.Reverse().ToArray()]);
            foreach (var sample in tracks[0])
            {
                h.MoveTo(sample);
                MapLinkManager.Instance.Worker(maw);
                Assert.IsNull(h.Client.PendingTransfer);
            }
            Assert.IsEmpty(player.InsideMapLinks);

            // The return walk ends when the player first crosses 108, before
            // reaching the centre of the arrival volume used by the floor check.
            foreach (var sample in tracks[1])
            {
                h.MoveTo(sample);
                MapLinkManager.Instance.Worker(maw);
                if (MapLinkManager.Contains(links[108], sample))
                    break;

                Assert.IsNull(h.Client.PendingTransfer);
                Assert.IsEmpty(player.InsideMapLinks);
            }
            Assert.IsNotNull(h.Client.PendingTransfer);
            h.Maps.MapLoaded(h.Client);
            h.Drain();
            Assert.AreEqual(1763u, player.MapContextId);
            Assert.IsTrue(player.MapChannel.IsSquadInstance);
            Assert.AreEqual(links[108].DestPosition, player.Position);
            Assert.IsTrue(player.InsideMapLinks.Contains(71));
            MapLinkManager.Instance.Worker(player.MapChannel);
            Assert.IsNull(h.Client.PendingTransfer);
        }

        // The Cato road connects across a break in the navmesh near Z = -396.
        // Follow the ramp up to the hub without going through waypoint 186.
        private static Vector3[] CatoToConnectionHub() =>
        [
            new(-248.42883f, 672.62f, -323.39874f), new(-259.59998f, 672.2f, -319.19998f),
            new(-273.99997f, 673.8f, -320.8f), new(-278.39996f, 674.4f, -322.8f),
            new(-282.8f, 674.60004f, -325.59998f), new(-284.39996f, 673.8f, -326.8f),
            new(-287.19998f, 672.60004f, -333.59998f), new(-290.8f, 674f, -344.4f),
            new(-291.19998f, 674.2f, -346.8f), new(-286.8f, 673.4f, -393.6f),
            new(-285.59998f, 673.2f, -395.2f), new(-284.9f, 672.85f, -397.1f),
            new(-282.8f, 672.2f, -404.4f), new(-281.19998f, 676f, -415.2f),
            new(-279.99997f, 676.8f, -418.4f), new(-278.39996f, 677.60004f, -421.6f),
            new(-273.59998f, 676.2f, -426.4f), new(-270.39996f, 675.8f, -426.8f),
            new(-255.99997f, 679.8f, -424f), new(-254.39996f, 681.8f, -421.2f),
            new(-251.59996f, 683.60004f, -407.6f), new(-253.19997f, 688f, -400.8f),
            new(-255.99997f, 690f, -399.2f), new(-268.79996f, 691.4f, -396.8f),
            new(-273.19995f, 694f, -397.2f), new(-275.59998f, 695.4f, -397.6f),
            new(-277.59998f, 697.8f, -400.8f), new(-280.39996f, 698.2f, -414.8f),
            new(-280.8f, 698.2f, -419.2f), new(-279.59998f, 702f, -462f),
            new(-277.19995f, 718.8f, -511.19995f), new(-276.79996f, 721.60004f, -518.8f),
            new(-273.59998f, 738.60004f, -579.6f), new(-273f, 737.2f, -590f),
            new(-288.39996f, 737.2f, -616f), new(-289.19998f, 737.2f, -616.8f),
            new(-306.8f, 737.2f, -628.8f), new(-354.8f, 737.2f, -649.6f),
            new(-365.98438f, 737.2f, -663.9922f),
        ];

        [TestMethod]
        [DoNotParallelize]
        public void FirstVisitAtDrillAllowsRecoveryAtLowerAndAWalkToDiscoverCato()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var player = h.Client.Player;
            var rows = h.World.TeleporterEntries.AsNoTracking()
                .Where(t => t.MapContextId == 2047 || t.Id == 418).ToArray();
            foreach (var row in rows.Where(t => (WaypointType)t.Type is WaypointType.Waypoint or WaypointType.Hospital))
            {
                var pad = new DynamicObject
                {
                    Position = row.Position, MapContextId = row.MapContextId, Comment = row.Description,
                    RuntimeMapChannel = row.MapContextId == 2047 ? map : null,
                    ObjectData = new WaypointInfo(row.Id, false, (WaypointType)row.Type)
                };
                if (row.MapContextId == 2047)
                    map.Teleporters.Add(row.Id, pad);
                h.Objects.Teleporters.Add(row.Id, pad);
            }

            // The retained Velon Hollow discovery cannot supply a Descent return.
            Assert.AreEqual(2136U, h.Objects.Teleporters[418].MapContextId);
            h.MoveTo(map.Teleporters[305].Position);
            foreach (var id in new uint[] { 418, 305 })
                player.GainedWaypoints.Add(new Rasa.Structures.Char.CharacterTeleporterEntry(player.Id, id, (byte)WaypointType.Waypoint));
            var choices = h.Objects.CreateListOfWaypoints(h.Client, WaypointType.Waypoint);
            Assert.AreEqual(305U, choices[2047].Waypoints.Single().WaypointId);

            var previous = Hospitals.IsOpen;
            try
            {
                Hospitals.Reset();
                Assert.IsFalse(h.World.MapMarkerEntries.Any(m => m.MapContextId == 2047 && m.MarkerType == MapMarkerType.SafeZone));
                Hospitals.IsOpen = _ => true;
                Assert.AreEqual(306U, Hospitals.AvailableTo(player, 2047).Single().TeleporterId);
                Hospitals.IsOpen = id => id != 306;
                Assert.AreEqual(304U, Hospitals.AvailableTo(player, 2047).Single().TeleporterId);
                Hospitals.IsOpen = id => id != 306 && id != 304;
                Assert.AreEqual(210U, Hospitals.AvailableTo(player, 2047).Single().TeleporterId);

                // Only Drill is closed. Recover at Lower without a prior local return pad.
                Hospitals.IsOpen = id => id != 306;
                player.State = CharacterState.Dead;
                PlayerDeath.ReviveMe(h.Client, null);
                Assert.AreNotEqual(CharacterState.Dead, player.State);
                var hospital = map.Teleporters[304].Position;
                Assert.AreEqual(hospital + Vector3.UnitY * GmMapCommands.PadHeight, player.Position);

                // Exit east, then climb the surveyed road via Kath. The shortest
                // navmesh path cuts across a steep section near (-270, 100).
                Vector3[] route =
                [
                    hospital, new(255.59998f, 331.4f, 15.199978f), new(263.19998f, 330.6f, 14.799976f),
                    new(263.99997f, 330.6f, 13.999977f), new(266.8f, 331.2f, 7.5999756f),
                    new(266.8f, 331.2f, 2.3999767f), new(261.19998f, 329.6f, -93.99992f),
                    .. DescentMalRoutesTests.ForkToLowerRoad().Reverse(),
                    .. DescentMalRoutesTests.KathToFork().Reverse(),
                    new(-250.39996f, 671, -304.39996f), CatoToConnectionHub()[0]
                ];
                var bend = DescentMalRoutesTests.SouthernBend();
                var tracks = DescentWalk.CheckLegs(map, [route, route.Reverse().ToArray(), bend.Reverse().ToArray(), bend]);
                var climb = DescentMalRoutesTests.CheckDetour(map, tracks[0], tracks[2]);
                DescentMalRoutesTests.CheckDetour(map, tracks[1], tracks[3]);
                Assert.IsLessThan(1.1f, Vector3.Distance(player.Position, climb[0]));
                foreach (var sample in climb)
                    h.MoveTo(sample);
                Assert.IsLessThan(2f, Vector3.Distance(player.Position, map.Teleporters[361].Position));
                Assert.IsFalse(player.GainedWaypoints.Any(w => w.WaypointId == 361));
                h.Objects.PlayerEnterWaypoint(map.Teleporters[361]);
                Assert.IsTrue(player.GainedWaypoints.Any(w => w.WaypointId == 361));
                Assert.IsNull(h.Client.PendingTransfer);
            }
            finally
            {
                Hospitals.IsOpen = previous;
                Hospitals.Reset();
            }
        }

        [TestMethod]
        [DataRow(186U)]
        [DataRow(361U)]
        [DoNotParallelize]
        public void EzekielsSampleSurvivesTheRefugeExitAndTravelViaDrill(uint destinationId)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var descent = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var links = h.World.MapLinkEntries.AsNoTracking().Where(l => l.Id == 820101 || l.Id == 820102)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);

            var refuge = PlateauInstanceMaps.ThroughTheDoor(h, 2156);
            var giver = Npc(refuge, 820044);
            AshenRuntime.SeedCompleted(h, 1552);
            Accept(h, giver, 1554);
            var player = h.Client.Player;
            Assert.AreEqual(1U, W.Held(h, 117042));
            var (_, leaveSanctuary) = DescentMalRoutesTests.LoadPassages(h, refuge, 942, 943);
            h.MoveTo(giver.Position);
            MapLinkManager.Instance.Worker(refuge);
            Assert.IsFalse(player.InsideMapLinks.Contains(820102));
            leaveSanctuary(943, 942);

            var exit = links[820102];
            var tunnel = refuge.Teleporters[942].Position;
            Assert.AreEqual(tunnel + Vector3.UnitY, player.Position);
            foreach (var sample in Track(refuge, tunnel, exit.Position))
            {
                h.MoveTo(sample);
                MapLinkManager.Instance.Worker(refuge);
                if (MapLinkManager.Contains(exit, sample)) break;
                Assert.IsNull(h.Client.PendingTransfer);
            }
            Assert.IsNotNull(h.Client.PendingTransfer);
            h.Maps.MapLoaded(h.Client);
            h.Drain();
            Assert.AreSame(descent, player.MapChannel);
            Assert.AreEqual(exit.DestPosition, player.Position);
            MapLinkManager.Instance.Worker(descent);
            Assert.IsNull(h.Client.PendingTransfer);
            W.Reload(h);
            Assert.AreEqual(1U, W.Held(h, 117042));
            Assert.IsEmpty(h.Manager.BuildStatusSnapshot(player)[1554].ObjectivesList.SelectMany(o => o.IndicatorList));

            foreach (uint id in new uint[] { 305, 186, 361 })
            {
                var row = h.World.TeleporterEntries.Single(t => t.Id == id && t.MapContextId == 2047);
                Assert.AreEqual((byte)WaypointType.Waypoint, row.Type);
                var pad = new DynamicObject
                {
                    Position = row.Position, Rotation = row.Rotation, MapContextId = row.MapContextId,
                    RuntimeMapChannel = descent, DynamicObjectType = DynamicObjectType.Waypoint,
                    ObjectData = new WaypointInfo(id, false, WaypointType.Waypoint)
                };
                descent.Teleporters.Add(id, pad);
                h.Objects.Teleporters.Add(id, pad);
            }
            foreach (var sample in Track(descent, exit.DestPosition, descent.Teleporters[305].Position))
            {
                h.MoveTo(sample);
                MapLinkManager.Instance.Worker(descent);
                Assert.IsNull(h.Client.PendingTransfer);
            }

            // Drill is available here. The destination must already be known.
            var select = new SelectWaypointPacket { MapInstanceId = 2047, WaypointId = destinationId };
            h.Objects.SelectWaypoint(h.Client, select);
            Assert.IsNull(h.Client.PendingTransfer);
            player.GainedWaypoints.Add(new Rasa.Structures.Char.CharacterTeleporterEntry(player.Id, destinationId, (byte)WaypointType.Waypoint));
            // Drill can fall to the Bane while its travel window is still open.
            var drill = (WaypointInfo)descent.Teleporters[305].ObjectData;
            drill.Contested = true;
            h.Objects.SelectWaypoint(h.Client, select);
            Assert.IsNull(h.Client.PendingTransfer, "Bane-held Drill must refuse departure.");
            Assert.AreEqual(1U, W.Held(h, 117042));
            drill.Contested = false;
            h.Objects.SelectWaypoint(h.Client, select);
            Assert.IsNotNull(h.Client.PendingTransfer);
            h.Objects.TeleportAcknowledge(h.Client);
            Assert.AreEqual(descent.Teleporters[destinationId].Position + Vector3.UnitY, player.Position);

            IReadOnlyList<Vector3> approach = null;
            if (destinationId == 361)
            {
                var route = CatoToConnectionHub();
                approach = DescentWalk.CheckLegs(descent, [route, route.Reverse().ToArray()])[0];
                // The waypoint delivers the player one metre above the pad.
                Assert.IsLessThan(2f, Vector3.Distance(player.Position, approach[0]));
                h.MoveTo(approach[0]);
            }
            var (walk, ride) = DescentMalRoutesTests.LoadPassages(h, descent, 363, 384, initialApproach: approach);
            ride(384, 363);
            var wormhole = h.World.TeleporterEntries.Single(t => t.Id == 406 && t.MapContextId == 2047);
            walk(wormhole.Position);
            Assert.IsLessThan(1f, Vector3.Distance(wormhole.Position, player.Position));
            Assert.AreEqual(1U, W.Held(h, 117042));
            if (destinationId == 361)
                Assert.IsFalse(player.GainedWaypoints.Any(w => w.WaypointId == 186));
            TakeGangusWormhole(h);
            W.Reload(h);
            Assert.AreEqual(1U, W.Held(h, 117042));

            static IReadOnlyList<Vector3> Track(MapChannel map, Vector3 start, Vector3 destination)
            {
                var path = map.NavMesh.FindPath(start, destination, out var complete);
                Assert.IsTrue(complete, $"No walk from {start} to {destination}");
                return DescentWalk.CheckLegs(map, [path.Prepend(start).ToArray()]).Single();
            }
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
            Assert.IsEmpty(h.Manager.BuildStatusSnapshot(h.Client.Player)[1554].ObjectivesList.SelectMany(o => o.IndicatorList));
            PlateauInstanceMaps.ThroughTheDoor(h, 2047);
            Assert.IsEmpty(h.Manager.BuildStatusSnapshot(h.Client.Player)[1554].ObjectivesList.SelectMany(o => o.IndicatorList));
            h.MoveTo(h.World.TeleporterEntries.Single(t => t.Id == 406).Position);
            var maw = TakeGangusWormhole(h);
            W.Reload(h);
            var officer = Npc(maw, chosen);
            var alternate = Npc(maw, other);
            var markers = h.Manager.BuildStatusSnapshot(h.Client.Player)[1554].ObjectivesList
                .ToDictionary(o => (uint)o.ObjectiveId, o => o.IndicatorList.Single());
            Assert.HasCount(2, markers);
            foreach (var (objective, npc) in new[] { (step, officer), (3 - step, alternate) })
            {
                var marker = markers[objective];
                Assert.AreEqual(2051U, marker.MapContextId);
                Assert.IsLessThan(.1f, Vector3.Distance(npc.Position, marker.Position));
            }
            Assert.AreEqual(1U, W.Held(h, 117042));
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1554, null, null));
            var route = chosen == 510142 ? MawApproaches()[0] : GangusToWelling();
            Assert.IsLessThan(.01f, Vector3.Distance(maw.Teleporters[346].Position, route[0]));
            var walks = DescentWalk.CheckLegs(maw, [route, route.Reverse().ToArray()]);
            foreach (var sample in walks[0])
                h.MoveTo(sample);

            Assert.IsLessThan(1f, Vector3.Distance(h.Client.Player.Position, officer.Position));
            Assert.AreEqual(1U, W.Held(h, 117042));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, officer.EntityId, 1554, 3 - step, 1));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, officer.EntityId, 1554, step, 2));
            // Talk moves onto the NPC. Keep the final client floor position instead.
            h.Drain();
            new NpcManager(h, h.Manager).RequestNpcConverse(h.Client,
                new RequestNPCConversePacket { EntityId = officer.EntityId });
            var conversation = h.Drain().OfType<ConversePacket>().Single().ConvoDataDict;
            PlateauCampResistanceTests.AssertHandInTopic(conversation, 1554, step);
            Assert.IsTrue(h.Manager.CompleteOfferedObjective(h.Client, officer.EntityId, 1554, step, 1));
            Assert.AreEqual(1, h.Drain().OfType<ObjectiveCompletedPacket>()
                .Count(packet => packet.MissionId == 1554 && packet.ObjectiveId == step));
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1554, step));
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
