using System.Linq;
using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rasa.Data;
using Rasa.Managers;
using Rasa.Packets.MapChannel.Client;
using Rasa.Packets.MapChannel.Server;
using Rasa.Test.Missions.Plateau;
using Rasa.Test.Missions.Ashen;
using static Rasa.Test.Missions.Marshes.MarshesPaludosTests;
using Rasa.Test.Missions.Wilderness;
using Mate = Rasa.Test.Missions.Thunderhead.ThunderheadRivasaSquadTests.RivasaMate;

namespace Rasa.Test.Missions.Descent
{
    [TestClass]
    [DoNotParallelize]
    public class DescentPedestalTests
    {
        [TestMethod]
        public void SquadUsesActualPedestalsAndAWrongWordResetsTheBridge()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            var template = PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            Assert.IsNull(template.TemplePedestals);
            GrottoTemple.Place(copy);
            var pieces = copy.TemplePedestals;
            Assert.AreEqual(6, PlacedUsables.On(copy).Count(p => (uint)p.Object.EntityClassId == 10202));
            Assert.AreEqual(6, pieces.Select(p => p.Object.EntityId).Distinct().Count());

            void Request(int index, bool accepted, uint arg = 1, float distance = 5)
            {
                var obj = pieces[index].Object;
                h.MoveTo(obj.Position + Vector3.UnitZ * (obj.Position.Z < -286 ? distance : -distance));
                h.Objects.RequestUseObjectPacket(h.Client, new RequestUseObjectPacket
                {
                    ActionId = ActionId.UseObject, ActionArgId = arg, EntityId = obj.EntityId
                });
                Assert.AreEqual(accepted, copy.PerformRecovery.Any(a => a.SourceId == obj.EntityId));
            }

            void Check(int count)
            {
                ActorActionManager.Instance.DoWork(copy, 250);
                Assert.AreEqual(count, copy.Temple.Progress);
                Assert.AreEqual(count == 6, copy.CavernDoor.IsDestroyed);
                for (var i = 0; i < pieces.Length; i++)
                    Assert.AreEqual(i < count ? UseObjectState.TsState1 : UseObjectState.TsState0, pieces[i].State);
            }

            Request(0, false);
            h.Client.Player.MissionHistory[1771] = MissionState.Completed;
            GrottoTemple.CatchUp(copy);
            Request(0, false, arg: 3);
            Request(0, false, distance: 7);
            Request(0, true);
            h.MoveTo(pieces[3].Object.Position);
            Check(0);
            Request(0, true);
            Check(1);
            Request(0, false);
            using var mate = new Mate(h, copy, h.Client.Player.Position);
            mate.Use(copy, pieces[1].Object, 1);
            Check(2);
            h.Drain();
            Assert.IsFalse(Alive(copy).Any(c => c.DbId == 820053));
            Request(4, true);
            Check(0);
            Assert.AreEqual(2, h.Drain().OfType<ForceStatePacket>().Count(p => p.State == UseObjectState.TsState0));
            var guards = Alive(copy).Where(c => c.DbId == 820053).ToArray();
            Assert.AreEqual(2, guards.Length);
            Assert.IsTrue(guards.All(c => (uint)c.EntityClass == 25604 && c.TargetCategory == TargetCategory.Hostile &&
                c.Hate.Contains(h.Client.Player.EntityId)));
            Assert.IsFalse(Alive(template).Any(c => c.DbId == 820053));
            for (int i = 0; i < 6; i++)
            {
                Request(i, true);
                Check(i + 1);
            }
            Request(0, false);
            Check(6);
        }

        [TestMethod]
        public void MistakesCannotStackGuardsOrRefillThemImmediately()
        {
            using var h = WildernessRuntimeTestHarness.Create();
            DescentFortVirgilTests.Enter(h);
            PlateauInstanceMaps.LoadMap(h, 1823);
            var copy = PlateauInstanceMaps.ThroughTheDoor(h, 1823);
            h.Client.Player.MissionHistory[1771] = MissionState.Completed;
            GrottoTemple.CatchUp(copy);
            var previous = PlacedUsables.Now;
            long time = 0;
            try
            {
                PlacedUsables.Now = () => time;
                void Mistake(int count)
                {
                    Assert.AreEqual(GrottoTemple.Input.Wrong, copy.Temple.Press(28420, h.Client.Player.EntityId));
                    Assert.AreEqual(count, Alive(copy).Count(c => c.DbId == 820053));
                    Assert.IsFalse(copy.CavernDoor.IsDestroyed);
                }
                Mistake(2);
                var guards = Alive(copy).Where(c => c.DbId == 820053).ToArray();
                time = 120_000;
                Mistake(2);
                AshenScavengerTests.KillForGood(h, copy, guards[0]);
                Mistake(1);
                AshenScavengerTests.KillForGood(h, copy, guards[1]);
                Mistake(2);
                foreach (var guard in Alive(copy).Where(c => c.DbId == 820053).ToArray())
                    AshenScavengerTests.KillForGood(h, copy, guard);
                time += 119_999;
                Mistake(0);
                time++;
                Mistake(2);
            }
            finally
            {
                PlacedUsables.Now = previous;
            }
        }
    }
}
