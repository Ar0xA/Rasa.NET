using System;
using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Services.Preloader.Missions.Descent;
using Rasa.Structures;
using Rasa.Structures.Char;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using E = Rasa.Test.Missions.Marshes.MarshesEscortsTests;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentRaceTests
    {
        private static MapChannel Enter(WildernessRuntimeTestHarness h)
        {
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2156);
            return PlateauInstanceMaps.ThroughTheDoor(h, 2156);
        }

        internal static void CompleteLeadIn(WildernessRuntimeTestHarness h, Client client, uint prior)
        {
            using var unit = h.CreateChar();
            unit.ExecuteTransaction(() => unit.CharacterMissions.Runtime.Add(new CharacterMissionHistoryEntry
            {
                CharacterId = client.Player.Id, MissionId = prior, AssignmentGeneration = 1,
                AssignmentId = Guid.NewGuid().ToString("N"), ContentRevision = DescentMissionDataV1.Revision,
                CompletedAtUtc = h.UtcNow, RewardedAtUtc = h.UtcNow, Rewarded = true,
                Outcome = (uint)MissionState.Completed
            }));
            MissionJournalAdapter.ApplyHistory(client.Player, unit.CharacterMissions.Runtime.History(client.Player.Id));
        }

        private static void CheckDrill(MapChannel map, UseObjectState expected)
        {
            MapUsables.UpdateRefugeDrill(map);
            Assert.AreEqual(expected, MapUsables.StateOf(map, MapUsables.Find(134419591462928)));
        }

        [TestMethod]
        [DataRow(1553U, 0)]
        [DataRow(1558U, 3)]
        public void EitherLeadInAllowsOneTimedRace(uint prior, int choice)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var hatch = Npc(map, 820043);
            var ezekiel = Npc(map, 820044);
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, hatch, 1552));
            CompleteLeadIn(h, h.Client, prior);
            uint[] modules = { 123277, 123162, 123262, 123002 };
            CollectionAssert.AreEqual(modules, W.Offer(h, hatch, 1552).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            var due = h.UtcNow.AddMinutes(30);
            Accept(h, hatch, 1552);
            E.Tick(h, map, 250);
            E.Tick(h, map, 250);
            var escort = E.Follower(h, map, 1552, "hatch");
            Assert.IsFalse(MissionNpcVisibility.IsShownTo(h.Client, hatch, h.Manager));
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, escort, h.Manager));
            Assert.AreEqual(hatch.DbId, escort.DbId);
            Assert.AreEqual(1938U, (uint)escort.Npc.NpcPackageId);
            foreach (var landing in new[] { new Vector3(-29, 10.96f, 47), new Vector3(-67, 11, 56) })
            {
                Assert.AreEqual(false, map.NavMesh.Connected(escort.Position, landing));
                h.MoveTo(landing);
                E.Tick(h, map, 250);
                Assert.IsLessThan(6f, Vector3.Distance(escort.Position, landing));
                Assert.AreSame(escort, E.Follower(h, map, 1552, "hatch"));
            }
            CheckDrill(map, UseObjectState.TsState1);
            var before = h.Context.ReadRewardTotals();
            h.UtcNow = h.UtcNow.AddMinutes(20);
            W.Reload(h);
            using (var unit = h.CreateChar())
                Assert.AreEqual(due, unit.CharacterMissionDeadlines.Get(h.Client.Player.Id, 1552).DueAtUtc);
            h.UtcNow = due.AddMilliseconds(-1);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.AreEqual(MissionState.Active, h.Client.Player.Missions[1552].State);
            h.UtcNow = due;
            h.Manager.EvaluateDeadlines(h.Client);
            E.Tick(h, map, 250);
            Assert.AreEqual(MissionState.Failed, h.Client.Player.Missions[1552].State);
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, hatch, h.Manager));
            Assert.AreEqual(before, h.Context.ReadRewardTotals());
            CheckDrill(map, UseObjectState.TsState0);
            Assert.IsTrue(h.Manager.TryClear(h.Client, 1552));
            Accept(h, hatch, 1552);
            CheckDrill(map, UseObjectState.TsState1);
            h.MoveTo(ezekiel.Position);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, ezekiel.EntityId, 1552, 1, 2));
            Talk(h, ezekiel, 1552, 1);
            E.Tick(h, map, 250);
            CheckDrill(map, UseObjectState.TsState0);
            Assert.IsFalse(Alive(map).Any(c => c.SpawnPool?.ScenarioMissionId == 1552));
            Assert.IsTrue(MissionNpcVisibility.IsShownTo(h.Client, hatch, h.Manager));
            h.UtcNow = h.UtcNow.AddHours(1);
            h.Manager.EvaluateDeadlines(h.Client);
            Assert.IsTrue(h.Client.Player.Missions[1552].Completeable);
            FailedTurnInPaysNothing(h, ezekiel, 1552, choice);
            W.CompleteAndCheckReward(h, ezekiel, 1552, choice, 0, 9600);
            Assert.AreEqual(1U, W.Held(h, modules[choice]));
            Assert.IsFalse(PlateauRetreadCampTests.Offers(h, hatch, 1552));
        }

        [TestMethod]
        public void OnlyTheLastRunnerReleasesTheDrillInTheirCopy()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var hatch = Npc(map, 820043);
            using var mate = new Mate(h, map, hatch.Position);
            CompleteLeadIn(h, h.Client, 1553);
            CompleteLeadIn(h, mate.Client, 1558);
            Accept(h, hatch, 1552);
            mate.Accept(hatch, 1552);
            mate.Settle(map);
            CheckDrill(map, UseObjectState.TsState1);
            Assert.AreEqual(UseObjectState.TsState0, MapUsables.StateOf(h.Maps.MapChannelArray[2156], MapUsables.Find(134419591462928)));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1552));
            mate.Settle(map);
            CheckDrill(map, UseObjectState.TsState1);
            Assert.IsTrue(h.Manager.TryAbandon(mate.Client, 1552));
            mate.Settle(map);
            CheckDrill(map, UseObjectState.TsState0);
        }
    }
}
