using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Packets.MapChannel.Client;
using Rasa.Structures;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    [DoNotParallelize]
    public class DescentProtectorTests
    {
        [TestMethod]
        public void ChamberWaitsForThePuzzleAndRefillsOnlyAfterTheWholeGroupDies()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            h.Maps.UtcNow = () => h.UtcNow;
            h.Maps.SquadConfig = () => new Rasa.Config.SquadInstanceConfig { RespawnMinutes = 45 };
            DescentFortVirgilTests.Enter(h);
            var template = PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var pool = copy.SpawnPools.Single(p => p.DbId == 820054);
            Assert.AreEqual(new Vector3(244, 170.93f, -284), pool.Position);
            Assert.AreEqual(4, (int)pool.Radius);

            void Tick(int count, int elapsed = 1000)
            {
                h.MoveTo(new(232, 170.93f, -284));
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, elapsed);
                Assert.AreEqual(count, Alive(copy).Count(c => c.SpawnPool == pool));
                Assert.IsFalse(Alive(template).Any(c => c.SpawnPool?.DbId == 820054));
            }

            Tick(0);
            h.Client.Player.MissionHistory[1771] = MissionState.Completed;
            Tick(0);
            copy.Temple.Press(28420, h.Client.Player.EntityId);
            Assert.AreEqual(2, Alive(copy).Count(c => c.DbId == 820053 && c.SpawnPool == null));
            foreach (var sign in GrottoTemple.Solution.Take(5))
                copy.Temple.Press(sign.SignClass);
            Tick(0);
            copy.Temple.Press(28424);
            Tick(3);
            var group = Alive(copy).Where(c => c.SpawnPool == pool).ToArray();
            Assert.IsTrue(group.All(c => c.TargetCategory == TargetCategory.Hostile &&
                Vector3.Distance(pool.Position, c.Position) < 5));
            var elder = group.Single(c => c.DbId == 820054);
            Assert.AreEqual(25605U, (uint)elder.EntityClass);
            AshenScavengerTests.KillForGood(h, copy, elder);
            Tick(2);
            Assert.AreEqual(0L, pool.ClearedAtUtcMs);
            var guards = group.Where(c => c.DbId == 820053).ToArray();
            Assert.HasCount(2, guards);
            AshenScavengerTests.KillForGood(h, copy, guards[0]);
            h.UtcNow = h.UtcNow.AddMinutes(46);
            Tick(1, 120000);
            Assert.AreEqual(0L, pool.ClearedAtUtcMs);
            AshenScavengerTests.KillForGood(h, copy, guards[1]);
            Assert.IsTrue(pool.ClearedAtUtcMs > 0);

            // The existing Function shrine is above its base. Use it from the
            // floor on the approach, including a repeat after acquisition.
            var shrine = copy.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402);
            Assert.AreEqual(25817U, (uint)shrine.EntityClassId);
            Assert.AreNotSame(template.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402), shrine);
            var stand = new Vector3(254, 170.93f, -284);
            Assert.IsLessThan(6f, Vector3.Distance(stand, shrine.Position));
            h.MoveTo(stand);
            for (var i = 0; i < 2; i++)
            {
                h.Objects.RequestUseObjectPacket(h.Client, new RequestUseObjectPacket
                {
                    EntityId = shrine.EntityId, ActionId = ActionId.UseObject, ActionArgId = 6
                });
                ActorActionManager.Instance.DoWork(copy, 10001);
                Assert.AreEqual(1, h.Client.Player.Logos.Count(id => id == 402));
            }

            // Mission 1772 registers the group as a public spawn. Its own
            // cooldown runs from the last death, even in a squad instance.
            Assert.AreEqual(120000L, pool.RespawnTime);
            Assert.AreEqual(0L, pool.UpdateTimer);
            Tick(0, 119999);
            Tick(3, 1);
            Assert.AreEqual(0L, pool.ClearedAtUtcMs);
            Assert.AreEqual(1, Alive(copy).Count(c => c.SpawnPool == pool && c.DbId == 820054));
        }
    }
}
