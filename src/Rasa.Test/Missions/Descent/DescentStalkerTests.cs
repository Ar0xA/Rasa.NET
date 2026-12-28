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
    public class DescentStalkerTests
    {
        private static MissionLog Excavation(MissionObjectiveState console, uint generation = 1) =>
            new(1771, MissionState.Active, console == MissionObjectiveState.Completed,
                new Dictionary<uint, MissionObjectiveLog>
                {
                    [4] = new(4, MissionObjectiveState.Completed, null, null),
                    [5] = new(5, console, null, null)
                }, "excavation", generation, "test");

        [TestMethod]
        public void ReturningSquadMemberRestoresAccessButDoesNotSolveThePuzzle()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            Assert.IsNull(copy.Temple);
            using var mate = new Mate(h, copy, h.Client.Player.Position);
            Assert.IsFalse(copy.StatueField.IsDestroyed);
            mate.Client.Player.MissionHistory[1771] = MissionState.Completed;
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            Assert.IsNotNull(copy.Temple);
            Assert.IsFalse(copy.StalkersReprogrammed);
            Assert.IsFalse(copy.Temple.Solved);
            Assert.IsTrue(copy.StatueField.IsDestroyed);
            Assert.AreEqual(GrottoTemple.Input.Correct, copy.Temple.Press(28419));
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            Assert.AreEqual(1, copy.Temple.Progress);
        }

        [TestMethod]
        public void ShutdownAndPuzzleProgressBelongToOneSquadCopy()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            var template = PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var log = Excavation(MissionObjectiveState.Incomplete);
            h.Client.Player.Missions[1771] = log;
            Assert.IsNull(copy.Temple);
            Assert.IsNull(template.StatueField);
            Assert.IsNull(template.CavernDoor);
            GrottoTemple.Place(copy);
            Assert.AreEqual(2, ForceFields.OnMap(copy).Count);
            void Check(ForceFields.Field gate, Vector3 from, Vector3 to, bool closed)
            {
                Assert.IsFalse(ForceFields.MayShoot(gate, h.Client.Player));
                Assert.AreEqual(closed, ForceFields.StopsPlayer(copy, from, to));
                Assert.AreEqual(closed, ForceFields.StopsPlayer(copy, to, from));
                Assert.AreSame(closed ? gate : null, ForceFields.Between(copy, from, to));
                Assert.IsFalse(ForceFields.StopsPlayer(template, from, to));
            }
            void Field(bool closed)
            {
                Check(copy.StatueField, new(-4, 176, -56), new(-8, 177, -54), closed);
                // The valley route crosses near the southern edge of the barrier.
                Check(copy.StatueField, new(-5.6676f, 175.503f, -57.0992f), new(-6.4109f, 176.0091f, -56.4302f), closed);
            }
            void Door(bool closed) => Check(copy.CavernDoor, new(186, 173, -286), new(191, 173, -286), closed);
            Field(true);
            Door(true);
            GrottoTemple.ApplyShutdown(template, log);
            Assert.IsNull(template.Temple);
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            var puzzle = copy.Temple;
            Field(false);
            Door(true);
            Assert.IsNotNull(puzzle);
            Assert.IsFalse(copy.StalkersReprogrammed);
            Assert.AreEqual(GrottoTemple.Input.Ignored, puzzle.Press(10202));
            Assert.AreEqual(GrottoTemple.Input.Correct, puzzle.Press(28419));
            Assert.AreEqual(GrottoTemple.Input.Ignored, puzzle.Press(28419));
            Assert.AreEqual(GrottoTemple.Input.Wrong, puzzle.Press(28422));
            Assert.AreEqual(0, puzzle.Progress);
            foreach (uint sign in new uint[] { 28419, 28420, 28421, 28422, 28423 })
            {
                Assert.AreEqual(GrottoTemple.Input.Correct, puzzle.Press(sign));
                GrottoTemple.ApplyShutdown(copy, log);
                Assert.AreSame(puzzle, copy.Temple);
                Assert.IsFalse(puzzle.Solved);
                Door(true);
            }
            h.Client.Player.Missions.Remove(1771);
            Assert.AreEqual(GrottoTemple.Input.Solved, copy.Temple.Press(28424));
            Assert.AreEqual(GrottoTemple.Input.Ignored, copy.Temple.Press(28424));
            Assert.IsTrue(puzzle.Solved);
            Door(false);
            Assert.AreEqual(UseObjectState.DoorStateOpen, ForceFields.StateOf(copy.CavernDoor));
        }

        [TestMethod]
        public void CommittedConsoleSurvivesClaimBeforeFirstSpawnTick()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var missions = h.Client.Player.Missions;
            missions[1771] = Excavation(MissionObjectiveState.Incomplete, 2);
            var stale = Excavation(MissionObjectiveState.Completed);
            var committed = Excavation(MissionObjectiveState.Completed, 2);
            Assert.IsFalse(MissionStatePublication.Converge(h.Client, new[] { committed, stale }));
            Assert.IsTrue(MissionStatePublication.Converge(h.Client, new[] { committed }, apply: false));
            Assert.IsFalse(copy.StalkersReprogrammed);
            Assert.IsFalse(copy.SpawnPools.Any(p => p.DbId is 820048 or 820049 && p.Woken));

            Assert.IsTrue(MissionStatePublication.Converge(h.Client, new[] { committed }));
            Assert.IsTrue(copy.StalkersReprogrammed);
            missions[1771].State = MissionState.Completed;
            h.UtcNow = h.UtcNow.AddSeconds(1);
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            var walkers = Alive(copy).Where(c => c.SpawnPool?.DbId is 820048 or 820049).ToArray();
            Assert.HasCount(4, walkers);
            Assert.AreEqual(2, walkers.Count(c => c.DbId == 820048 && c.TargetCategory == TargetCategory.Friendly));
            Assert.AreEqual(2, walkers.Count(c => c.DbId != 820048 && c.TargetCategory == TargetCategory.Hostile));
        }

        [TestMethod]
        public void ConsoleRetargetsOnlyThisSquadsStalkersIncludingLaterSpawns()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            var template = PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            using var mate = new Mate(h, copy, h.Client.Player.Position);
            var pools = copy.SpawnPools.Where(p => p.DbId is 820048 or 820049).ToArray();
            Assert.HasCount(2, pools);
            Assert.IsTrue(Vector3.Distance(pools[0].Position, pools[1].Position) > 60);
            void Tick(int ms)
            {
                h.UtcNow = h.UtcNow.AddMilliseconds(ms);
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, ms);
            }
            Creature[] Machines() => Alive(copy).Where(c => pools.Contains(c.SpawnPool)).ToArray();
            Tick(120000);
            Assert.IsEmpty(Machines());
            h.Client.Player.Missions[1771] = Excavation(MissionObjectiveState.Incomplete);
            Tick(1000);
            Assert.HasCount(4, Machines());
            Assert.IsTrue(Machines().All(c => c.TargetCategory == TargetCategory.Hostile));
            void ClearWest()
            {
                foreach (var walker in Machines().Where(c => c.SpawnPool.DbId == 820049))
                {
                    h.MoveTo(walker.Position);
                    AshenScavengerTests.KillForGood(h, copy, walker);
                }
            }
            for (int wave = 0; wave < 6; wave++)
            {
                ClearWest();
                Tick(119999);
                Assert.HasCount(2, Machines());
                Tick(1);
                Assert.HasCount(4, Machines());
                Assert.IsTrue(Machines().All(c => c.TargetCategory == TargetCategory.Hostile));
            }
            var survivor = Machines().Single(c => c.SpawnPool.DbId == 820048 && c.DbId == 820048);
            survivor.Attributes[Attributes.Health].Current -= 100;
            var health = survivor.Attributes[Attributes.Health].Current;
            ClearWest();
            mate.Client.Player.Missions[1771] = Excavation(MissionObjectiveState.Completed);
            Tick(1000);
            Assert.AreEqual(TargetCategory.Friendly, survivor.TargetCategory);
            Assert.AreEqual(health, survivor.Attributes[Attributes.Health].Current);
            Assert.IsFalse(template.StalkersReprogrammed);
            Assert.IsFalse(template.SpawnPools.Any(p => p.Woken && p.DbId is 820048 or 820049));
            mate.Client.Player.Missions.Remove(1771);
            h.Client.Player.Missions.Remove(1771);
            Tick(118999);
            Assert.HasCount(2, Machines());
            Tick(1);
            Assert.HasCount(4, Machines());
            foreach (var pool in pools)
            {
                var stalker = Machines().Single(c => c.SpawnPool == pool && c.DbId == 820048);
                var enemy = Machines().Single(c => c.SpawnPool == pool && c.DbId != 820048);
                Assert.AreEqual(TargetCategory.Friendly, stalker.TargetCategory);
                Assert.AreEqual(TargetCategory.Hostile, enemy.TargetCategory);
                h.MoveTo(stalker.Position);
                Assert.AreEqual(enemy.EntityId, BehaviorManager.FindAttackableInRange(copy, stalker, 18));
            }
        }
    }
}
