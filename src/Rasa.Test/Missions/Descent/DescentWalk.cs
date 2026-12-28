using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.ClientData;
using Rasa.Managers;
using Rasa.Navigation;
using Rasa.Structures;
using Rasa.Test.Missions.Ashen;
using F = Rasa.Test.Missions.Marshes.MarshesClientFloorTests;

namespace Rasa.Test.Missions.Descent
{
    internal static class DescentWalk
    {
        internal static void CheckBothWays(MapChannel map, params Vector3[][] paths) =>
            CheckLegs(map, paths.SelectMany(path => new[] { path, path.Reverse().ToArray() }));

        internal static List<List<Vector3>> CheckLegs(MapChannel map, IEnumerable<Vector3[]> legs)
        {
            var zone = map.MapInfo.MapName;
            using var meshes = new MeshLibrary(F.ClientData(), F.MeshCsv());
            var geometry = MapGeometry.Load(Path.Combine(F.ClientData(), "maps", zone), meshes, 1);
            var files = NavMeshManager.LoadFiles(Path.Combine(F.RepositoryRoot(), "navmesh"), zone);
            Assert.IsNotNull(files.Cover, files.CoverError);
            Assert.IsNotNull(files.NavMesh, files.NavMeshError);
            map.Cover = files.Cover;
            map.NavMesh = files.NavMesh;

            var tracks = new List<List<Vector3>>();
            foreach (var leg in legs)
            {
                var samples = new List<Vector3>();
                var error = AshenFixBTests.ClientFloorLine(geometry, leg, leg[^1], halfWidth: .6f, track: samples, rampFoot: true);
                Assert.IsNull(error, $"{leg[0]} to {leg[^1]}: {error}");
                Assert.IsTrue(samples.Count >= 2);
                Assert.IsTrue(MovementChecks.IsSupported(map, samples[0]), $"No support at {samples[0]}");
                for (var i = 1; i < samples.Count; i++)
                {
                    Assert.IsTrue(MovementChecks.IsSupported(map, samples[i]), $"No support at {samples[i]}");
                    Assert.IsFalse(MovementChecks.ThroughGeometry(map.Cover, samples[i - 1], samples[i]),
                        $"Server collision from {samples[i - 1]} to {samples[i]}");
                }
                tracks.Add(samples);
            }
            return tracks;
        }
    }
}
