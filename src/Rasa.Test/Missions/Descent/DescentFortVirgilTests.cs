using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Packets.MapChannel.Client;
using Rasa.Packets.Mission.Server;
using Rasa.Structures;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesFalconHoldTests;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using static Rasa.Test.Missions.Plateau.PlateauCampResistanceTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentFortVirgilTests
    {
        private static readonly Vector3 Wormhole = new(-349.69f, 713.75f, -741.15f);

        internal static MapChannel Enter(WildernessRuntimeTestHarness h) =>
            EnterAt(h, PlateauInstanceMaps.LoadMap(h, 2047), Wormhole);

        private static MapChannel EnterAt(WildernessRuntimeTestHarness h, MapChannel map, Vector3 start)
        {
            var client = h.Client;
            CellManager.Instance.RemoveFromWorld(client);
            client.Player.MapChannel.ClientList.Remove(client);
            client.Player.MapChannel = map;
            client.Player.RuntimeMapChannel = map;
            client.Player.MapContextId = map.MapInfo.MapContextId;
            map.ClientList.Add(client);
            h.MoveTo(start);
            CellManager.Instance.AddToWorld(client);
            h.Drain();
            return map;
        }

        [TestMethod]
        [DoNotParallelize]
        public void TwinPillarsThroughDivideOffersTheRosterOnFirstDescentArrival()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var divide = PlateauInstanceMaps.LoadMap(h, 1148);
            var descent = LoadDescentWormhole(h, divide);
            var links = h.World.MapLinkEntries.Where(l => l.MapContextId == 1220 || l.MapContextId == 1148)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);

            var client = h.Client;
            var pillars = h.World.TeleporterEntries.Single(t => t.Id == 51 && t.MapContextId == 1220).Position;
            var approach = h.Map.NavMesh.FindPath(pillars, links[10].Position, out var reachesGate).Prepend(pillars).ToArray();
            Assert.IsTrue(reachesGate);
            // Skirt the sill and the two sides of the base exit before descending to the road.
            for (int i = 0; i < approach.Length; i++)
            {
                var point = approach[i];
                if (point.X is > -110 and < -107) approach[i].Z -= 6;
                if (point.X is > -34 and < -29) approach[i].Z -= 4;
                if (point.X is > -15 and < -11) approach[i].Z += 6;
                if (point.X is > 31 and < 36) approach[i].Z += 2;
            }
            foreach (var sample in CheckApproach(h, h.Map, approach))
            {
                h.MoveTo(sample);
                MapLinkManager.Instance.Worker(h.Map);
                if (MapLinkManager.Contains(links[10], sample))
                    break;
                Assert.IsNull(client.PendingTransfer, $"Unexpected Wilderness transfer at {sample}");
            }
            Assert.IsNotNull(client.PendingTransfer);
            Assert.AreEqual(links[10].DestPosition, client.PendingTransfer.DestinationPosition);
            h.Maps.MapLoaded(client);
            Assert.AreSame(divide, client.Player.MapChannel);
            Assert.IsTrue(client.Player.InsideMapLinks.Contains(1));
            var start = client.Player.Position;
            var target = divide.Teleporters[343].Position;
            var route = divide.NavMesh.FindPath(start, target, out var complete).Prepend(start).ToArray();
            Assert.IsTrue(complete);

            // The shortest path clips knee-high obstacles on the ridge and at the base entrance.
            for (int i = 0; i < route.Length; i++)
            {
                if (Vector3.Distance(route[i], new Vector3(-623.6f, 155.8f, 598.8f)) < 1)
                    route[i].Z += 8;
                if (Vector3.Distance(route[i], new Vector3(-168, 101, 355.2f)) < 1)
                    route[i].Z -= 4;
            }

            foreach (var sample in CheckApproach(h, divide, route))
            {
                h.MoveTo(sample);
                MapLinkManager.Instance.Worker(divide);
                Assert.IsNull(client.PendingTransfer, $"Unexpected transfer at {sample}");
            }
            Assert.IsEmpty(client.Player.InsideMapLinks);
            Assert.IsLessThan(2f, Vector3.Distance(client.Player.Position, target));
            TakeFirstTrip(h, descent);
        }

        private static List<Vector3> CheckApproach(WildernessRuntimeTestHarness h, MapChannel map, Vector3[] route)
        {
            var track = DescentWalk.CheckLegs(map, [route]).Single();
            var enemies = h.World.CreatureEntries.Where(c => c.Faction == 0).Select(c => c.Id).ToHashSet();
            var hostile = h.World.SpawnPoolEntries.Where(p => p.MapContextId == map.MapInfo.MapContextId).ToArray()
                .Where(p => new[] { p.Creature1Id, p.Creature2Id, p.Creature3Id, p.Creature4Id,
                    p.Creature5Id, p.Creature6Id }.Any(enemies.Contains)).ToArray();
            Assert.IsNotEmpty(hostile);
            foreach (var pool in hostile)
            {
                var center = new Vector2(pool.Position.X, pool.Position.Z);
                var gap = track.Min(v => Vector2.Distance(new Vector2(v.X, v.Z), center)) - pool.Radius;
                Assert.IsTrue(gap >= 20 + BehaviorManager.WanderZoneFallbackRadius, $"Hostile pool {pool.Id} within {gap} m");
            }
            return track;
        }

        [TestMethod]
        [DoNotParallelize]
        public void FirstTripFromDivideOffersTheRosterWithoutAriekiOrDescentDiscovery()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var divide = PlateauInstanceMaps.LoadMap(h, 1148);
            var start = h.World.TeleporterEntries.Single(t => t.Id == 249 && t.MapContextId == 1148).Position;
            EnterAt(h, divide, start);
            var descent = LoadDescentWormhole(h, divide);
            var source = divide.Teleporters[343].Position;
            var path = divide.NavMesh.FindPath(start, source, out var complete);
            Assert.IsTrue(complete);
            var track = DescentWalk.CheckLegs(divide, [path.Prepend(start).ToArray()]).Single();
            h.Objects.SelectWaypoint(h.Client, new SelectWaypointPacket { MapInstanceId = 2047, WaypointId = 406 });
            Assert.IsNull(h.Client.PendingTransfer, "Too far from 343 at the dropship");
            foreach (var point in track)
                h.MoveTo(point);
            TakeFirstTrip(h, descent);
        }

        private static MapChannel LoadDescentWormhole(WildernessRuntimeTestHarness h, MapChannel divide)
        {
            var descent = PlateauInstanceMaps.LoadMap(h, 2047);
            DescentSidesTests.LoadWormholes(h, (divide, 343), (descent, 406));
            return descent;
        }

        private static void TakeFirstTrip(WildernessRuntimeTestHarness h, MapChannel descent)
        {
            var client = h.Client;
            var source = client.Player.MapChannel.Teleporters[343].Position;
            Assert.IsFalse(h.Objects.Wormholes.IsOpen(client.Player, 343, 348), "Arieki still locked");
            var destinations = h.World.TeleporterEntries.Where(t => t.MapContextId == 2047).Select(t => t.Id).ToArray();
            Assert.IsFalse(client.Player.GainedWaypoints.Any(w => destinations.Contains(w.WaypointId)));
            var select = new SelectWaypointPacket { MapInstanceId = 2047, WaypointId = 406 };
            Assert.IsLessThan(2f, Vector3.Distance(client.Player.Position, source));
            var window = h.Objects.CreateListOfWormholes(client, 343);
            Assert.AreEqual(406U, window[2047].Waypoints.Single().WaypointId);
            h.Objects.SelectWaypoint(client, select);
            Assert.IsNotNull(client.PendingTransfer);
            Assert.AreEqual(descent.Teleporters[406].Position + Vector3.UnitY, client.PendingTransfer.DestinationPosition);
            Assert.IsFalse(h.Drain().OfType<DispenseRadioMissionPacket>().Any(p => p.MissionId == 1496));

            // AssignPlayer normally marks this during transfer.
            client.MissionArrivalPending = true;
            h.Maps.MapLoaded(client);
            Assert.AreSame(descent, client.Player.MapChannel);
            var offer = h.Drain().OfType<DispenseRadioMissionPacket>().Single(p => p.MissionId == 1496);
            Assert.IsFalse(offer.ForceDialog);
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(client, 1496));
        }

        [TestMethod]
        [DoNotParallelize]
        public void RosterCallsOnceAfterGangusArrivalAndRetriesAnUnansweredCallOnReentry()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var client = h.Client;
            var maw = DescentSidesTests.TakeGangusWormhole(h);
            Assert.AreSame(maw, client.Player.MapChannel);
            void CheckCalls(int count)
            {
                var calls = h.Drain().OfType<DispenseRadioMissionPacket>().Where(p => p.MissionId == 1496).ToArray();
                Assert.HasCount(count, calls);
                Assert.IsFalse(calls.Any(p => p.ForceDialog));
            }

            h.Manager.OfferArrivalMissions(client);
            CheckCalls(0);
            h.Objects.SelectWaypoint(client, new SelectWaypointPacket { MapInstanceId = 2047, WaypointId = 406 });
            Assert.IsNotNull(client.PendingTransfer);
            // The harness omits AssignPlayer. Supply the deferred arrival it would
            // schedule during a transfer, then let MapLoaded finish the arrival.
            client.MissionArrivalPending = true;
            ManifestationManager.Instance.FinishArrival(client);
            Assert.IsTrue(client.MissionArrivalPending);
            CheckCalls(0);
            h.Maps.MapLoaded(client);
            Assert.AreSame(map, client.Player.MapChannel);
            Assert.IsFalse(client.MissionArrivalPending);
            CheckCalls(1);
            ManifestationManager.Instance.FinishArrival(client);
            CheckCalls(0);

            Rasa.Structures.Char.CharacterMissionOfferEntry ReadRosterOffer()
            {
                using var unit = h.CreateChar();
                return unit.MissionOffers.Read(client.Player.Id, 1496);
            }
            var original = ReadRosterOffer();
            h.UtcNow = h.UtcNow.AddMinutes(1);
            // Closing the radio window sends no acceptance. Walking within the
            // circle or leaving it must not retrigger the offer.
            var inside = Wormhole + new Vector3(0, 0, 14);
            var outside = Wormhole + new Vector3(0, 0, 16);
            client.MissionAreaService.RecordAcceptedMovement(client, client.Player.Position, inside);
            client.MissionAreaService.RecordAcceptedMovement(client, inside, outside);
            CheckCalls(0);
            client.MissionAreaService.RecordAcceptedMovement(client, outside, inside);
            CheckCalls(1);
            var reminder = ReadRosterOffer();
            Assert.AreEqual(original.OfferId, reminder.OfferId);
            Assert.AreEqual(original.SourceKey, reminder.SourceKey);
            Assert.AreEqual(original.Version, reminder.Version);
            Assert.AreEqual(original.ExpiresAtUtc, reminder.ExpiresAtUtc);
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(client, 1496));
            var consumed = ReadRosterOffer();
            Assert.AreEqual(original.OfferId, consumed.OfferId);
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(client, 1496));
            Assert.AreEqual(consumed.Version, ReadRosterOffer().Version);
            h.Drain();
            h.Manager.OfferArrivalMissions(client);
            client.MissionAreaService.RecordAcceptedMovement(client, outside, inside);
            CheckCalls(0);
        }

        [TestMethod]
        public void RosterFollowsTheDialogueOrderAndOffersAgainOnlyOnEntry()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            int Calls() => h.Drain().OfType<DispenseRadioMissionPacket>().Count(p => p.MissionId == 1496);
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, 1496));
            h.Manager.OfferArrivalMissions(h.Client);
            Assert.AreEqual(1, Calls());
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, 1496));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1496));
            h.Drain();
            var outside = Wormhole + new Vector3(0,0,16);
            var inside = Wormhole + new Vector3(0,0,15);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, inside, outside);
            Assert.AreEqual(0, Calls());
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, outside, inside);
            Assert.AreEqual(1, Calls());
            Assert.IsTrue(h.Manager.TryAcceptRadioMission(h.Client, 1496));
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, outside, inside);
            Assert.AreEqual(0, Calls());
            var chen = Npc(map, 510159);
            Assert.IsEmpty(Topics(h, chen, 1496));
            Talk(h, Npc(map, 510157), 1496, 4);
            Talk(h, chen, 1496, 1);
            W.Reload(h);
            Talk(h, Npc(map, 510154), 1496, 2);
            Talk(h, Npc(map, 510153), 1496, 3);
            var general = Npc(map, 820001);
            FailedTurnInPaysNothing(h, general, 1496, 0);
            W.CompleteAndCheckReward(h, general, 1496, 0, 60000, 3450);
            Assert.AreEqual(1, h.Drain().OfType<MissionRewardedPacket>().Count(p => p.MissionId == 1496));
            W.Reload(h);
            h.Drain();
            h.Manager.OfferArrivalMissions(h.Client);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, outside, inside);
            Assert.AreEqual(0, Calls());
            Assert.IsFalse(h.Manager.TryAcceptRadioMission(h.Client, 1496));
        }

        [TestMethod]
        public void MaximillianAndTenOtherMoxAreIndependent()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var burr = Npc(map, 820002);
            Assert.HasCount(4, W.Offer(h, burr, 1539).SelectableReward);
            Accept(h, burr, 1539);
            AshenScavengerTests.Kill(h, map, 820005, new uint[] { 820005 });
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1539, 1));
            for (int i = 0; i < 10; i++)
            {
                if (i == 5) W.Reload(h);
                Assert.IsFalse(h.Client.Player.Missions[1539].Completeable);
                AshenScavengerTests.Kill(h, map, 820004, new uint[] { 820004 });
            }
            Assert.AreEqual(1, h.Drain().OfType<MissionCompleteablePacket>().Count(p => p.MissionId == 1539 && p.IsCompleteable));
            FullBagWaits(h, burr, 1539, 0, 3869);
            FailedTurnInPaysNothing(h, burr, 1539, 0);
            W.CompleteAndCheckReward(h, burr, 1539, 0, 130000, 6900);
        }

        [TestMethod]
        public void TenAlteredMoxStillRequireMaximillianAfterReload()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var map = Enter(h);
            var burr = Npc(map, 820002);
            Accept(h, burr, 1539);
            for (int i = 0; i < 10; i++)
                AshenScavengerTests.Kill(h, map, 820004, new uint[] { 820004 });

            W.Reload(h);
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1539, 2));
            Assert.AreNotEqual(MissionObjectiveState.Completed, Objective(h, 1539, 1));
            Assert.IsFalse(h.Client.Player.Missions[1539].Completeable);
            h.Drain();
            AshenScavengerTests.Kill(h, map, 820005, new uint[] { 820005 });
            Assert.AreEqual(1, h.Drain().OfType<MissionCompleteablePacket>().Count(p => p.MissionId == 1539 && p.IsCompleteable));
            W.Reload(h);
            Assert.IsTrue(h.Client.Player.Missions[1539].Completeable);
            W.CompleteAndCheckReward(h, burr, 1539, 0, 130000, 6900);
        }

        [TestMethod]
        public void TenPersonalPickupsAndOneLerchExchangePayOnce()
        {
            using var h = WildernessRuntimeTestHarness.Create(lootRoll: (min, max) => max - 1);
            var map = Enter(h);
            var burr = Npc(map, 820002);
            var lerch = Npc(map, 820003);
            var pools = new uint[] { 820006 };
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820006, pools), 111193));
            Accept(h, burr, 1542);
            Assert.IsEmpty(Topics(h, lerch, 1542));
            for (uint i = 0; i < 10; i++)
            {
                var loot = AshenScavengerTests.Kill(h, map, 820006, pools);
                Assert.IsTrue(Holds(loot, 111193));
                Assert.AreEqual(i, W.Held(h, 111193));
                PickUp(h, loot);
                if (i == 4) W.Reload(h);
                if (i == 8)
                {
                    W.Reload(h);
                    Assert.AreEqual(9U, W.Held(h, 111193));
                    Assert.IsEmpty(Topics(h, lerch, 1542));
                    Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, lerch.EntityId, 1542, 2, 1));
                    Assert.AreEqual(0U, W.Held(h, 111194));
                }
            }
            Assert.IsFalse(Holds(AshenScavengerTests.Kill(h, map, 820006, pools), 111193));
            W.Reload(h);
            CollectionAssert.AreEqual(new uint[] { 2 }, Topics(h, lerch, 1542));
            Talk(h, lerch, 1542, 2);
            W.Reload(h);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, lerch.EntityId, 1542, 2, 1));
            Assert.AreEqual(10U, W.Held(h, 111193));
            Assert.AreEqual(1U, W.Held(h, 111194));
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1542));
            W.Reload(h);
            Assert.AreEqual(0U, W.Held(h, 111194));
            Assert.AreEqual(10U, W.Held(h, 111193));
            Accept(h, burr, 1542);
            Talk(h, lerch, 1542, 2);
            Assert.IsEmpty(Topics(h, lerch, 1542));
            FailedTurnInPaysNothing(h, burr, 1542, 0);
            Assert.AreEqual(1U, W.Held(h, 111194));
            W.CompleteAndCheckReward(h, burr, 1542, 0, 130000, 6900);
            W.Reload(h);
            Assert.AreEqual(0U, W.Held(h, 111193));
            Assert.AreEqual(0U, W.Held(h, 111194));
        }
    }
}
