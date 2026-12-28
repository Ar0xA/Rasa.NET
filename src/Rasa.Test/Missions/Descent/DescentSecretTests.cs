using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Game;
using Rasa.Managers;
using Rasa.Structures;
using Rasa.Packets.MapChannel.Client;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;
using Rasa.Test.Missions.Ashen;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Wilderness;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using W = Rasa.Test.Missions.Wilderness.WildernessRanjaGorgeTests;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    [DoNotParallelize]
    public class DescentSecretTests
    {
        private const uint Mission = 1772;

        private static void CrossArea(Client client, System.Action<Vector3> move, Vector3 at, int steps)
        {
            var before = at - Vector3.UnitX * steps;
            move(before);
            for (var i = 0; i < steps; i++)
            {
                var next = before + Vector3.UnitX;
                move(next);
                client.MissionAreaService.RecordAcceptedMovement(client, before, next);
                before = next;
            }
        }

        [TestMethod]
        [DataRow(false, false)]
        [DataRow(true, false)]
        [DataRow(true, true)]
        public void ProtectorObjectiveResumesAfterWipeOrCopyReplacement(bool replace, bool returnBeforeExpiry)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            DescentGrottoTests.LoadGrottoWithHospital(h);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var player = h.Client.Player;
            Accept(h, Npc(copy, 510194), Mission);
            DescentExcavationsTests.CompleteExcavations(h, true, 0);
            void Enter(Vector3 at, int steps) => CrossArea(h.Client, h.MoveTo, at, steps);
            void Solve()
            {
                foreach (var piece in copy.TemplePedestals)
                {
                    var obj = piece.Object;
                    h.MoveTo(obj.Position + Vector3.UnitZ * (obj.Position.Z < -286 ? 5 : -5));
                    h.Objects.RequestUseObjectPacket(h.Client, new RequestUseObjectPacket
                    {
                        ActionId = ActionId.UseObject, ActionArgId = 1, EntityId = obj.EntityId
                    });
                    ActorActionManager.Instance.DoWork(copy, 10001);
                }
                Assert.IsTrue(copy.CavernDoor.IsDestroyed);
            }
            Creature[] Group() => Alive(copy).Where(c => c.SpawnPool?.DbId == 820054).ToArray();
            void Tick()
            {
                h.MoveTo(new(232, 171, -284));
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            }

            // Client floor samples on the uphill approach from the opened field.
            var below = new Vector3(-11.747289f, 177.43105f, -52.75271f);
            var edge = new Vector3(-12, 177.72618f, -52.357388f);
            var above = new Vector3(-12, 178.03374f, -51.857388f);
            h.MoveTo(below);
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[1].State);
            h.MoveTo(edge);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, below, edge);
            h.MoveTo(above);
            h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, edge, above);
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[3].State);
            void Cross(Vector3 from, Vector3 to)
            {
                Assert.IsTrue(Vector3.Distance(from, to) <= 1);
                h.MoveTo(from);
                h.MoveTo(to);
                h.Client.MissionAreaService.RecordAcceptedMovement(h.Client, from, to);
            }

            // Western tunnel, underside of the bridge, bridge deck and inner doorway.
            Cross(new(8.600505f, 180.90732f, -292.5f), new(9.100505f, 180.79489f, -292.5f));
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[2].State);
            Cross(new(85.5f, 162.64897f, -286), new(86.5f, 162.64897f, -286));
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[2].State);
            Cross(new(85.5f, 167.09758f, -286), new(86.5f, 167.09758f, -286));
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[4].State);
            Solve();
            Cross(new(189.5f, 172.66225f, -286), new(190, 172.60022f, -286));
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[5].State);
            Tick();
            Assert.HasCount(3, Group());
            using var mate = replace ? null : new Mate(h, copy, player.Position);
            if (mate != null)
            {
                mate.Client.MissionAreaService = new MissionAreaService(() => h.Manager);
                mate.Accept(Npc(copy, 510194), Mission);
                CrossArea(mate.Client, mate.Beside, new(-21, 184, -48), 12);
                CrossArea(mate.Client, mate.Beside, new(30, 176, -286), 24);
                CrossArea(mate.Client, mate.Beside, new(100, 167, -286), 16);
                CrossArea(mate.Client, mate.Beside, new(198, 172, -286), 10);
                mate.Beside(player.Position);
                Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 5));
            }
            AshenScavengerTests.KillForGood(h, copy, Group().Single(c => c.DbId == 820054));
            Tick();
            Assert.HasCount(2, Group());

            if (returnBeforeExpiry)
            {
                var survivors = Group().Select(c => c.EntityId).OrderBy(id => id).ToArray();
                var original = copy;
                PlateauInstanceMaps.ThroughTheDoor(h, 2047);
                copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
                Assert.AreSame(original, copy);
                Assert.IsTrue(copy.CavernDoor.IsDestroyed);
                Assert.IsTrue(copy.StalkersReprogrammed);
                Tick();
                CollectionAssert.AreEqual(survivors, Group().Select(c => c.EntityId).OrderBy(id => id).ToArray());
                Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[5].State);
            }

            if (replace)
            {
                PlateauInstanceMaps.ThroughTheDoor(h, 2047);
                copy.HeldUntil = 0;
                Assert.IsTrue(h.Maps.CloseSquadInstance(copy));
                W.Reload(h);
                var old = copy;
                copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
                Assert.AreNotSame(old, copy);
                Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[5].State);
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                Assert.IsTrue(copy.StatueField.IsDestroyed);
                Assert.IsFalse(copy.StalkersReprogrammed);
                Assert.IsFalse(copy.CavernDoor.IsDestroyed);
                Assert.AreEqual(0, copy.Temple.Progress);
                Assert.IsEmpty(Group());
                Solve();
                Tick();
                Assert.HasCount(3, Group());
            }
            else
            {
                var gunners = Group().Select(c => c.EntityId).OrderBy(id => id).ToArray();
                var squad = new[] { h.Client, mate.Client };
                foreach (var client in squad)
                {
                    Assert.AreEqual(MissionObjectiveState.Incomplete, client.Player.Missions[Mission].Objectives[5].State);
                    client.Player.Attributes[Attributes.Health].Current = 0;
                    PlayerDeath.AtZero(copy, client.Player, null);
                    Assert.AreEqual(CharacterState.Dead, client.Player.State);
                }
                var previous = InstanceEntrances.MapLinks;
                try
                {
                    InstanceEntrances.MapLinks = h.Maps.MapLinks;
                    foreach (var client in squad)
                    {
                        var grave = PlayerDeath.GraveyardsFor(copy, client.Player).Single();
                        PlayerDeath.ReviveMe(client, client == h.Client ? (int)grave.Id : null);
                        Assert.AreNotEqual(CharacterState.Dead, client.Player.State);
                        Assert.AreEqual(new Vector3(438, 234.95f, -168), client.Player.Position);
                        Assert.AreSame(copy, client.Player.MapChannel);
                        Assert.AreEqual(MissionObjectiveState.Incomplete, client.Player.Missions[Mission].Objectives[5].State);
                    }
                }
                finally
                {
                    InstanceEntrances.MapLinks = previous;
                }
                Tick();
                Assert.IsTrue(copy.CavernDoor.IsDestroyed);
                CollectionAssert.AreEqual(gunners, Group().Select(c => c.EntityId).OrderBy(id => id).ToArray());
                mate.Beside(player.Position);
            }

            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[5].State);
            foreach (var enemy in Group())
                AshenScavengerTests.KillForGood(h, copy, enemy);
            Tick();
            if (mate != null)
            {
                mate.Settle(copy);
                Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 8));
            }
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[8].State);
            var shrine = copy.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402);
            if (mate != null)
            {
                // Both players reach Function together. The second use must wait for the first channel.
                mate.Beside(shrine.Position);
                h.MoveTo(shrine.Position);
                foreach (var client in new[] { mate.Client, h.Client })
                    h.Objects.RequestUseObjectPacket(client, new RequestUseObjectPacket
                    {
                        EntityId = shrine.EntityId, ActionId = ActionId.UseObject, ActionArgId = DynamicObjectManager.LogosUseArgId
                    });
                Assert.AreSame(mate.Client.Player, shrine.UsedBy);
                ActorActionManager.Instance.DoWork(copy, 10001);
                mate.Settle(copy);
                Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 7));
                Assert.IsFalse(player.Logos.Contains(402));
                Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[8].State);
            }
            PlateauTrinityBridgeLogosTests.UseShrine(h, copy, shrine);
            Assert.AreEqual(MissionObjectiveState.Incomplete, player.Missions[Mission].Objectives[7].State);
            Enter(new(351, 186, -265), 11);
            Enter(new(312, 204, -183), 7);
            var captain = Npc(copy, 510194);
            h.MoveTo(captain.Position);
            W.CompleteAndCheckReward(h, captain, Mission, 0, 150000, 12500);
        }

        [TestMethod]
        [DataRow(false, false, false)]
        [DataRow(false, false, true)]
        [DataRow(true, false, false)]
        [DataRow(true, true, false)]
        public void LateMemberUsesCurrentChamberClearButNeedsOwnFunction(bool refill, bool leave, bool leaderOnMission)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            var outside = DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var captain = Npc(copy, 510194);
            h.Client.Player.MissionHistory[1771] = MissionState.Completed;
            GrottoTemple.CatchUp(copy);
            foreach (var piece in GrottoTemple.Solution)
                copy.Temple.Press(piece.SignClass, h.Client.Player.EntityId);

            void ClearGroup()
            {
                h.MoveTo(new(232, 171, -284));
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                var group = Alive(copy).Where(c => c.SpawnPool?.DbId == 820054).ToArray();
                Assert.HasCount(3, group);
                foreach (var creature in group)
                    AshenScavengerTests.KillForGood(h, copy, creature);
            }

            ClearGroup();
            if (leaderOnMission)
            {
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                Accept(h, captain, Mission);
                CrossArea(h.Client, h.MoveTo, new(-21, 184, -48), 12);
                CrossArea(h.Client, h.MoveTo, new(30, 176, -286), 24);
                CrossArea(h.Client, h.MoveTo, new(100, 167, -286), 16);
                CrossArea(h.Client, h.MoveTo, new(198, 172, -286), 10);
                Assert.AreEqual(MissionObjectiveState.Incomplete, h.Client.Player.Missions[Mission].Objectives[8].State);
            }
            var shrine = copy.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402);
            PlateauTrinityBridgeLogosTests.UseShrine(h, copy, shrine);
            Assert.IsTrue(h.Client.Player.Logos.Contains(402));

            using var mate = new Mate(h, copy, captain.Position);
            var client = mate.Client;
            client.MissionAreaService = new MissionAreaService(() => h.Manager);
            mate.Accept(captain, Mission);
            void Enter(uint id, Vector3 at, int steps)
            {
                Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, id));
                CrossArea(client, mate.Beside, at, steps);
            }

            Enter(1, new(-21, 184, -48), 12);
            Enter(3, new(30, 176, -286), 24);
            Enter(2, new(100, 167, -286), 16);
            if (refill)
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 120000);
            Enter(4, new(198, 172, -286), 10);
            if (refill)
            {
                Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 5));
                if (leave)
                {
                    h.Manager.Scenes.Detach(client, copy);
                    DescentRefugeTests.PlaceMember(client, outside, new(-570, 630, 718));
                }
                else
                    mate.Beside(new(232, 171, -284));
                ClearGroup();
                // Clears are announced on the next spawn worker pass.
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                if (leave)
                {
                    Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 5));
                    mate.BackInTheCopy(new(438, 234.95f, -168));
                    SpawnPoolClearedProgress.Arrived(client);
                }
                mate.Settle(copy);
            }
            Assert.AreEqual(MissionObjectiveState.Incomplete, mate.Of(Mission, 8));
            Assert.IsFalse(client.Player.Logos.Contains(402));
            mate.Beside(new(254, 170.93f, -284));
            h.Objects.RequestUseObjectPacket(client, new RequestUseObjectPacket
            {
                EntityId = shrine.EntityId, ActionId = ActionId.UseObject, ActionArgId = DynamicObjectManager.LogosUseArgId
            });
            ActorActionManager.Instance.DoWork(copy, 10001);
            mate.Settle(copy);
            Assert.AreEqual(1, client.Player.Logos.Count(id => id == 402));
            Enter(7, new(351, 186, -265), 11);
            Enter(6, new(312, 204, -183), 7);
            Assert.IsTrue(client.Player.Missions[Mission].Completeable);
            if (leaderOnMission)
            {
                var leader = h.Client.Player.Missions[Mission];
                Assert.AreEqual(MissionObjectiveState.Incomplete, leader.Objectives[7].State);
                Assert.IsFalse(leader.Completeable);
                Assert.AreEqual(1, h.Client.Player.Logos.Count(id => id == 402));
                CrossArea(h.Client, h.MoveTo, new(351, 186, -265), 11);
                CrossArea(h.Client, h.MoveTo, new(312, 204, -183), 7);
                Assert.IsTrue(h.Client.Player.Missions[Mission].Completeable);
                W.CompleteAndCheckReward(h, captain, Mission, 0, 150000, 12500);
                mate.Settle(copy);
                Assert.IsTrue(client.Player.Missions[Mission].Completeable);
                Assert.AreEqual(MissionState.Active, client.Player.Missions[Mission].State);
            }
            else
                Assert.IsFalse(h.Client.Player.Missions.ContainsKey(Mission));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void AcceptingAfterClearingTheChamberUsesOnlyTheCurrentClear(bool respawnBeforeAccept)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var player = h.Client.Player;
            player.MissionHistory[1771] = MissionState.Completed;
            GrottoTemple.CatchUp(copy);
            foreach (var piece in GrottoTemple.Solution)
                copy.Temple.Press(piece.SignClass, player.EntityId);

            Creature[] Defenders() => Alive(copy).Where(c => c.SpawnPool?.DbId == 820054).ToArray();
            void Clear()
            {
                h.MoveTo(new(232, 171, -284));
                var group = Defenders();
                Assert.HasCount(3, group);
                foreach (var creature in group)
                    AshenScavengerTests.KillForGood(h, copy, creature);
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
                Assert.IsEmpty(Defenders());
            }

            h.MoveTo(new(232, 171, -284));
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            Clear();
            Assert.IsFalse(player.Missions.ContainsKey(Mission));
            if (respawnBeforeAccept)
            {
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 120000);
                Assert.HasCount(3, Defenders());
            }

            Accept(h, Npc(copy, 510194), Mission);
            var objectives = player.Missions[Mission].Objectives;
            void Enter(uint id, Vector3 at, int steps)
            {
                Assert.AreEqual(MissionObjectiveState.Incomplete, objectives[id].State);
                CrossArea(h.Client, h.MoveTo, at, steps);
            }
            Enter(1, new(-21, 184, -48), 12);
            Enter(3, new(30, 176, -286), 24);
            Enter(2, new(100, 167, -286), 16);
            Enter(4, new(198, 172, -286), 10);
            if (respawnBeforeAccept)
            {
                Assert.AreEqual(MissionObjectiveState.Incomplete, objectives[5].State);
                Clear();
            }
            Assert.AreEqual(MissionObjectiveState.Completed, objectives[5].State);
            Assert.AreEqual(MissionObjectiveState.Incomplete, objectives[8].State);
            Assert.IsFalse(player.Logos.Contains(402));
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void BowersRequiresBothGatesTheWholeGroupFunctionAndTheExit(int choice)
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            var captain = Npc(copy, 510194);
            var player = h.Client.Player;
            void Active(uint id) => Assert.AreEqual(MissionObjectiveState.Incomplete,
                player.Missions[Mission].Objectives[id].State, $"Expected objective {id}");
            void Enter(Vector3 at, int steps) => CrossArea(h.Client, h.MoveTo, at, steps);

            void Approach()
            {
                Enter(new(-21, 184, -48), 12);
                Active(3);
                Enter(new(30, 176, -286), 24);
                Active(2);
                Enter(new(100, 167, -286), 16);
                Active(4);
            }

            Accept(h, captain, Mission);
            Enter(new(-21, 184, -48), 12);
            Active(1);
            player.MissionHistory[1771] = MissionState.Completed;
            GrottoTemple.CatchUp(copy);
            Approach();
            Enter(new(198, 172, -286), 10);
            Active(4);
            foreach (var piece in GrottoTemple.Solution)
                copy.Temple.Press(piece.SignClass, player.EntityId);
            Enter(new(198, 172, -286), 10);
            Active(5);
            h.MoveTo(new(232, 171, -284));
            SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            var group = Alive(copy).Where(c => c.SpawnPool?.DbId == 820054).OrderByDescending(c => c.DbId).ToArray();
            Assert.HasCount(3, group);
            foreach (var creature in group)
            {
                Active(5);
                AshenScavengerTests.KillForGood(h, copy, creature);
                SpawnPoolManager.Instance.SpawnPoolWorker(copy, 1000);
            }
            Active(8);
            var shrine = copy.DynamicObjects.OfType<Logos>().Single(l => l.Id == 402);
            PlateauTrinityBridgeLogosTests.UseShrine(h, copy, shrine);
            Active(7);
            if (choice == 0)
            {
                Assert.IsTrue(h.Manager.TryAbandon(h.Client, Mission));
                Accept(h, captain, Mission);
                Approach();
                Enter(new(198, 172, -286), 10);
                Active(7);
            }
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, captain.EntityId, Mission, choice));
            Enter(new(351, 186, -265), 11);
            Active(6);
            Enter(new(312, 204, -183), 7);
            Assert.IsTrue(player.Missions[Mission].Completeable);
            h.MoveTo(captain.Position);
            FailedTurnInPaysNothing(h, captain, Mission, choice);
            W.CompleteAndCheckReward(h, captain, Mission, choice, 150000, 12500);
            W.Reload(h);
            Assert.IsFalse(h.Manager.CompleteOfferedMission(h.Client, captain.EntityId, Mission, choice));
            for (uint i = 0; i < 4; i++)
                Assert.AreEqual(i == choice ? 1U : 0U, W.Held(h, 120579 + i));
        }
    }
}
