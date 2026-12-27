using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentAlbrightTests
    {
        [TestMethod]
        public void RogersSendsThePlayerToAlbrightAndOnlyDockeryTakesTheLetter()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            Accept(h, Npc(outside, 820033), 1528);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            h.Client.MissionAreaService.RecordArrival(h.Client);
            var kayle = Npc(copy, 820036);
            var rogers = Npc(copy, 820040);
            var albright = Npc(copy, 820041);
            var dockery = Npc(copy, 820037);
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, rogers.EntityId, 1503));
            Talk(h, kayle, 1528, 2);
            W.CompleteAndCheckReward(h, kayle, 1528, null, 75000, 4800);

            CollectionAssert.AreEqual(new uint[] { 18288, 12075, 11937, 12123 },
                W.Offer(h, rogers, 1503).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            Accept(h, rogers, 1503);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1503));
            Accept(h, rogers, 1503);
            var previous = albright.Position + Vector3.UnitX * 8;
            for (int step = 7; step >= 4; step--)
            {
                var point = albright.Position + Vector3.UnitX * step;
                h.MoveTo(point);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, previous, point);
                if (step > 5)
                    Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1503, 1));
                previous = point;
            }
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1503, 1));
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, albright.EntityId, 1504));
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, rogers.EntityId, 1503, 0));
            FailedTurnInPaysNothing(h, albright, 1503, 0);
            W.CompleteAndCheckReward(h, albright, 1503, 0, 150000, 7200);
            Assert.AreEqual(1U, W.Held(h, 18288));

            Accept(h, albright, 1504);
            Assert.AreEqual(1U, W.Held(h, 111175));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1504));
            Assert.AreEqual(0U, W.Held(h, 111175));
            Accept(h, albright, 1504);
            W.Reload(h);
            Assert.AreEqual(1U, W.Held(h, 111175));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, kayle.EntityId, 1504, 1, 1));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, dockery.EntityId, 1504, 1, 2));
            Assert.AreEqual(1U, W.Held(h, 111175));
            Talk(h, dockery, 1504, 1);
            Assert.AreEqual(0U, W.Held(h, 111175));
            W.Reload(h);
            FailedTurnInPaysNothing(h, dockery, 1504, null);
            W.CompleteAndCheckReward(h, dockery, 1504, null, 75000, 4800);
            Assert.AreEqual(3U, W.Held(h, 111234));
            Assert.AreEqual(3U, W.Held(h, 118816));
            Assert.AreEqual(6U, W.Held(h, 111020));
            Assert.AreEqual(6U, W.Held(h, 45448));
        }
    }
}
