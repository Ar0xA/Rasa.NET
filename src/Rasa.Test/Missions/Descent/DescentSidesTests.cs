using Rasa.Test.Missions.Ashen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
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
            PlateauInstanceMaps.ThroughTheDoor(h, 2047);
            PlateauInstanceMaps.LoadMap(h, 2051);
            var maw = PlateauInstanceMaps.ThroughTheDoor(h, 2051);
            W.Reload(h);
            var officer = Npc(maw, chosen);
            var alternate = Npc(maw, other);
            Assert.AreEqual(1U, W.Held(h, 117042));
            Assert.IsFalse(h.Manager.TryCompleteRadioMission(h.Client, 1554, null, null));
            h.MoveTo(officer.Position);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, officer.EntityId, 1554, 3 - step, 1));
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, officer.EntityId, 1554, step, 2));
            Talk(h, officer, 1554, step);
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
