using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Structures.World;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentFortVirgilV1
    {
        private const uint Map = 2047, Montefell = 820001, Burr = 820002, Lerch = 820003;
        private const uint Mox = 820004, Max = 820005, Treeback = 820006;
        private const string Hollow = "https://tabularasa.fandom.com/wiki/Antaeus_Hollow_mission_list";

        public static void Up(MigrationBuilder db)
        {
            // The seeded officers are all by Chen's shop. Preserve the NPCs and their packages.
            MoveOfficers(db, false);
            Hub(db, false);
            Contact(db, Montefell, "General Montefell", 9329, 510159, -280, 737.2, -649);
            Contact(db, Burr, "Science Officer Burr", 9739, 510159, 120, 392.875, 618);
            Contact(db, Lerch, "Science Officer Lerch", 9754, 510154, 105.67, 385.1, 564.8);
            db.Sql("INSERT INTO npc_package (id, package_id, comment) VALUES (820003, 1942, 'Science Officer Lerch');");

            // ESTIMATE. Same-family attacks from Marshes 540013 and 531053. Level and armour from the Abyss band.
            db.Sql(Sql.Creature(Mox, "Altered Mox - Descent", 10854, 46, 5000, 0, 55020, 55021));
            db.Sql(Sql.Creature(Max, "Maximillian - Descent", 10854, 47, 7600, 9736, 55020, 55021));
            db.Sql(Sql.Creature(Treeback, "Altered Treeback - Descent", 9750, 46, 10406, 0, 53080, 53081, 56001));
            db.Sql(Sql.Stat(Mox, 5000, 340));
            db.Sql(Sql.Stat(Max, 7600, 430));
            db.Sql(Sql.Stat(Treeback, 10406, 340));
            db.Sql(Sql.Pool(Mox, -577.13, 606.28, 353.67, Map, Mox, 3, 3, 300, 4));
            db.Sql(Sql.Pool(Max, -506.8, 606.08, 278, Map, Max, 1, 1, 500, 0));
            db.Sql(Sql.Pool(Treeback, -603.67, 606.34, 424.07, Map, Treeback, 3, 3, 300, 4));
            Roster(db);
            Moxamillion(db);
            Treebacteria(db);
        }

        private static void Roster(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1496, "Filling the Duty Roster", 13347, null, Montefell, 46);
            m.Area(1, Map, -349.69, 713.75, -741.15, 15, 6);
            m.RadioOffer(new(MissionOfferSourceKind.ServerEvent, MissionOfferSourceDefinition.MapArrivalKey, Map),
                new(MissionOfferSourceKind.ServerEvent, "area.enter:1", Map));
            m.Reward(60000, 3450, new uint[] { 33749, 24364, 39876, 19693 });
            // All targets must exist before inserting the actions that reference them.
            m.Objective(4, 13404, 13405, 0, MissionObjectiveState.Incomplete);
            m.Objective(1, 13352, 13353, 1, MissionObjectiveState.Inactive);
            m.Objective(2, 13355, 13356, 2, MissionObjectiveState.Inactive);
            m.Objective(3, 13358, 13359, 3, MissionObjectiveState.Inactive);
            Step(4, 1784, -327, 714, -655, 1);
            Step(1, 1785, -315.5, 737.77, -669.5, 2);
            Step(2, 1783, -235, 737.8, -615, 3);
            Step(3, 1782, -285, 737.2, -649, 0);
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1496",
                "13349 directs arrivals to Arvis. Replies 13406, 13354, 13357 and 13360 direct the next talk to Chen, Reynolds, North and Montefell.");
            m.Evidence(2, MissionEvidenceSourceKind.Reconstruction, "repository:DescentFortVirgilV1",
                "ESTIMATE. Radio on arrival and wormhole re-entry. Officers on client floors by the hub, shop, hospital and HQ. Hub Z sign corrected. Level 46, 60000 XP, 3450 credits and Abyss 1340 armour choices.", 0.3);
            m.Enable();

            void Step(uint id, uint package, double x, double y, double z, uint next)
            {
                m.Transition(id);
                m.Conversation(id, package);
                m.Indicator(id, id, x, y, z, 5);
                if (next == 0)
                    m.Action(id, 1, MissionActionKind.GrantReward, reward: 1);
                else
                    Activate(m, id, next);
            }
        }

        private static void Activate(DescentMissionDataV1 m, uint from, uint to)
        {
            m.Action(from, 1, MissionActionKind.RevealObjective, targetObjective: to);
            m.Action(from, 2, MissionActionKind.ActivateObjective, targetObjective: to, state: MissionObjectiveState.Incomplete);
        }

        private static void Moxamillion(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1539, "Mox-a-million", 13894, Burr, Burr, 46);
            m.Reward(130000, 6900, new uint[] { 12129, 12057, 12013, 11957 });
            m.Objective(1, 13944, 13945, 0, MissionObjectiveState.Incomplete, 13946);
            m.Objective(2, 13947, 13948, 1, MissionObjectiveState.Incomplete, 13949);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.CreatureKilled, Max, 1, counter: 0);
            m.Action(1, 1, MissionActionKind.GrantReward, reward: 1);
            m.NamedIndicator(1, 255, -506.8, 606.08, 278, 10);
            m.Transition(2);
            m.Progress(2, MissionProgressEventKind.CreatureKilled, Mox, 10, counter: 0);
            m.Action(2, 1, MissionActionKind.GrantReward, reward: 1);
            m.Indicator(2, 2, -577.13, 606.28, 353.67, 12);
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1539",
                "13895 names ten Mox and Maximillian. Separate counters 13946 and 13949. Class 10854 Altered Mox, name 9736, marker 255.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, Hollow, "Moxamillion under Science Officer Burr.");
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentFortVirgilV1",
                "ESTIMATE. Burr also receives. Independent kills on the trail from Fortuna. Marshes Mox attacks, fixed boss spawn. Level 46, 130000 XP, 6900 credits and Abyss 1509 weapons.", 0.3);
            m.Enable();
        }

        private static void Treebacteria(MigrationBuilder db)
        {
            var m = new DescentMissionDataV1(db, 1542, "Treebacteria", 13952, Burr, Burr, 46);
            m.Reward(130000, 6900, new uint[] { 33749, 24364, 39876, 19693 });
            m.Objective(1, 14212, 14213, 0, MissionObjectiveState.Incomplete);
            m.Objective(2, 14214, 14215, 1, MissionObjectiveState.Inactive);
            m.Objective(3, 14217, 14218, 2, MissionObjectiveState.Incomplete);
            m.Transition(1);
            m.Progress(1, MissionProgressEventKind.ItemAcquired, 26450, 10);
            Activate(m, 1, 2);
            m.Indicator(1, 1, -603.67, 606.34, 424.07, 12);
            m.Transition(2);
            m.Conversation(2, 1942);
            m.Action(2, 1, MissionActionKind.IssueMissionItem,
                itemIntent: new IssueMissionItemIntent("lerch-control", 1542, "control", 111194, 1));
            m.Indicator(2, 2, 105.67, 385.1, 564.8, 6);
            m.Transition(3);
            m.ObjectiveState(3, 2, MissionObjectiveState.Completed);
            m.Action(3, 1, MissionActionKind.GrantReward, reward: 1);
            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1542",
                "13953 ten Treeback samples, Lerch, Burr. 14216 package 1942 on 2. Classes 9750, 26450 and 26451. Name 9739 confirms Burr despite 14216 spelling.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, Hollow, "Burr offers Treebacteria at Antaeus Hollow.");
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentFortVirgilV1",
                "ESTIMATE. Guaranteed personal pickup from Altered Treebacks near Fortuna. Hidden duplicate 3 follows the single Lerch exchange. Both samples required at reward. Level 46, 130000 XP, 6900 credits and Abyss 1340 armour.", 0.3);
            m.Enable(new MissionSceneDefinition
            {
                ExistingFactObjectiveIds = new() { 1 },
                HiddenObjectiveIds = new() { 3 },
                Items = new()
                {
                    new MissionItemBinding("bacteria", 111193, MissionItemScope.CharacterOwned, 10,
                        MissionItemCleanupDisposition.Retain, MissionItemCleanupDisposition.Retain, MissionItemCleanupDisposition.Retain,
                        TurnInQuantity: 10, Drop: new MissionItemDropDefinition(new uint[] { Treeback }, 1, Map, 100, 1)),
                    new MissionItemBinding("control", 111194, MissionItemScope.AssignmentIssued, 1,
                        MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove, MissionItemCleanupDisposition.Remove,
                        TurnInQuantity: 1)
                }
            });
        }

        internal static void Contact(MigrationBuilder db, uint id, string name, uint nameId, uint model, double x, double y, double z)
        {
            db.Sql($"INSERT INTO creature (id, comment, class_id, faction, level, max_hp, name_id, run_speed, walk_speed, action1, action2, action3, action4, action5, action6, action7, action8) " +
                $"SELECT {id}, '{name} - Descent', class_id, faction, level, max_hp, {nameId}, run_speed, walk_speed, 0,0,0,0,0,0,0,0 FROM creature WHERE id = {model};");
            db.Sql($"INSERT INTO creature_appearance (id, slot_id, Class_id, color) SELECT {id}, slot_id, Class_id, color FROM creature_appearance WHERE id = {model};");
            db.Sql(Sql.Pool(id, x, y, z, Map, id, 1, 1, 20, 0));
        }

        private static void MoveOfficers(MigrationBuilder db, bool undo)
        {
            Move(510157, (-319.9,737.4,-665.1), (-327,714,-655));
            Move(510154, (-315.5,737.4,-660.7), (-235,737.8,-615));
            Move(510153, (-315.5,737.4,-665.1), (-285,737.2,-649));
            void Move(uint id, (double X,double Y,double Z) old, (double X,double Y,double Z) next)
            {
                var (a,b) = undo ? (next,old) : (old,next);
                db.Sql($"UPDATE spawnpool SET pos_x={Sql.F(b.X)},pos_y={Sql.F(b.Y)},pos_z={Sql.F(b.Z)} WHERE id={id} AND map_context_id=2047 " +
                    $"AND ABS(pos_x-({Sql.F(a.X)}))<0.01 AND ABS(pos_y-({Sql.F(a.Y)}))<0.01 AND ABS(pos_z-({Sql.F(a.Z)}))<0.01;");
            }
        }

        private static void Hub(MigrationBuilder db, bool undo)
        {
            // Both pads must exist. The original positive Z places the hub across the map, away from the underground crafting stations.
            if (undo)
                db.Sql("DELETE FROM local_teleporter_link WHERE (from_teleporter_id=363 AND to_teleporter_id=384) OR (from_teleporter_id=384 AND to_teleporter_id=363);");
            db.Sql($"UPDATE teleporter SET type={(undo ? 2 : 1)}, pos_z=-pos_z WHERE id=363 AND map_context_id=2047 AND class_id=29648 AND ABS(pos_z-({(undo ? "-642.95703" : "642.95703")}))<0.01;");
            db.Sql($"UPDATE teleporter SET type={(undo ? 2 : 1)} WHERE id=384 AND map_context_id=2047 AND class_id=29648;");
            if (!undo)
                db.Sql("INSERT INTO local_teleporter_link (from_teleporter_id,to_teleporter_id) VALUES (363,384),(384,363);");
        }

        public static void Down(MigrationBuilder db)
        {
            foreach (var id in new uint[] { 1542, 1539, 1496 })
                DescentMissionDataV1.Remove(db, id);
            db.Sql("DELETE FROM npc_package WHERE id=820003;");
            foreach (var table in new[] { "spawnpool", "creature_stat", "creature_appearance", "creature" })
                db.Sql($"DELETE FROM {table} WHERE id BETWEEN 820001 AND 820006;");
            Hub(db, true);
            MoveOfficers(db, true);
        }
    }
}
