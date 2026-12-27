using Microsoft.EntityFrameworkCore.Migrations;
using Rasa.Data;
using Rasa.Missions.Content;
using Rasa.Missions.Definitions;
using Rasa.Missions.Runtime;
using Rasa.Missions.Scenes;
using Rasa.Services.Preloader.Missions.Abyss;
using Rasa.Structures.World;
using static Rasa.Services.Preloader.Missions.Descent.DescentFortVirgilV1;
using Sql = Rasa.Services.Preloader.Missions.Plateau.PlateauCreatureSqlV1;

namespace Rasa.Services.Preloader.Missions.Descent
{
    public static class DescentDrillV1
    {
        private const uint Mission = 1468, Maddox = 820024;

        public static void Up(MigrationBuilder db)
        {
            Contact(db, Maddox, "Captain Maddox", 9669, 510153, 132, 382.6, 588.1);
            var m = new DescentMissionDataV1(db, Mission, "Drill Instructors", 13053, Maddox, Maddox, 45);
            m.Reward(280000, 9400, new uint[] { 122967, 122977, 122992, 123162 });
            var scene = AbyssObjectivesV1.Sequence(2047);

            void Preceptor(uint step, string name, uint nameId, uint model, double x, double y, double z)
            {
                uint id = Maddox + step;
                // Keep the attacks of the local archetype, including the technician's fourth action.
                db.Sql($"INSERT INTO creature (id, comment, class_id, faction, level, max_hp, name_id, run_speed, walk_speed, " +
                    "action1, action2, action3, action4, action5, action6, action7, action8) " +
                    $"SELECT {id}, 'Preceptor {name} - Descent', class_id, faction, 46, 10406, {nameId}, run_speed, walk_speed, " +
                    $"action1, action2, action3, action4, action5, action6, action7, action8 FROM creature WHERE id={model};");
                db.Sql(Sql.Stat(id, 10406, 340));
                db.Sql(Sql.Pool(id, x, y, z, 2047, id, 1, 1, 500, 0));
                scene.Actors[$"preceptor-{step}"] = new SceneActorDefinition($"preceptor-{step}", SceneActorKind.PublicSpawn, id);

                uint title = 13099 + (step - 1) * 2;
                m.Objective(step, title, title + 1, step - 1, MissionObjectiveState.Incomplete, 13111 - step);
                m.Indicator(step, step, x, y, z, 12);
                m.Transition(step);
                m.Progress(step, MissionProgressEventKind.CreatureKilled, id, 1, counter: 0);
                m.Action(step, 1, MissionActionKind.GrantReward, reward: 1);
            }

            Preceptor(1, "Vaasti", 9670, 820015, 86, 240.27, 293.47);
            Preceptor(2, "Maalev", 9338, 531027, 556.56, 475.62, 240.16);
            Preceptor(3, "Kai Zul", 9337, 531028, 217.47, 332, 52.8);
            Preceptor(4, "Gissa", 9339, 531026, -600, 712.27, 106.8);
            db.Sql("INSERT INTO spawnpool_patrol (pool_id, step, pos_x, pos_y, pos_z, facing, pause_ms) VALUES " +
                "(820026,0,556.56,475.62,240.16,NULL,2000)," +
                "(820026,1,563.2,476.05,247.73,NULL,2000)," +
                "(820026,2,552,475.62,244.16,NULL,2000);");

            m.Evidence(1, MissionEvidenceSourceKind.Client, "native:missionconversation/1468",
                "13053-13057. Objectives 13099-13106 with counters 13110 down to 13107. Names 9670,9338,9337,9339. Captain Maddox 9669.");
            m.Evidence(2, MissionEvidenceSourceKind.Documentation, "https://tabularasa.fandom.com/wiki/Drill_Instructors",
                "Maddox at Antaeus Hollow. Four technicians, 9400 credits, body, mind, spirit and critical hit modifications.", 0.5);
            m.Evidence(3, MissionEvidenceSourceKind.Reconstruction, "repository:DescentDrillV1",
                "ESTIMATE. Independent level 45 offer. Maddox modeled on North. Local combat models at level 46, exact positions and Maalev patrol, 50s respawn. Seismic XP and grade 5 modules.", 0.3);
            m.Enable(scene);
        }

        public static void Down(MigrationBuilder db)
        {
            DescentMissionDataV1.Remove(db, Mission);
            db.Sql("DELETE FROM spawnpool_patrol WHERE pool_id=820026;");
            db.Sql("DELETE FROM creature_appearance WHERE id=820024;");
            db.Sql("DELETE FROM spawnpool WHERE id BETWEEN 820024 AND 820028;");
            db.Sql("DELETE FROM creature_stat WHERE id BETWEEN 820025 AND 820028;");
            db.Sql("DELETE FROM creature WHERE id BETWEEN 820024 AND 820028;");
        }
    }
}
