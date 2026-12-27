using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;
using Rasa.Managers;
using Rasa.Structures;
using P = Rasa.Test.Missions.Marshes.MarshesPreoDasTests;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentPowerGrabTests
    {
        private static MapChannel Enter(WildernessRuntimeTestHarness h)
        {
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            return PlateauInstanceMaps.ThroughTheDoor(h, 2163);
        }

        [TestMethod]
        public void DifferentDevicesSurviveReloadAndResetOnAbandon()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var copy = Enter(h);
            var scout = Npc(copy, 820042);
            Accept(h, scout, 1502);
            DynamicObject Actor(string role) => P.SceneObject(h, copy, 1502, role);
            void Use(DynamicObject device, uint argument = 1)
            {
                P.Use(h, copy, device, argument);
                P.Tick(h, copy, 250);
            }

            var third = Actor("device-3");
            Use(third, 3);
            Shoot(h, copy, Actor("generator-3"), 200);
            P.Tick(h, copy, 250);
            Assert.AreEqual((UseObjectState)186, Actor("generator-3").StateId);
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1502, 4));
            Use(third);
            Use(third);
            Use(Actor("device-1"));
            P.ReloadAndRecover(h, copy);
            PlateauInstanceMaps.ThroughTheDoor(h, 2047);
            copy.HeldUntil = 0;
            Assert.IsTrue(h.Maps.CloseSquadInstance(copy));
            copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            h.Manager.Scenes.Resume(h.Client);
            h.Drain();
            scout = Npc(copy, 820042);
            foreach (var site in new uint[] { 1, 2, 3 })
            {
                var open = site == 2;
                Assert.AreEqual(open ? MissionObjectiveState.Incomplete : MissionObjectiveState.Completed, Objective(h, 1502, site + 1));
                Assert.AreEqual((UseObjectState)(open ? 186 : 2), Actor($"generator-{site}").StateId);
            }
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1502, 1));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1502));
            h.Drain();
            P.Tick(h, copy, 250);
            Accept(h, scout, 1502);
            P.Tick(h, copy, 250);
            foreach (var site in new uint[] { 2, 3, 1 })
            {
                Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1502, site + 1));
                Assert.AreEqual((UseObjectState)186, Actor($"generator-{site}").StateId);
                Use(Actor($"device-{site}"));
                Assert.AreEqual(site == 1, h.Client.Player.Missions[1502].Completeable);
            }
            FullBagWaits(h, scout, 1502, 0, 3869);
            FailedTurnInPaysNothing(h, scout, 1502, 0);
            W.CompleteAndCheckReward(h, scout, 1502, 0, 150000, 7200);
        }

        [TestMethod]
        public void LateSquadMemberOnlySharesSubsequentDetonations()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var copy = Enter(h);
            var scout = Npc(copy, 820042);
            Accept(h, scout, 1502);
            using var mate = new Mate(h, copy, scout.Position + new Vector3(0, 0, 2));
            for (var site = 1; site <= 3; site++)
            {
                P.Use(h, copy, P.SceneObject(h, copy, 1502, $"device-{site}"), 1);
                mate.Settle(copy);
                if (site == 1)
                    mate.Accept(scout, 1502);
            }
            Assert.IsTrue(h.Client.Player.Missions[1502].Completeable);
            Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(1502, 2));
            Assert.AreEqual(MissionObjectiveState.Completed, mate.Of(1502, 3));
            Assert.AreEqual(MissionObjectiveState.Completed, mate.Of(1502, 4));
            Assert.IsFalse(mate.Client.Player.Missions[1502].Completeable);
            mate.Use(copy, mate.SceneObject(1502, "device-1"), 1);
            Assert.IsTrue(mate.Client.Player.Missions[1502].Completeable);
        }

        private static void Shoot(WildernessRuntimeTestHarness harness, MapChannel map, DynamicObject obj, int damage)
        {
            P.Steady(harness);
            harness.MoveTo(obj.Position + new Vector3(0, 0, 3));
            var action = new ActionData(harness.Client.Player, ActionId.WeaponAttack, 133, 0) { TargetId = obj.EntityId };
            MissileManager.Instance.MissileLaunch(map, action, damage);
            MissileManager.Instance.DoWork(map, 1000);
            harness.Manager.Scenes.Tick(map);
            harness.Drain();
        }
    }
}
