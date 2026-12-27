using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.ClientData;
using Rasa.Test.Missions.Ashen;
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
        [TestMethod]
        public void BowersToSouthExcavationHasAWalkableRampInBothDirections()
        {
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", "adv_foreas_valverde_plateau_sanctusgrotto"), meshes, 1);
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
            var start = 0;
            var samples = new List<Vector3>();
            foreach (var end in new[] { 1, 4, 7, 8, 9, 12, 15, 18, 19, 23, 34, 37, 38, 42, 43, 44, 54, 56, 61, 64 })
            {
                var leg = route[start..(end + 1)];
                Check(leg);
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
                Assert.IsFalse(pads.Any(p => p.Id != 1002 && Vector3.Distance(at, p.Position) < 2), $"Unexpected passage at {at}");
            }

            void Check(Vector3[] leg)
            {
                var error = AshenFixBTests.ClientFloorLine(geometry, leg, leg[^1], halfWidth: .6f, track: samples, rampFoot: true);
                Assert.IsNull(error, $"{leg[0]} to {leg[^1]}: {error}");
            }
        }
    }
}
