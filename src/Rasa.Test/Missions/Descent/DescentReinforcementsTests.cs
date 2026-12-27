using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using E = Rasa.Test.Missions.Marshes.MarshesEscortsTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentReinforcementsTests
    {
        [TestMethod]
        public void DeadlineStartsAtShawAndReleasesBothSoldiers()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var maddox = Npc(map, 820024);
            CollectionAssert.AreEqual(new uint[] { 123167, 123202, 123177, 123182 },
                W.Offer(h, maddox, 1461).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            Accept(h, maddox, 1461);
            h.UtcNow = h.UtcNow.AddMinutes(15);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Active, h.Client.Player.Missions[1461].State);
            Talk(h, Npc(map, 820032), 1461, 3);
            var due = h.UtcNow.AddMinutes(10);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            var before = h.Context.ReadRewardTotals();
            W.Reload(h);
            using (var unit = h.CreateChar())
                Assert.AreEqual(due, unit.CharacterMissionDeadlines.Get(h.Client.Player.Id, 1461).DueAtUtc);
            h.UtcNow = due.AddMilliseconds(-1);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Active, h.Client.Player.Missions[1461].State);
            h.UtcNow = due;
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Failed, h.Client.Player.Missions[1461].State);
            E.Tick(h, map, 250);
            Assert.IsFalse(Alive(map).Any(c => c.DbId is 820034 or 820035));
            Assert.AreEqual(before, h.Context.ReadRewardTotals());
            Assert.IsTrue(h.Manager.TryClear(h.Client, 1461));
            Accept(h, maddox, 1461);
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1461, 3));
        }

        [TestMethod]
        public void OnlyShawDispatchesTheUnitAndRichardsonPaysOnce()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var maddox = Npc(map, 820024);
            var shaw = Npc(map, 820032);
            var richardson = Npc(map, 820033);
            void EnterPerimeter()
            {
                var point = richardson.Position;
                h.MoveTo(point);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, point + new Vector3(0, 0, 8), point);
            }

            Accept(h, maddox, 1461);
            EnterPerimeter();
            Assert.IsFalse(h.Client.Player.Missions[1461].Completeable);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, richardson.EntityId, 1461, 3, 1));
            Talk(h, shaw, 1461, 3);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1461, 5));
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1461, 6));
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1461, 2));
            W.Reload(h);
            E.Tick(h, map, 250);
            var unit = new[] { E.Follower(h, map, 1461, "infantry"), E.Follower(h, map, 1461, "shotgunner") };
            E.WalkTo(h, map, richardson.Position, new(), unit, arrival: 6, stride: 1);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            Assert.IsNull(E.SceneCreature(h, map, 1461, "infantry"));
            Assert.IsNull(E.SceneCreature(h, map, 1461, "shotgunner"));
            Assert.IsTrue(h.Client.Player.Missions[1461].Completeable);
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, shaw.EntityId, 1461, 0));
            W.CompleteAndCheckReward(h, richardson, 1461, 0, 130000, 6900);
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, richardson.EntityId, 1461, 0));
        }

        [TestMethod]
        public void AbandonAndRetryLeaveTheOtherUnitInPlace()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = DescentFortVirgilTests.Enter(h);
            var maddox = Npc(map, 820024);
            var shaw = Npc(map, 820032);
            var other = h.Context.CreateAdditionalClient(2, manager: h.Manager);
            CellManager.Instance.RemoveFromWorld(other);
            other.Player.MapChannel.ClientList.Remove(other);
            other.Player.MapChannel = other.Player.RuntimeMapChannel = map;
            other.Player.MapContextId = 2047;
            map.ClientList.Add(other);
            other.SetWorldPosition(maddox.Position, 0);
            CellManager.Instance.AddToWorld(other);
            foreach (var client in new[] { h.Client, other })
            {
                client.SetWorldPosition(maddox.Position, 0);
                CellManager.Instance.UpdateVisibility(client);
                Assert.IsTrue(h.Manager.AcceptOfferedMission(client, maddox.EntityId, 1461));
                client.SetWorldPosition(shaw.Position, 0);
                CellManager.Instance.UpdateVisibility(client);
                Assert.IsTrue(h.Manager.CompleteOfferedObjective(client, shaw.EntityId, 1461, 3, 1));
            }

            void Check(int mine)
            {
                E.Tick(h, map, 250);
                E.Tick(h, map, 250);
                var soldiers = Alive(map).Where(c => c.DbId is 820034 or 820035).ToArray();
                Assert.AreEqual(mine, soldiers.Count(c => c.SpawnPool.FollowOwnerCharacterId == h.Client.Player.Id));
                Assert.AreEqual(2, soldiers.Count(c => c.SpawnPool.FollowOwnerCharacterId == other.Player.Id));
                Assert.AreSame(shaw, Npc(map, 820032));
            }
            Check(2);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1461));
            Check(0);
            Assert.IsTrue(h.Manager.TryClear(h.Client, 1461));
            Accept(h, maddox, 1461);
            Talk(h, shaw, 1461, 3);
            Check(2);
        }
    }
}
