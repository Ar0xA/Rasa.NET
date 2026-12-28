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

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    public class DescentInfernoTests
    {
        [TestMethod]
        public void InfernoAssaultRefillsOnItsTwoClocksAndResetsWithTheCopy()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            h.Maps.UtcNow = () => h.UtcNow;
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            const uint troops = 820038, boss = 820039;
            Assert.IsTrue(SpawnPoolManager.Instance.IsNamedPublicSpawn(boss));
            Assert.IsFalse(SpawnPoolManager.Instance.IsNamedPublicSpawn(troops));
            var delay = copy.SquadState.RespawnMs;
            Assert.IsGreaterThan(50000L, delay);
            PlateauCampResistanceTests.Spawn(copy, troops, boss);
            Creature[] Alive(MapChannel map, uint pool) => PlateauCampResistanceTests.Living(map)
                .Where(c => c.RuntimeMapChannel == map && c.SpawnPool?.DbId == pool).ToArray();
            Assert.HasCount(3, Alive(copy, troops));
            Assert.HasCount(1, Alive(copy, boss));
            foreach (var target in Alive(copy, troops).Concat(Alive(copy, boss)).ToArray())
            {
                h.MoveTo(target.Position);
                AshenScavengerTests.KillForGood(h, copy, target);
            }

            var cleared = h.UtcNow;
            void Tick(int ms)
            {
                h.UtcNow = h.UtcNow.AddMilliseconds(ms);
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, ms);
            }
            Tick(49999);
            Assert.IsEmpty(Alive(copy, boss));
            Tick(1);
            Assert.HasCount(1, Alive(copy, boss));
            h.UtcNow = cleared.AddMilliseconds(delay - 1);
            Tick(0);
            Assert.IsEmpty(Alive(copy, troops));
            Tick(1);
            Assert.HasCount(3, Alive(copy, troops));

            // A reset must discard the cleared camp even before the next refill.
            foreach (var soldier in Alive(copy, troops))
                AshenScavengerTests.KillForGood(h, copy, soldier);
            Assert.IsEmpty(Alive(copy, troops));
            Assert.IsFalse(h.Maps.CloseSquadInstance(copy));
            PlateauInstanceMaps.ThroughTheDoor(h, 2047);
            copy.HeldUntil = 0; // simulate expiry of the empty copy's disconnect hold
            Assert.IsTrue(h.Maps.CloseSquadInstance(copy));
            var next = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            Assert.AreNotSame(copy, next);
            PlateauCampResistanceTests.Spawn(next, troops, boss);
            Assert.HasCount(3, Alive(next, troops));
            Assert.HasCount(1, Alive(next, boss));
        }

        private static void PlaceMember(Client member, MapChannel outside, Vector3 position)
        {
            CellManager.Instance.RemoveFromWorld(member);
            member.Player.MapChannel.ClientList.Remove(member);
            member.Player.MapChannel = member.Player.RuntimeMapChannel = outside;
            member.Player.MapContextId = 2047;
            outside.ClientList.Add(member);
            member.SetWorldPosition(position, 0);
            CellManager.Instance.AddToWorld(member);
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void TenacityNeedsTheEntireAssaultSarbukAndDockery(bool bossFirst)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            var member = h.Context.CreateAdditionalClient(81236, manager: h.Manager);
            member.MissionAreaService = new MissionAreaService(() => h.Manager);
            member.Player.Race = Race.Human;
            member.Player.Class = (uint)CharacterClass.Recruit;
            foreach (var (kind, value) in new[]
            {
                (Attributes.Body, 10), (Attributes.Mind, 10), (Attributes.Spirit, 10),
                (Attributes.Health, 100), (Attributes.Chi, 100), (Attributes.Power, 100),
                (Attributes.Regen, 0), (Attributes.Armor, 0)
            })
                member.Player.Attributes[kind] = new ActorAttributes(kind, value, value, value, 0, 0);
            var ids = new HashSet<uint> { h.Client.Player.Id, member.Player.Id };
            h.Maps.SquadFor = _ => new MapChannelManager.SquadMembership(h.Client.Player.Id, ids);
            var richardson = Npc(outside, 820033);
            PlaceMember(member, outside, richardson.Position);
            Assert.IsTrue(h.Manager.AcceptOfferedMission(member, richardson.EntityId, 1528));
            Accept(h, richardson, 1528);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            h.Client.MissionAreaService.RecordArrival(h.Client);
            var kayle = Npc(copy, 820036);
            Assert.IsTrue(h.Maps.EnterMap(member, 2163, kayle.Position, 0));
            h.Maps.MapLoaded(member);
            Assert.AreSame(copy, member.Player.MapChannel);
            member.MissionAreaService.RecordArrival(member);
            Assert.IsTrue(h.Manager.CompleteOfferedObjective(member, kayle.EntityId, 1528, 2, 1));
            Assert.IsTrue(h.Manager.CompleteOfferedMission(member, kayle.EntityId, 1528, null));
            Assert.IsTrue(h.Manager.AcceptOfferedMission(member, kayle.EntityId, 1505));
            Assert.IsFalse(h.Manager.AcceptOfferedMission(h.Client, kayle.EntityId, 1505));
            Talk(h, kayle, 1528, 2);
            W.CompleteAndCheckReward(h, kayle, 1528, null, 75000, 4800);
            CollectionAssert.AreEqual(new uint[] { 12087, 11967, 12033, 12147 },
                W.Offer(h, kayle, 1505).SelectableReward.Select(r => r.ItemTemplateId).ToArray());
            Accept(h, kayle, 1505);
            var previous = SpawnPoolClearedProgress.Missions;
            try
            {
                SpawnPoolClearedProgress.Missions = () => h.Manager;
                var dockery = Npc(copy, 820037);
                PlateauCampResistanceTests.Spawn(copy, 820038, 820039);
                var enemies = PlateauCampResistanceTests.Living(copy)
                    .Where(c => c.RuntimeMapChannel == copy && c.SpawnPool?.DbId is 820038 or 820039).ToArray();
                var boss = enemies.Single(c => c.DbId == 820039);
                var attackers = enemies.Where(c => c.SpawnPool.DbId == 820038).ToArray();
                Assert.HasCount(3, attackers);
                void Defeat(Creature target)
                {
                    if (target == boss)
                        DescentDrillTests.CheckHunterInCombat(h, copy, target);
                    else
                        h.MoveTo(target.Position);
                    AshenScavengerTests.KillForGood(h, copy, target);
                    SpawnPoolManager.Instance.SpawnPoolWorker(copy, 0);
                    h.Drain();
                }

                if (bossFirst)
                {
                    Defeat(boss);
                    Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1505, 3));
                    Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1505));
                    Accept(h, kayle, 1505);
                    Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1505, 3));
                }
                Defeat(attackers[0]);
                Defeat(attackers[1]);
                Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1505, 1));
                Defeat(attackers[2]);
                Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1505, 1));
                W.Reload(h);
                Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1505, 2));
                Assert.IsFalse(h.Client.Player.Missions[1505].Completeable);
                h.MoveTo(dockery.Position);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, dockery.Position + new Vector3(7, 0, 0), dockery.Position);
                Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1505, 2));
                Assert.AreEqual(bossFirst, h.Client.Player.Missions[1505].Completeable);
                if (!bossFirst)
                    Defeat(boss);
                Assert.IsTrue(h.Client.Player.Missions[1505].Completeable);
                var shared = member.Player.Missions[1505];
                Assert.AreEqual(MissionObjectiveState.Completed, shared.Objectives[1].State);
                Assert.AreEqual(MissionObjectiveState.Completed, shared.Objectives[3].State);
                Assert.IsFalse(shared.Completeable);
                member.SetWorldPosition(dockery.Position, 0);
                CellManager.Instance.UpdateVisibility(member);
                member.MissionAreaService.RecordAcceptedMovement(member, dockery.Position + new Vector3(7, 0, 0), dockery.Position);
                Assert.IsTrue(shared.Completeable);
                Assert.IsTrue(h.Manager.CompleteOfferedMission(member, dockery.EntityId, 1505, bossFirst ? 1 : 2));
                int choice = bossFirst ? 0 : 3;
                FailedTurnInPaysNothing(h, dockery, 1505, choice);
                W.CompleteAndCheckReward(h, dockery, 1505, choice, 150000, 7200);
            }
            finally
            {
                SpawnPoolClearedProgress.Missions = previous;
            }
        }

        [TestMethod]
        public void RichardsonDispatchesToTheSquadCopyAndKaylePaysOnce()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 2163);
            void CheckMarker(uint mapId, uint indicator)
            {
                var info = h.Manager.BuildStatusSnapshot(h.Client.Player)[1528];
                var marker = info.ObjectivesList.SelectMany(o => o.IndicatorList).Single();
                Assert.AreEqual(mapId, marker.MapContextId);
                Assert.AreEqual(indicator, marker.IndicatorId);
            }

            var richardson = Npc(outside, 820033);
            Accept(h, richardson, 1528);
            CheckMarker(2047, 1000000001);
            Assert.IsTrue(h.Manager.TryAbandon(h.Client, 1528));
            Accept(h, richardson, 1528);
            Assert.IsFalse(h.Manager.CompleteOfferedObjective(h.Client, richardson.EntityId, 1528, 2, 1));
            var door = new Vector3(26.9251f, 444.5034f, -317.1158f);
            var previous = richardson.Position;
            for (int step = 1; step <= 20; step++)
            {
                var point = Vector3.Lerp(richardson.Position, door, step / 20f);
                h.MoveTo(point);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, previous, point);
                previous = point;
            }
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1528, 1));

            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 2163);
            Assert.IsTrue(copy.IsSquadInstance);
            // The harness omits ManifestationManager.MissionArrival after MapLoaded.
            Assert.IsTrue(h.Client.MissionAreaService.RecordArrival(h.Client));
            Assert.AreEqual(MissionObjectiveState.Completed, Objective(h, 1528, 1));
            Assert.AreEqual(MissionObjectiveState.Incomplete, Objective(h, 1528, 2));
            W.Reload(h);
            CheckMarker(2163, 1000000002);
            var kayle = Npc(copy, 820036);
            Assert.IsFalse(h.Client.Player.Missions[1528].Completeable);
            Talk(h, kayle, 1528, 2);
            Assert.IsTrue(h.Client.Player.Missions[1528].Completeable);
            FailedTurnInPaysNothing(h, kayle, 1528, null);
            W.CompleteAndCheckReward(h, kayle, 1528, null, 75000, 4800);
            Assert.AreEqual(2U, W.Held(h, 45068));
            Assert.AreEqual(2U, W.Held(h, 118909));
            Assert.AreEqual(4U, W.Held(h, 111050));
            Assert.AreEqual(4U, W.Held(h, 111040));
        }

        [TestMethod]
        public void BothMembersCrossInfernoDoorsWithoutBouncingOnArrival()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            var template = PlateauInstanceMaps.LoadMap(h, 2163);
            var links = h.World.MapLinkEntries.AsNoTracking().Where(l => l.Id == 107 || l.Id == 129)
                .ToArray().Select(MapLink.FromEntry).ToDictionary(l => l.Id);
            Assert.AreEqual(2047U, links[107].MapContextId);
            Assert.AreEqual(2163U, links[129].MapContextId);
            h.Maps.MapLinks = () => links.Values;
            foreach (var link in links.Values)
                CellManager.Instance.AddToWorld(h.Maps.MapChannelArray[link.MapContextId], link);

            var leader = h.Client;
            var member = h.Context.CreateAdditionalClient(81234, manager: h.Manager);
            var outsider = h.Context.CreateAdditionalClient(81235, manager: h.Manager);
            var ids = new HashSet<uint> { leader.Player.Id, member.Player.Id };
            h.Maps.SquadFor = client => ids.Contains(client.Player.Id)
                ? new MapChannelManager.SquadMembership(leader.Player.Id, ids)
                : new MapChannelManager.SquadMembership(client.Player.Id, null);
            PlaceMember(member, outside, leader.Player.Position);

            void Cross(Client client, uint id, uint reverse, Vector3 approach)
            {
                var source = client.Player.MapChannel;
                var link = links[id];
                Assert.AreEqual(source.MapInfo.MapContextId, link.MapContextId);
                Assert.AreEqual(links[reverse].MapContextId, link.DestMapContextId);
                Assert.IsTrue(link.Enabled);
                Assert.AreEqual(6f, link.Radius);
                Assert.IsFalse(MapLinkManager.Contains(link, approach));
                void Step(Vector3 position)
                {
                    client.SetWorldPosition(position, 0);
                    CellManager.Instance.UpdateVisibility(client);
                    MapLinkManager.Instance.Worker(source);
                }

                Step(approach);
                Assert.IsFalse(client.Player.InsideMapLinks.Contains(id));
                Assert.IsNull(client.PendingTransfer);
                // Walk across the boundary in steps no longer than one metre.
                int steps = (int)Math.Ceiling(Vector3.Distance(approach, link.Position));
                for (int i = 1; i <= steps; i++)
                {
                    var position = Vector3.Lerp(approach, link.Position, (float)i / steps);
                    Step(position);
                    if (Vector2.Distance(new Vector2(position.X, position.Z),
                        new Vector2(link.Position.X, link.Position.Z)) <= 6)
                        break;
                    Assert.IsNull(client.PendingTransfer, $"early transfer through {id}");
                }
                Assert.IsNotNull(client.PendingTransfer, $"trigger {id}");
                h.Maps.MapLoaded(client);
                MissionTestContext.Drain(client);
                var destination = client.Player.MapChannel;
                Assert.AreEqual(links[reverse].MapContextId, destination.MapInfo.MapContextId);
                Assert.IsTrue(MapLinkManager.Contains(links[reverse], client.Player.Position));
                Assert.IsTrue(client.Player.InsideMapLinks.Contains(reverse), $"arrival at {reverse}");
                MapLinkManager.Instance.Worker(destination);
                Assert.IsNull(client.PendingTransfer);
            }

            var road = new Vector3(26.9251f, 443.13852f, -299.1158f);
            Cross(leader, 107, 129, road);
            var copy = leader.Player.MapChannel;
            Assert.IsTrue(copy.IsSquadInstance);
            Assert.AreNotSame(template, copy);
            var hall = Npc(copy, 820036).Position;
            // Link 129 covers the width of the corridor. Reaching Kayle must leave the
            // player on the side leading into the base, clear of the return trigger.
            var bend = new Vector3(190, 24.69f, 1.6f);
            var door = links[129];
            Assert.IsFalse(MapLinkManager.Contains(door, hall));
            var path = copy.NavMesh.FindPath(hall, bend, out var complete);
            Assert.IsTrue(complete);
            var from = hall;
            foreach (var corner in path)
            {
                int steps = Math.Max(1, (int)Math.Ceiling(Vector3.Distance(from, corner)));
                for (int step = 1; step <= steps; step++)
                    Assert.IsFalse(MapLinkManager.Contains(door, Vector3.Lerp(from, corner, (float)step / steps)),
                        "Walking from Kayle into the base crosses the exit");
                from = corner;
            }
            Assert.IsNull(h.Maps.SquadInstanceFor(outsider, 2163, create: false));
            var otherCopy = h.Maps.SquadInstanceFor(outsider, 2163, create: true);
            Assert.IsNotNull(otherCopy);
            Assert.AreNotSame(copy, otherCopy);
            Cross(member, 107, 129, road);
            Assert.AreSame(copy, member.Player.MapChannel);
            Cross(member, 129, 107, hall);
            Assert.AreSame(outside, member.Player.MapChannel);
            Assert.AreSame(copy, leader.Player.MapChannel);
            Cross(member, 107, 129, road);
            Assert.AreSame(copy, member.Player.MapChannel);
            Cross(leader, 129, 107, hall);
            Assert.AreSame(copy, member.Player.MapChannel);
            Cross(member, 129, 107, hall);
            Assert.AreSame(outside, member.Player.MapChannel);
            Assert.AreSame(outside, leader.Player.MapChannel);
        }
    }
}
