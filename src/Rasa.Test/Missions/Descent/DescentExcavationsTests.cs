using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;
using Rasa.Packets.Mission.Server;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using P = Rasa.Test.Missions.Marshes.MarshesPreoDasTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentExcavationsTests
    {
        [TestMethod]
        public void CaveOffersAgainAfterTakingTheShaftBeforeAccepting()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var (_, ride) = DescentMalRoutesTests.LoadPassages(h, copy, 1000, 1003);
            void EnterCave()
            {
                h.Drain();
                var inside = new Vector3(311, 155, -33);
                h.MoveTo(inside);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, new(311, 161, -48), inside);
                Assert.AreEqual(1, h.Drain().OfType<DispenseRadioMissionPacket>().Count(p => p.MissionId == 1771));
            }
            EnterCave();
            h.MoveTo(new(140, 163.44f, -75));
            ride(1002, 1003);
            Assert.IsFalse(h.Client.Player.Missions.ContainsKey(1771));
            ride(1001, 1000);
            EnterCave();
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, 1771));
        }

        [TestMethod]
        public void NearbyMemberAtTheSameStepSharesSwitchesButClaimsSeparately()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            using var mate = new Mate(h, copy, new(250, 198, -171));
            mate.Client.MissionAreaService = new MissionAreaService(() => h.Manager);
            const uint mission = 1771;
            void Enter(Vector3 from, Vector3 to)
            {
                h.MoveTo(to);
                mate.Beside(to);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
                mate.Client.MissionAreaService.RecordAcceptedMovement(mate.Client, from, to);
            }
            Enter(new(250, 198, -171), new(250, 193, -156));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, mission));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(mate.Client, mission));
            Enter(new(214, 162, -14), new(184, 161, -19));
            Enter(new(60, 145, -136), new(60, 145, -130));
            Enter(new(10, 142, -114), new(11, 145, -125));
            Enter(new(90, 181, -190), new(105, 180, -177));
            Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(mission, 4));
            mate.Beside(new(115, 178, -158));
            P.Use(h, copy, P.SceneObject(h, copy, mission, "field"), 1);
            mate.Settle(copy);
            Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(mission, 5));
            h.MoveTo(new(114, 178, -141));
            mate.Use(copy, mate.SceneObject(mission, "targeting"), 1);
            mate.Settle(copy);
            Assert.IsTrue(copy.StalkersReprogrammed);
            Assert.IsTrue(h.Manager.TryCompleteRadioMission(mate.Client, mission, 1, null));
            Assert.IsTrue(h.Manager.TryCompleteRadioMission(h.Client, mission, 0, null));
            Assert.AreEqual(1U, mate.Held(120572));
            Assert.AreEqual(1U, W.Held(h, 120571));
        }

        [TestMethod]
        [DataRow(true, 0)]
        [DataRow(false, 1)]
        [DataRow(true, 2)]
        [DataRow(false, 3)]
        public void BothShaftsReachTheControlsAndPayOneRadioChoice(bool south, int choice)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            CompleteExcavations(h, south, choice);
        }

        internal static void CompleteExcavations(WildernessRuntimeTestHarness h, bool south, int choice)
        {
            var copy = h.Client.Player.MapChannel;
            const uint mission = 1771;
            void Enter(Vector3 from, Vector3 to)
            {
                h.MoveTo(to);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
            }
            void Active(uint id) => Assert.AreEqual(MissionObjectiveState.Incomplete,
                h.Client.Player.Missions[mission].Objectives[id].State, $"objective {id}");
            void Use(string role, uint argument = 1)
            {
                P.Use(h, copy, P.SceneObject(h, copy, mission, role), argument);
                P.Tick(h, copy, 250);
            }

            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, mission));
            Enter(new(250, 198, -171), new(250, 193, -156));
            Assert.IsTrue(h.Drain().OfType<DispenseRadioMissionPacket>().Any(p => p.MissionId == mission));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, mission));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, mission));
            Enter(new(311, 161, -48), new(311, 155, -33));
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, mission));
            Enter(new(90, 181, -190), new(105, 180, -177));
            Active(1);
            Enter(new(214, 162, -14), new(184, 161, -19));
            Active(3);
            Enter(new(60, 159, -136), new(60, 159, -130));
            Active(3);
            if (south)
                Enter(new(60, 145, -136), new(60, 145, -130));
            else
                Enter(new(60, 145, -87), new(59, 145, -81));
            Active(2);
            Enter(new(10, 142, -114), new(11, 145, -125));
            Active(6);
            Enter(new(90, 181, -190), new(105, 180, -177));
            Active(4);
            Use("targeting");
            Use("field", 3);
            Assert.IsNull(copy.Temple);
            Active(4);
            Assert.IsFalse(copy.StalkersReprogrammed);
            Use("field");
            Assert.IsNotNull(copy.Temple);
            Active(5);
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, mission, 0, null));
            var before = h.Context.ReadRewardTotals();
            Use("targeting");
            Assert.IsTrue(copy.StalkersReprogrammed);
            Assert.IsTrue(h.Manager.TryCompleteRadioMission(h.Client, mission, choice, null));
            W.Reload(h);
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, mission, choice, null));
            var after = h.Context.ReadRewardTotals();
            Assert.AreEqual(before.Credits + 10000, after.Credits);
            Assert.AreEqual(before.Experience + 150000, after.Experience);
            for (uint i = 0; i < 4; i++)
                Assert.AreEqual(i == choice ? 1U : 0U, W.Held(h, 120571 + i));
        }
    }
}
