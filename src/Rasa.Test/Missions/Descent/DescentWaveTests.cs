using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentWaveTests
    {
        private static MissionLog Holding(MissionObjectiveState cover) =>
            new(1556, MissionState.Active, cover == MissionObjectiveState.Completed,
                new Dictionary<uint, MissionObjectiveLog> { [4] = new(4, cover, null, null) });

        [TestMethod]
        public void ReinforcementsRefillOnlyUntilTheLastRunnerTakesCover()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            var map = PlateauInstanceMaps.ThroughTheDoor(h, 2156);
            using var mate = new Mate(h, map, h.Client.Player.Position);
            var pools = map.SpawnPools.Where(p => p.DbId is >= 820046 and <= 820047).ToArray();
            Assert.HasCount(2, pools);
            foreach (var pool in pools)
            {
                Assert.AreEqual(SpawnPoolManager.ModeScripted, pool.Mode);
                Assert.AreEqual(30000L, pool.RespawnTime);
                foreach (var other in pools.Where(p => p != pool))
                    Assert.IsTrue(Vector3.Distance(pool.Position, other.Position) >= 60);
            }

            void Tick(int milliseconds, int expected)
            {
                h.UtcNow = h.UtcNow.AddMilliseconds(milliseconds);
                SpawnPoolManager.Instance.SpawnPoolWorker(map, milliseconds);
                Assert.AreEqual(expected, Alive(map).Count(c => pools.Contains(c.SpawnPool)));
                Assert.AreEqual(expected, pools.Sum(p => (int)p.AliveCreatures));
            }

            Tick(60000, 0);
            h.Client.Player.Missions[1556] = Holding(MissionObjectiveState.Inactive);
            Tick(1000, 2);
            Assert.IsFalse(h.Maps.MapChannelArray[2156].SpawnPools.Any(p => p.Woken));
            // Run past ten minutes without waking the pools again or forcing a respawn.
            for (int wave = 0; wave < 21; wave++)
            {
                foreach (var pool in pools)
                {
                    var soldier = Alive(map).Single(c => c.SpawnPool == pool);
                    Assert.AreEqual(820018U, soldier.DbId);
                    Assert.IsTrue(Vector3.Distance(soldier.Position, pool.Position) < 1);
                    h.MoveTo(soldier.Position);
                    AshenScavengerTests.KillForGood(h, map, soldier);
                }
                Tick(29999, 0);
                Tick(1, 2);
            }
            mate.Client.Player.Missions[1556] = Holding(MissionObjectiveState.Incomplete);
            h.Client.Player.Missions[1556] = Holding(MissionObjectiveState.Completed);
            Tick(1000, 2);
            mate.Client.Player.Missions[1556] = Holding(MissionObjectiveState.Completed);
            Tick(1000, 0);
            Assert.IsTrue(pools.All(p => !p.Woken));
            Tick(60000, 0);
            h.Client.Player.Missions[1556] = Holding(MissionObjectiveState.Incomplete);
            Tick(1000, 2);
            map.ClientList.Remove(h.Client);
            try
            {
                Tick(1000, 0);
            }
            finally
            {
                map.ClientList.Add(h.Client);
            }
            Tick(1000, 2);
            h.Client.Player.Missions.Remove(1556);
            Tick(1000, 0);
        }
    }
}
